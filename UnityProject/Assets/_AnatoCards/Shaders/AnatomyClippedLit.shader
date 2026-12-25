Shader "AnatoCards/AnatomyClippedLit"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.87, 0.82, 0.72, 1.0)
        _Smoothness ("Smoothness", Range(0.0, 1.0)) = 0.42
        _EmissionColor ("Emission Color", Color) = (0, 0, 0, 0)
        _Opacity ("Opacity", Range(0.05, 1.0)) = 1.0
        _ClipEnabled ("Clip Enabled", Float) = 0
        _ClipPlane ("Clip Plane (Normal.xyz, Distance)", Vector) = (0, 1, 0, 0)
        _CutCapColor ("Clipped Boundary Color", Color) = (0.14, 0.78, 0.88, 1.0)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Smoothness;
                half4 _EmissionColor;
                half _Opacity;
                float _ClipEnabled;
                float4 _ClipPlane;
                half4 _CutCapColor;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                return output;
            }

            half4 frag(Varyings input, bool isFrontFace : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                float edgeFactor = 0.0;
                if (_ClipEnabled > 0.5)
                {
                    float dist = dot(input.positionWS, _ClipPlane.xyz) - _ClipPlane.w;
                    clip(-dist);
                    // Thin visualization rim highlights the exact cross-section cut boundary.
                    edgeFactor = 1.0 - smoothstep(0.0, 0.0045, -dist);
                }

                float3 N = normalize(input.normalWS);
                if (!isFrontFace)
                {
                    N = -N;
                }

                float3 V = normalize(GetCameraPositionWS() - input.positionWS);
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                float3 L = normalize(mainLight.direction);

                half NdotL = saturate(dot(N, L));
                half3 H = normalize(L + V);
                half specPow = exp2(10.0 * _Smoothness + 1.0);
                half spec = pow(saturate(dot(N, H)), specPow) * _Smoothness * 0.45;

                // Subtle fill/rim lighting for crisp anatomical depth perception without extra realtime lights
                half3 ambient = SampleSH(N) * 0.85 + half3(0.11, 0.14, 0.19);
                half rim = pow(1.0 - saturate(dot(N, V)), 3.0) * 0.16;

                half3 albedo = isFrontFace ? _BaseColor.rgb : lerp(_BaseColor.rgb * 0.42, _CutCapColor.rgb * 0.72, 0.55);
                half3 lit = albedo * (ambient + mainLight.color * (NdotL * mainLight.shadowAttenuation * 0.92 + 0.10))
                          + mainLight.color * spec * NdotL
                          + half3(0.45, 0.82, 0.95) * rim
                          + _EmissionColor.rgb;

                if (edgeFactor > 0.01)
                {
                    lit = lerp(lit, _CutCapColor.rgb, edgeFactor * 0.85);
                }

                return half4(lit, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            Cull Off
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Smoothness;
                half4 _EmissionColor;
                half _Opacity;
                float _ClipEnabled;
                float4 _ClipPlane;
                half4 _CutCapColor;
            CBUFFER_END

            Varyings ShadowVert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, o);
                float3 ws = TransformObjectToWorld(input.positionOS.xyz);
                o.positionWS = ws;
                o.positionCS = TransformWorldToHClip(ws);
                return o;
            }

            half4 ShadowFrag(Varyings input) : SV_Target
            {
                if (_ClipEnabled > 0.5)
                {
                    float dist = dot(input.positionWS, _ClipPlane.xyz) - _ClipPlane.w;
                    clip(-dist);
                }
                return 0;
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}
