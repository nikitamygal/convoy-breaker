Shader "Game/Road"
{
    Properties
    {
        _Deck ("Deck", Color) = (0.21,0.25,0.34,1)
        _Rail ("Metal edges", Color) = (0.45,0.52,0.66,1)
        _Paint ("Markings", Color) = (1,0.79,0.32,1)
        _EdgeWidth ("Edge fraction per side", Range(0.04,0.24)) = 0.15
        _Repeat ("Marking intervals", Range(8,80)) = 38
        _Arrows ("Terminal chevrons", Range(1,6)) = 3
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Deck, _Rail, _Paint;
                float _EdgeWidth, _Repeat, _Arrows;
            CBUFFER_END

            struct Input { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Input input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float across = abs(input.uv.x - 0.5);
                float along = saturate(input.uv.y) * _Repeat;
                float tip = min(along, _Repeat - along);
                // Round the two ends of the ribbon and carry the bevel around them.
                float edge = 0.5 - length(float2(across, max(0.5 - tip, 0)));
                float aa = max(fwidth(edge), 0.001);
                float rail = 1 - smoothstep(_EdgeWidth-aa, _EdgeWidth+aa, edge);
                float seam = smoothstep(0.01, 0.045, abs(frac(along * 0.55) - 0.5));
                half3 metal = _Rail.rgb * (0.80 + 0.16 * seam);
                metal *= lerp(0.23, 1, smoothstep(0.012, 0.038, edge));
                metal += _Rail.rgb * 0.34 * (1-smoothstep(0.005, 0.025, abs(edge-0.044)));
                half3 deck = _Deck.rgb * (0.85 + 0.15 * smoothstep(_EdgeWidth, _EdgeWidth + 0.08, edge));
                half3 color = lerp(deck, metal, rail);
                float dash = length(float2(across, max(abs(frac(along)-0.5)-0.22, 0))) - 0.035;
                float chevron = max(across-0.19, abs(frac(along) + across * 1.1 - 0.46)-0.055);
                float mark = along >= _Repeat-round(_Arrows) ? chevron : dash;
                float paint = (1-smoothstep(-aa, aa, mark)) * smoothstep(0.18, 0.24, tip);
                color = lerp(color, _Paint.rgb, paint);
                return half4(color, smoothstep(-aa, aa, edge));
            }
            ENDHLSL
        }
    }
}
