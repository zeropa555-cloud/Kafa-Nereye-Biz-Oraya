using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Kafa'nın 2D defter dünyasına kalemle çizdiği geçici çizgi. Üstüne basılabilir,
    /// birkaç saniye sonra silinir. Her bilgisayarda aynı şekilde oluşturulur (RPC ile).
    /// </summary>
    public class KalemCizgisi : MonoBehaviour
    {
        public const float Omur = 7f;
        public const float Kalinlik = 0.2f;

        static readonly List<KalemCizgisi> hepsi = new List<KalemCizgisi>();
        static Material yedekMalzeme;

        float dogum;
        Transform gorsel;
        Vector3 gorselOlcek;

        public static void Olustur(Vector2 a, Vector2 b)
        {
            Vector2 fark = b - a;
            float boy = fark.magnitude;
            if (boy < 0.05f) return;

            var go = new GameObject("KalemCizgisi");
            go.layer = Katman.D2;
            go.transform.position = (Vector3)((a + b) * 0.5f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(fark.y, fark.x) * Mathf.Rad2Deg);

            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(boy + Kalinlik, Kalinlik);

            // Görsel: yuvarlak uçlu kurşun kalem çizgisi
            var kup = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(kup.GetComponent<Collider>());
            kup.layer = Katman.D2;
            kup.transform.SetParent(go.transform, false);
            kup.transform.localScale = new Vector3(boy + Kalinlik, Kalinlik, 0.6f);
            var r = kup.GetComponent<Renderer>();
            r.sharedMaterial = Malzeme();
            // KAFA'yı oynayanın seçtiği kalem rengi
            var blok = new MaterialPropertyBlock();
            Color renk = Gorunum.KafaKalemRengi();
            blok.SetColor("_BaseColor", renk);
            blok.SetColor("_Color", renk);
            r.SetPropertyBlock(blok);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var c = go.AddComponent<KalemCizgisi>();
            c.dogum = Time.time;
            c.gorsel = kup.transform;
            c.gorselOlcek = kup.transform.localScale;
            hepsi.Add(c);
        }

        public static void HepsiniSil()
        {
            foreach (var c in hepsi) if (c) Destroy(c.gameObject);
            hepsi.Clear();
        }

        static Material Malzeme()
        {
            if (Kaynaklar.I != null && Kaynaklar.I.Kalem != null) return Kaynaklar.I.Kalem;
            if (yedekMalzeme == null)
            {
                var s = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
                yedekMalzeme = new Material(s) { color = new Color32(52, 56, 70, 255) };
            }
            return yedekMalzeme;
        }

        void Update()
        {
            float yas = Time.time - dogum;
            if (yas > Omur)
            {
                hepsi.Remove(this);
                Destroy(gameObject);
                return;
            }
            // Son 1.5 saniyede incelerek silinir (uyarı)
            float kalan = Omur - yas;
            if (kalan < 1.5f && gorsel)
            {
                float k = Mathf.Lerp(0.25f, 1f, kalan / 1.5f);
                bool yanip = Mathf.Repeat(kalan * 6f, 1f) > 0.5f;
                gorsel.localScale = new Vector3(gorselOlcek.x, gorselOlcek.y * (yanip ? k : k * 0.6f), gorselOlcek.z);
            }
        }

        void OnDestroy() { hepsi.Remove(this); }
    }
}
