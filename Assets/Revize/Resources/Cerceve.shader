// Yüksek kontrast çerçevesi: nesnenin biraz büyütülmüş arka yüzlerini düz renkle çizer (YuksekKontrastModu).
// High-contrast outline: draws the slightly enlarged back faces of an object in a flat color (YuksekKontrastModu).
Shader "KafaNereye/Cerceve"
{
    Properties
    {
        _Color ("Renk — Color", Color) = (1, 0.85, 0, 1)
        _Kalin ("Kalınlık — Thickness", Float) = 0.05
        _Cek ("Kameraya çekme — Pull to camera", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Cerceve"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex Kose
            #pragma fragment Renk
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Kalin;
                float _Cek;
            CBUFFER_END

            struct Girdi { float4 konum : POSITION; };
            struct Cikti { float4 konum : SV_POSITION; };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                float3 dunya = TransformObjectToWorld(g.konum.xyz);
                // Her eksende dışarı sabit kalınlıkta şişir (uzun ince platformlar da eşit çerçeve alır) — Inflate outward by a fixed thickness on each axis (long thin platforms get an even rim too)
                float3 s = sign(g.konum.xyz);
                dunya += (s.x * TransformObjectToWorldDir(float3(1, 0, 0))
                        + s.y * TransformObjectToWorldDir(float3(0, 1, 0))
                        + s.z * TransformObjectToWorldDir(float3(0, 0, 1))) * _Kalin;
                // Arka yüzleri kameraya biraz çek: zemine/sayfaya gömülmesin — Pull back faces toward the camera so the floor/page doesn't hide them
                dunya += normalize(_WorldSpaceCameraPos - dunya) * _Cek;
                c.konum = TransformWorldToHClip(dunya);
                return c;
            }

            half4 Renk(Cikti c) : SV_Target { return _Color; }
            ENDHLSL
        }
    }
}
