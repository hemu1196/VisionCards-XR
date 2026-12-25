Shader "AnatoCards/AnatomyClippedTransparent"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.87, 0.82, 0.72, 1.0)
        _Smoothness ("Smoothness", Range(0.0, 1.0)) = 0.42
        _EmissionColor ("Emission Color", Color) = (0, 0, 0, 0)
        _Opacity ("Opacity", Range(0.05, 1.0)) = 0.35
        _ClipEnabled ("Clip Enabled", Float) = 0
        _ClipPlane ("Clip Plane (Normal.xyz, Distance)", Vector) = (0, 1, 0, 0)
        _CutCapColor ("Clipped Boundary Color", Color) = (0.14, 0.78, 0.88, 1.0)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "ForwardTransparent"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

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
                    edgeFactor = 1.0 - smoothstep(0.0, 0.0045, -dist);
                }

                float3 N = normalize(input.normalWS);
                if (!isFrontFace) N = -N;
                float3 V = normalize(GetCameraPositionWS() - input.positionWS);
                Light mainLight = GetMainLight();
                float3 L = normalize(mainLight.direction);

                half NdotL = saturate(dot(N, L));
                half fresnel = pow(1.0 - saturate(dot(N, V)), 2.2) * 0.35;
                half3 ambient = SampleSH(N) * 0.75 + half3(0.10, 0.14, 0.18);
                half3 color = _BaseColor.rgb * (ambient + mainLight.color * (NdotL * 0.85 + 0.12))
                            + _EmissionColor.rgb
                            + half3(0.35, 0.82, 0.96) * fresnel;
                if (edgeFactor > 0.01)
                {
                    color = lerp(color, _CutCapColor.rgb, edgeFactor * 0.85);
                }

                return half4(color, saturate(_Opacity + fresnel * 0.25));
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Unlit"
}
