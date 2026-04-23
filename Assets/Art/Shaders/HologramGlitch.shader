Shader "Custom/HologramGlitch"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _HologramColor ("Hologram Color", Color) = (0, 1, 1, 1)
        _GlitchIntensity ("Glitch Intensity", Range(0, 1)) = 0.0
    }
    SubShader
    {
        // Tag-uri specifice pentru URP
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            // Aceasta este librăria modernă care înlocuiește UnityCG.cginc
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float2 uv : TEXCOORD0;
                float4 positionCS : SV_POSITION;
            };

            // Declararea variabilelor în URP
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            
            CBUFFER_START(UnityPerMaterial)
                float4 _HologramColor;
                float _GlitchIntensity;
            CBUFFER_END

            float random(float2 uv) { return frac(sin(dot(uv, float2(12.9898, 78.233))) * 43758.5453123); }

            Varyings vert (Attributes v)
            {
                Varyings o;
                // Reducem intensitatea de la 0.5 la 0.05 pentru a nu "sări" obiectul
                float glitchOffset = random(v.positionOS.xy * _Time.y) * _GlitchIntensity * 0.05;
                v.positionOS.x += glitchOffset;
                
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            half4 frag (Varyings o) : SV_Target
            {
                // Un pic de offset pentru canalul roșu (efect de aberație cromatică)
                float2 uvOffset = float2(_GlitchIntensity * 0.02, 0);
                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, o.uv + uvOffset) * _HologramColor;
                
                // Scanline mult mai subtil
                float scanline = sin(o.uv.y * 50.0 + _Time.y * 5.0) * 0.05 * _GlitchIntensity;
                col.rgb += scanline;
                
                // Transparență ușoară (flicker)
                col.a *= 1.0 - (_GlitchIntensity * 0.2 * random(o.uv * _Time.y));
                
                return col;
            }
            ENDHLSL
        }
    }
}