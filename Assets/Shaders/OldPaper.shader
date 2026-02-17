Shader "Custom/OldPaper"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        
        _PaperColor ("Paper Color", Color) = (0.95, 0.87, 0.7, 1)
        _DarkColor ("Dark Spots Color", Color) = (0.7, 0.6, 0.4, 1)
        
        _NoiseScale ("Noise Scale", Range(1, 100)) = 20
        _NoiseStrength ("Noise Strength", Range(0, 1)) = 0.3
        _VignetteStrength ("Vignette Strength", Range(0, 1)) = 0.3
        _SpotAmount ("Spots Amount", Range(0, 1)) = 0.2
        
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float2 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _PaperColor;
            fixed4 _DarkColor;
            float _NoiseScale;
            float _NoiseStrength;
            float _VignetteStrength;
            float _SpotAmount;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(v.vertex);
                OUT.texcoord = v.texcoord;
                OUT.color = v.color;
                OUT.worldPos = v.texcoord * _NoiseScale;
                return OUT;
            }

            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);

                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float value = 0.0;
                float amplitude = 0.5;
                float frequency = 1.0;

                for (int i = 0; i < 4; i++)
                {
                    value += amplitude * noise(p * frequency);
                    frequency *= 2.0;
                    amplitude *= 0.5;
                }

                return value;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, IN.texcoord);
                
                float n = fbm(IN.worldPos);
                
                float spots = noise(IN.worldPos * 0.5);
                spots = step(_SpotAmount, spots);
                
                float2 center = IN.texcoord - 0.5;
                float vignette = 1.0 - length(center) * _VignetteStrength;
                
                fixed4 paperColor = lerp(_DarkColor, _PaperColor, n);
                paperColor = lerp(paperColor, _DarkColor, spots * 0.3);
                paperColor.rgb *= vignette;
                
                c.rgb = lerp(c.rgb, c.rgb * paperColor.rgb, _NoiseStrength);
                c.rgb = c.rgb * paperColor.rgb * (1.0 - _NoiseStrength) + paperColor.rgb * _NoiseStrength;
                
                c *= IN.color;
                return c;
            }
            ENDCG
        }
    }
}