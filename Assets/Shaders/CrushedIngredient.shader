Shader "Custom/CrushedIngredient"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        
        // Параметры толчения
        _CrushAmount ("Crush Amount", Range(0, 1)) = 0
        _ParticleSize ("Particle Size", Range(0.1, 1)) = 0.1
        _ParticleDensity ("Particle Density", Range(5, 50)) = 15
        _ParticleRadius ("Particle Radius", Range(0, 1)) = 1
        _ParticleRadiusSoftness ("Radius Softness", Range(0, 0.5)) = 0.1
        _DistortionAmount ("Distortion", Range(0, 0.5)) = 0.1
        _Pixelation ("Pixelation", Range(1, 100)) = 20
        _RandomSeed ("Random Seed", Float) = 0  // НОВЫЙ ПАРАМЕТР вместо _Time
        
        // UI параметры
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
            float _CrushAmount;
            float _ParticleSize;
            float _ParticleDensity;
            float _ParticleRadius;
            float _ParticleRadiusSoftness;
            float _DistortionAmount;
            float _Pixelation;
            float _RandomSeed;  // НОВОЕ

            v2f vert(appdata_t v)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(v.vertex);
                OUT.texcoord = v.texcoord;
                OUT.color = v.color;
                return OUT;
            }

            // Хеш функция для генерации псевдослучайных чисел
            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float2 hash2(float2 p)
            {
                p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)));
                return frac(sin(p) * 43758.5453);
            }

            // Шум с seed
            float noise(float2 p)
            {
                p += _RandomSeed;  // ИЗМЕНЕНО: добавляем seed вместо времени
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);

                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            // Voronoi для создания частиц
            float voronoi(float2 uv, out float2 cellPos)
            {
                float2 cell = floor(uv);
                float2 localPos = frac(uv);
                
                float minDist = 1.0;
                cellPos = float2(0, 0);
                
                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 neighbor = float2(x, y);
                        float2 offset = hash2(cell + neighbor + _RandomSeed);  // ИЗМЕНЕНО: добавляем seed
                        float2 diff = neighbor + offset - localPos;
                        float dist = length(diff);
                        
                        if (dist < minDist)
                        {
                            minDist = dist;
                            cellPos = cell + neighbor;
                        }
                    }
                }
                
                return minDist;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;
                
                // Вычисляем расстояние от центра
                float2 center = float2(0.5, 0.5);
                float distFromCenter = length(uv - center);
                
                // Создаем маску для частиц (плавный переход)
                float radiusMask = 1.0 - smoothstep(
                    _ParticleRadius - _ParticleRadiusSoftness, 
                    _ParticleRadius + _ParticleRadiusSoftness, 
                    distFromCenter
                );
                
                // 1. Искажение UV координат (эффект деформации)
                float2 distortion = float2(
                    noise(uv * 10.0),  // ИЗМЕНЕНО: убрали _Time.y
                    noise(uv * 10.0 + 100.0)  // ИЗМЕНЕНО: убрали _Time.y
                ) * 2.0 - 1.0;
                
                float2 distortedUV = uv + distortion * _DistortionAmount * _CrushAmount;
                
                // 2. Пикселизация (эффект измельчения)
                float pixelSize = lerp(1000.0, _Pixelation, _CrushAmount);
                float2 pixelatedUV = floor(distortedUV * pixelSize) / pixelSize;
                
                // Получаем базовый цвет
                fixed4 baseColor = tex2D(_MainTex, pixelatedUV);
                
                // 3. Создаем частицы
                float2 cellPos;
                float voronoiDist = voronoi(uv * _ParticleDensity, cellPos);
                
                // Генерируем случайные частицы
                float particleThreshold = _ParticleSize * (1.0 + hash(cellPos + _RandomSeed) * 0.5);  // ИЗМЕНЕНО: добавили seed
                float particle = step(voronoiDist, particleThreshold);
                
                // Применяем маску радиуса к частицам
                particle *= radiusMask;
                
                // Получаем цвет из случайной точки изображения для частицы
                float2 randomUV = hash2(cellPos + _RandomSeed);  // ИЗМЕНЕНО: добавили seed
                fixed4 particleColor = tex2D(_MainTex, randomUV);
                
                // 4. Смешиваем базовое изображение с частицами
                fixed4 finalColor = baseColor;
                
                // Добавляем частицы поверх
                finalColor = lerp(finalColor, particleColor, particle * _CrushAmount * particleColor.a);
                
                // 5. Небольшое затемнение для эффекта глубины
                float depthNoise = noise(uv * 30.0) * 0.1;
                finalColor.rgb *= 1.0 - depthNoise * _CrushAmount;
                
                // 6. Добавляем небольшие искры/крупинки (тоже только в радиусе)
                float sparkle = hash(floor(uv * 100.0 + _RandomSeed));  // ИЗМЕНЕНО: используем seed вместо времени
                sparkle = step(0.98, sparkle) * radiusMask;
                finalColor.rgb += sparkle * _CrushAmount * 0.3;
                
                finalColor *= IN.color;
                return finalColor;
            }
            ENDCG
        }
    }
}