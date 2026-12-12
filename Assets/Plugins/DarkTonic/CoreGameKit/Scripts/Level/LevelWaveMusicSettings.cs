/*! \cond PRIVATE */
using System;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace DarkTonic.CoreGameKit {
    [Serializable]
    // ReSharper disable once CheckNamespace
    public class LevelWaveMusicSettings {
#if MASTERAUDIO_ENABLED
        public string playlistControllerName = string.Empty;
        public string songName = "[None]";
#else
        public AudioClip WaveMusic;
        public float WaveMusicVolume = 1f;
#endif
        public LevelSettings.WaveMusicMode WaveMusicMode = LevelSettings.WaveMusicMode.PlayNew;
        public float FadeTime = 2f;
    }
}
/*! \endcond */