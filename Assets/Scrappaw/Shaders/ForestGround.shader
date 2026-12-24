// Ground of the forest map: grass, trodden earth, wet mud and leaf litter, mixed by a painted map of the whole area.
// Everything is laid out in world space, so blocks, slopes and the stream bed join without a seam; steep sides show earth.
Shader "Scrappaw/ForestGround"
{
    Properties
    {
        [NoScaleOffset] _Control ("Paint: R grass, G path, B mud, A light (rest: leaves)", 2D) = "red" {}
        _Area ("Half of the painted square, in metres", Float) = 140
        [NoScaleOffset] _GrassMap ("Grass", 2D) = "white" {}
        [NoScaleOffset] [Normal] _GrassBump ("Grass normal", 2D) = "bump" {}
        [NoScaleOffset] _EarthMap ("Earth", 2D) = "white" {}
        [NoScaleOffset] [Normal] _EarthBump ("Earth normal", 2D) = "bump" {}
        [NoScaleOffset] _MudMap ("Mud", 2D) = "white" {}
        [NoScaleOffset] [Normal] _MudBump ("Mud normal", 2D) = "bump" {}
        [NoScaleOffset] _LeafMap ("Fallen leaves", 2D) = "black" {}
        _GrassColor ("Grass colour", Color) = (1,1,1,1)
        _DryColor ("Dry grass colour", Color) = (1,1,1,1)
        _LitterColor ("Leaf litter colour", Color) = (1,1,1,1)
        _EarthColor ("Earth colour", Color) = (1,1,1,1)
        _MudColor ("Mud colour", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _GrassColor, _DryColor, _LitterColor, _EarthColor, _MudColor;
            float _Area;
        CBUFFER_END
        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Control); SAMPLER(sampler_Control);
            TEXTURE2D(_GrassMap); SAMPLER(sampler_GrassMap);
            TEXTURE2D(_GrassBump);
            TEXTURE2D(_EarthMap);
            TEXTURE2D(_EarthBump);
            TEXTURE2D(_MudMap);
            TEXTURE2D(_MudBump);
            TEXTURE2D(_LeafMap);

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half fogFactor : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                VertexPositionInputs p = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if !defined(_FOG_FRAGMENT)
                o.fogFactor = ComputeFogFactor(p.positionCS.z);
                #endif
                return o;
            }

            // Read inside branches, so that a layer costs nothing where there is none of it
            #define TAP(tex, k) SAMPLE_TEXTURE2D_GRAD(tex, sampler_GrassMap, uv * k, dx * k, dy * k)

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 p = input.positionWS;
                half3 n = normalize(input.normalWS);

                // Seen from the axis the surface faces most
                bool side = n.y < 0.6;
                bool sideX = side && abs(n.x) > abs(n.z);
                float2 uv = !side ? p.xz : sideX ? p.zy : p.xy;

                float2 dx = ddx(uv), dy = ddy(uv);

                half4 paint = SAMPLE_TEXTURE2D(_Control, sampler_Control, p.xz / (_Area * 2.0) + 0.5);
                half3 grass = TAP(_GrassMap, 0.31).rgb;
                half3 broad = SAMPLE_TEXTURE2D(_GrassMap, sampler_GrassMap, uv * 0.043 + 0.37).rgb; // large patches, hides the repetition
                half earth = 1.0, mud = 1.0;
                UNITY_BRANCH if (side || paint.g > 0.004) earth = TAP(_EarthMap, 0.36).g * 5.2;
                UNITY_BRANCH if (side || paint.b > 0.004) mud = dot(TAP(_MudMap, 0.21).rgb, half3(0.33, 0.34, 0.33)) * 1.9;
                half lum = dot(grass, half3(0.3, 0.5, 0.2)) * 3.4;
                half patches = saturate((broad.g - 0.27) * 6.0 + 0.5);

                // Grass grows over the edges of paths blade by blade instead of fading out
                half litter = saturate(1.0 - paint.r - paint.g - paint.b);
                half4 w = half4(paint.r, paint.g, paint.b, litter);
                half4 height = half4(lum * 0.75, earth * 0.45 + 0.1, mud * 0.3 + 0.12, (1.6 - lum) * 0.55);
                w *= 0.06 + saturate(height * height * 1.6);
                half top = max(max(w.r, w.g), max(w.b, w.a));
                w = max(w - top * 0.5, 0.0);
                if (side) w = half4(0.0, 0.62, 0.38, 0.0);
                w /= dot(w, 1.0);

                half3 grassColor = grass * lerp(_GrassColor.rgb, _DryColor.rgb, patches);
                half3 litterColor = _LitterColor.rgb * (0.45 + lum * 0.62) * (0.82 + patches * 0.36);
                // Two layers of fallen leaves, the lower one older and darker
                UNITY_BRANCH if (w.a > 0.004)
                {
                    half4 fallen = SAMPLE_TEXTURE2D_GRAD(_LeafMap, sampler_GrassMap, uv.yx * 0.47 + 0.21, dx.yx * 0.47, dy.yx * 0.47), fresh = TAP(_LeafMap, 0.36);
                    half dull = dot(fallen.rgb, half3(0.4, 0.4, 0.2));
                    litterColor = lerp(litterColor, lerp(dull.xxx * _LitterColor.rgb * 3.4, fallen.rgb, 0.25) * 0.62, fallen.a * 0.8);
                    litterColor = lerp(litterColor, lerp(_LitterColor.rgb * 1.5, fresh.rgb, 0.4) * 0.72, fresh.a * saturate(patches * 1.4 - 0.2) * 0.85);
                }
                half3 earthColor = _EarthColor.rgb * (0.35 + earth * 0.65) * (0.86 + patches * 0.28);
                half3 mudColor = _MudColor.rgb * (0.4 + mud * 0.6);
                half3 albedo = grassColor * w.r + earthColor * w.g + mudColor * w.b + litterColor * w.a;
                half shade = side ? 0.72 : paint.a;
                albedo *= shade;

                half3 bump = 0.0;
                UNITY_BRANCH if (w.r + w.a > 0.004) bump += UnpackNormalScale(TAP(_GrassBump, 0.31), 1.1) * (w.r + w.a);
                UNITY_BRANCH if (w.g > 0.004) bump += UnpackNormalScale(TAP(_EarthBump, 0.36), 1.4) * w.g;
                UNITY_BRANCH if (w.b > 0.004) bump += UnpackNormalScale(TAP(_MudBump, 0.21), 1.0) * w.b;
                half3 normal = n;
                if (!side) normal = normalize(n + half3(bump.x, 0.0, bump.y));
                else if (sideX) normal = normalize(n + half3(0.0, bump.y, bump.x));
                else normal = normalize(n + half3(bump.x, bump.y, 0.0));

                InputData data = (InputData)0;
                data.positionWS = p;
                data.positionCS = input.positionCS;
                data.normalWS = normal;
                data.viewDirectionWS = GetWorldSpaceNormalizeViewDir(p);
                #if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                data.shadowCoord = TransformWorldToShadowCoord(p);
                #endif
                data.fogCoord = InitializeInputDataFog(float4(p, 1.0), input.fogFactor);
                data.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                data.bakedGI = SampleSH(normal);
                data.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = albedo;
                surface.smoothness = w.r * 0.12 + w.a * 0.16 + w.g * 0.24 + w.b * (0.45 + 0.35 * saturate(1.3 - mud));
                surface.occlusion = lerp(0.6, 1.0, shade);
                surface.normalTS = half3(0, 0, 1);
                surface.alpha = 1.0;

                half4 color = UniversalFragmentPBR(data, surface);
                color.rgb = MixFog(color.rgb, data.fogCoord);
                return half4(color.rgb, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            float4 Vert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 p = TransformObjectToWorld(input.positionOS.xyz);
                float3 n = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 l = normalize(_LightPosition - p);
                #else
                float3 l = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, l)));
            }
            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            float4 Vert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return TransformObjectToHClip(input.positionOS.xyz);
            }
            half Frag(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            struct Varyings { float4 positionCS : SV_POSITION; half3 normalWS : TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { return half4(NormalizeNormalPerPixel(i.normalWS), 0.0); }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
