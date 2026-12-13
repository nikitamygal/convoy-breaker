using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DamageNumbersPro;
using Game.Configs;
using Game.Events;
using Game.Events.Gameplay;
using Game.Levels;
using Game.Roads;
using Game.Sound;
using Game.UI;
using MoreMountains.Tools;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Gameplay
{
    public class GameplayService : IGameplayService, IInitializable, IStartable, IDisposable
    {
        public MMStateMachine<GameStates> GameState { get; set; }
        public GameplayConfig Config { get; set; }

        private CancellationTokenSource _gameOverCancellation;
        private bool _disposed;
        [Inject] private readonly ConvoyCreator _convoy;
        [Inject] private readonly RoadCreator _road;
        [Inject] private readonly Reactor _reactor;

        [Inject] private readonly ILevelService _levelService;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGUIService _guiService;
        [Inject] private readonly ISoundService _sound;

        [Inject]
        public GameplayService(GameplayConfig gameplayConfig)
        {
            GameState = new MMStateMachine<GameStates>(null, true);
            Config = gameplayConfig;
        }

        private void OnStateChange()
        {
            _gameOverCancellation?.Cancel();
            switch (GameState.CurrentState)
            {
                case GameStates.Start:
                    if (GameState.PreviousState is GameStates.Win or GameStates.Lose)
                    {
                        _guiService.Close<UIWinPanel>();
                        _guiService.Close<UILosePanel>();
                        _sound.ApplySettings();
                        DamageNumber.ClearActive(DNPType.Mesh);
                    }
                    _levelService.BuildLevel();
                    _reactor.ResetHealth(Config);
                    _convoy.CreateConvoy(_road.ActiveSpline, Config, _reactor.Health);
                    if (GameState.CurrentState == GameStates.Start)
                        GameState.ChangeState(GameStates.Play);
                    break;
                case GameStates.Win:
                case GameStates.Lose:
                    var cancellation = new CancellationTokenSource();
                    _gameOverCancellation = cancellation;
                    CompleteGameAsync(GameState.CurrentState, cancellation).Forget(Debug.LogException);
                    break;
            }
        }

        private async UniTask CompleteGameAsync(GameStates result, CancellationTokenSource cancellation)
        {
            try
            {
                float delay = result == GameStates.Win ? Config.WinDelay : Config.LoseDelay;
                await UniTask.Delay(TimeSpan.FromSeconds(Mathf.Max(0f, delay)), cancellationToken: cancellation.Token);
                if (!_disposed && GameState.CurrentState == result)
                {
                    if (result == GameStates.Win)
                        _guiService.Open<UIWinPanel>();
                    else if (result == GameStates.Lose)
                        _guiService.Open<UILosePanel>();

                    _eventBus.Trigger(new GameplayEnded(result));
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
            finally
            {
                if (ReferenceEquals(_gameOverCancellation, cancellation)) _gameOverCancellation = null;
                cancellation.Dispose();
            }
        }

        private void OnConvoyFinished(GameStates outcome)
        {
            if (GameState.CurrentState is GameStates.Play or GameStates.Start)
                GameState.ChangeState(outcome);
        }

        public void Restart()
        {
            if (!_disposed && GameState.CurrentState is (GameStates.Win or GameStates.Lose))
                GameState.ChangeState(GameStates.Start);
        }

        void IInitializable.Initialize()
        {
            _convoy.Finished += OnConvoyFinished;
            GameState.OnStateChange += OnStateChange;
        }

        void IStartable.Start() => GameState.ChangeState(GameStates.Start);

        void IDisposable.Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _convoy.Finished -= OnConvoyFinished;
            GameState.OnStateChange -= OnStateChange;
            // The async owner's finally block disposes the source after cancellation is observed.
            _gameOverCancellation?.Cancel();
        }
    }
}
