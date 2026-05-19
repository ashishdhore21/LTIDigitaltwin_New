Shader "Custom/SiriWaveShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _WaveSpeed ("Wave Speed", Range(0, 5)) = 1.0
        _WaveFrequency ("Wave Frequency", Range(0, 10)) = 3.0
        _Glow ("Glow Intensity", Range(0, 10)) = 1.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _Color;
            float _WaveSpeed;
            float _WaveFrequency;
            float _Glow;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                // Create a time-based wave effect
                float wave = sin((i.uv.x + _Time.y * _WaveSpeed) * _WaveFrequency) * 0.5 + 0.5;

                // Add glow effect
                float4 col = tex2D(_MainTex, i.uv) * wave * _Glow;

                // Combine with the base color
                col *= _Color;

                return col;
            }
            ENDCG
        }
    }
}
