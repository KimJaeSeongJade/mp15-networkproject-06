// 축제 전구 빛무리: 카메라를 보는 가산 스프라이트. uv0 = 모서리(-1~1), uv1 = (크기, 깜빡임 위상)
Shader "PaintArena/FestoonGlow"
{
    Properties { _Intensity("Intensity", Float) = 1 _Scroll("Scroll", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Intensity; float _Scroll;
            CBUFFER_END
            struct A { float3 p : POSITION; float2 uv : TEXCOORD0; float2 d : TEXCOORD1; half4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half3 c : TEXCOORD1; };
            V vert(A i)
            {
                V o;
                float3 view = TransformWorldToView(TransformObjectToWorld(i.p));
                view.xy += i.uv * i.d.x;
                view.z += .3;
                o.p = TransformWViewToHClip(view);
                o.uv = i.uv;
                float t = abs(frac(i.d.y + _Scroll) - .5);
                o.c = i.c.rgb * _Intensity * lerp(.25, 1, smoothstep(.4, .1, t));
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half r = saturate(1 - length(i.uv));
                return half4(i.c * (r * r * .55 + smoothstep(.72, .95, r) * .8), 1);
            }
            ENDHLSL
        }
    }
}
