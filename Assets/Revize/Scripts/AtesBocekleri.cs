// ============================================================================
// Kafa Nereye Biz Oraya · AtesBocekleri.cs
// Mekanik: Gece bahçesindeki (12. bölüm) ateş böceklerini süzdürür: her biri kendi küçük dairesinde
//          yavaşça uçar ve hafifçe yükselip alçalır.
// Neden:   Gece bahçesinin atmosferi için; sadece görsel.
// ============================================================================

// Gece bahçesindeki (12. bölüm) ateş böceklerini süzdürür: her biri kendi küçük dairesinde yavaşça uçar ve hafifçe yükselip alçalır.
// Makes the fireflies in the night garden (level 12) drift: each slowly circles its own small loop and bobs up and down. Visual only.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Çocukların (ateş böcekleri) başlangıç yerlerini tutar ve etraflarında süzdürür — Keeps the children's start points and drifts them around</summary>
    public class AtesBocekleri : MonoBehaviour
    {
        public float Yaricap = 0.6f, Hiz = 0.5f;

        Transform[] bocekler;
        Vector3[] merkez;
        float[] faz;

        void Start()
        {
            int n = transform.childCount;
            bocekler = new Transform[n]; merkez = new Vector3[n]; faz = new float[n];
            for (int i = 0; i < n; i++)
            {
                bocekler[i] = transform.GetChild(i);
                merkez[i] = bocekler[i].localPosition;
                faz[i] = i * 1.7f;
            }
        }

        void Update()
        {
            if (bocekler == null) return;
            float t = Time.time * Hiz;
            for (int i = 0; i < bocekler.Length; i++)
            {
                if (!bocekler[i]) continue;
                float a = t + faz[i], hiz = 0.7f + (i % 5) * 0.12f;
                bocekler[i].localPosition = merkez[i] + new Vector3(Mathf.Cos(a * hiz) * Yaricap, Mathf.Sin(a * 2.3f) * 0.25f, Mathf.Sin(a * hiz) * Yaricap * 0.7f);
            }
        }
    }
}
