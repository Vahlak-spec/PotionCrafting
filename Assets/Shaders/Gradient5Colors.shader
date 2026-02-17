Shader "Custom/Gradient5Colors"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color1 ("Color 1 (Left)", Color) = (1,0,0,1)
        _Color2 ("Color 2", Color) = (1,1,0,1)
        _Color3 ("Color 3 (Center)", Color) = (0,1,0,1)
        _Color4 ("Color 4", Color) = (0,1,1,1)
        _Color5 ("Color 5 (Right)", Color) = (0,0,1,1)
        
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
            };

            sampler2D _MainTex;
            fixed4 _Color1;
            fixed4 _Color2;
            fixed4 _Color3;
            fixed4 _Color4;
            fixed4 _Color5;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(v.vertex);
                OUT.texcoord = v.texcoord;
                OUT.color = v.color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, IN.texcoord);
                
                float t = IN.texcoord.x;
                
                fixed4 gradientColor;
                
                if (t < 0.25)
                {
                    float localT = t / 0.25;
                    gradientColor = lerp(_Color1, _Color2, localT);
                }
                else if (t < 0.5)
                {
                    float localT = (t - 0.25) / 0.25;
                    gradientColor = lerp(_Color2, _Color3, localT);
                }
                else if (t < 0.75)
                {
                    float localT = (t - 0.5) / 0.25;
                    gradientColor = lerp(_Color3, _Color4, localT);
                }
                else
                {
                    float localT = (t - 0.75) / 0.25;
                    gradientColor = lerp(_Color4, _Color5, localT);
                }
                
                c *= gradientColor * IN.color;
                return c;
            }
            ENDCG
        }
    }
}