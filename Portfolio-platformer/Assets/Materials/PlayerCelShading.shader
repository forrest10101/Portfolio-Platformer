Shader "Custom/Player Cel Shading"
{
    Properties
    {
        _LitColor ("Lit Color", Color) = (0.224, 0.302, 0.678, 1)
        _ShadowColor ("Shadow Color", Color) = (0.031, 0.043, 0.220, 1)
        _Cutoff ("Shade Cutoff", Range(-1, 1)) = 0.3
        _LightDirection ("Light Direction (World XYZ)", Vector) = (-0.5, 1, 0.5, 0)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _LitColor;
            half4 _ShadowColor;
            float _Cutoff;
            float4 _LightDirection;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "CelShading"
            Tags { "LightMode" = "UniversalForwardOnly" }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 normalWS = SafeNormalize(input.normalWS);
                float3 lightDirectionWS = SafeNormalize(_LightDirection.xyz);
                float facing = dot(normalWS, lightDirectionWS);
                half lit = step(_Cutoff, facing);
                return half4(lerp(_ShadowColor.rgb, _LitColor.rgb, lit), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment

            float4 DepthVertex(float3 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS);
            }

            float DepthFragment(float4 positionCS : SV_POSITION) : SV_Target
            {
                return positionCS.z;
            }
            ENDHLSL
        }
    }
}
