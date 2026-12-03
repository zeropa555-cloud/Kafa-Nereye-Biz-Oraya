// ============================================================================
// Kafa Nereye Biz Oraya · KalemCizgisi.cs
// Mekanik: KAFA'nın sayfaya kalemle çizdiği, üstüne basılabilen ve birkaç saniye sonra silinen
//          geçici çizgiyi oluşturur.
// Neden:   KAFA'ya kendi yolunu çizme yeteneği vermek; geçici olması planlama gerektiriyor.
// ============================================================================

// KAFA'nın sayfaya kalemle çizdiği, üstüne basılabilen ve birkaç saniye sonra silinen geçici çizgiyi oluşturur.
// Renkli kalemler (#36): limon sarısı zikzak zıplatır, buz mavisi parlak kaydırır, kahverengi noktalı büyür. Kozmetik kalemler düz çizgi kalır.
// Creates the temporary pen line KAFA draws on the page; it can be stood on and fades after a few seconds.
// Coloured pens (#36): lemon zigzag bounces, glossy ice blue slides, dotted brown grows. Cosmetic pens stay solid lines.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Mürekkep türü — Ink type</summary>
    public enum MurekkepTuru : byte { Normal = 0, Ziplatan = 1, Kaygan = 2, Buyuyen = 3 }

    /// <summary>Her bilgisayarda RPC ile aynı şekilde oluşturulur — Spawned identically on every machine via RPC</summary>
    public class KalemCizgisi : MonoBehaviour
    {
        public const float Omur = 7f;
        public const float Kalinlik = 0.2f;
        public const float BuyumeKati = 2.5f;      // Kahverengi çizgi bu kata kadar uzar — Brown line grows up to this factor
        public const float BuyumeSuresi = 2f;

        /// <summary>Özel mürekkep renkleri (kozmetik kalemlerde olmayan renkler) — Special ink colors (not used by cosmetic pens)</summary>
        public static readonly Color32 Sari = new Color32(240, 228, 60, 255);
        public static readonly Color32 BuzMavi = new Color32(150, 222, 246, 255);
        public static readonly Color32 Kahve = new Color32(122, 74, 38, 255);

        static readonly List<KalemCizgisi> hepsi = new List<KalemCizgisi>();
        static Material yedekMalzeme;

        public MurekkepTuru Tur { get; private set; }

        float dogum, omur, boy;
        Transform gorsel;
        Vector3 gorselOlcek;
        BoxCollider2D kutu;
        readonly List<Transform> noktalar = new List<Transform>();

        public static void Olustur(Vector2 a, Vector2 b, MurekkepTuru tur = MurekkepTuru.Normal)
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

            var c = go.AddComponent<KalemCizgisi>();
            c.Tur = tur;
            c.boy = boy;
            c.kutu = col;
            c.dogum = Time.time;
            c.omur = tur == MurekkepTuru.Buyuyen ? 12f : Omur;

            // Görseller bir kabın içinde: sonda kap incelir — Visuals live in a holder that thins out at the end
            var kap = new GameObject("Gorsel").transform;
            kap.SetParent(go.transform, false);
            kap.gameObject.layer = Katman.D2;
            c.gorsel = kap;
            c.gorselOlcek = Vector3.one;

            switch (tur)
            {
                case MurekkepTuru.Ziplatan:
                    {
                        // Zikzak: küçük eğik parçalar — Zigzag: short slanted pieces
                        int n = Mathf.Max(2, Mathf.CeilToInt((boy + Kalinlik) / 0.32f));
                        float adim = (boy + Kalinlik) / n, gen = 0.11f;
                        for (int i = 0; i < n; i++)
                        {
                            float x0 = -(boy + Kalinlik) / 2f + i * adim, x1 = x0 + adim;
                            float y0 = i % 2 == 0 ? -gen : gen, y1 = -y0;
                            var p = Parca(kap, new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, 0f), new Vector3(Mathf.Sqrt(adim * adim + 4f * gen * gen) + 0.06f, 0.09f, 0.6f), Sari);
                            p.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(y1 - y0, adim) * Mathf.Rad2Deg);
                        }
                        break;
                    }
                case MurekkepTuru.Kaygan:
                    // Parlak buz: açık mavi gövde + üstte beyaz parıltı — Glossy ice: light blue body + white shine on top
                    Parca(kap, Vector3.zero, new Vector3(boy + Kalinlik, Kalinlik, 0.6f), BuzMavi);
                    Parca(kap, new Vector3(0f, Kalinlik * 0.28f, -0.31f), new Vector3((boy + Kalinlik) * 0.85f, 0.04f, 0.02f), Color.white);
                    for (float x = -boy / 2f + 0.3f; x < boy / 2f; x += 1.1f)
                        Parca(kap, new Vector3(x, -0.02f, -0.31f), new Vector3(0.18f, 0.04f, 0.02f), new Color32(235, 250, 255, 255)).localRotation = Quaternion.Euler(0f, 0f, 35f);
                    break;
                case MurekkepTuru.Buyuyen:
                    {
                        // Noktalı: sonuna kadar uzayacak boyda noktalar; görünenler büyüdükçe açılır — Dotted: dots for the full grown length, revealed as it grows
                        float tam = boy * BuyumeKati + Kalinlik;
                        for (float x = -tam / 2f + 0.15f; x <= tam / 2f; x += 0.42f)
                            c.noktalar.Add(Parca(kap, new Vector3(x, 0f, 0f), new Vector3(0.26f, 0.26f, 0.6f), Kahve));
                        c.NoktalariGuncelle(boy + Kalinlik);
                        break;
                    }
                default:
                    // KAFA'yı oynayanın seçtiği kalem rengi — Pen color chosen by the KAFA player
                    Parca(kap, Vector3.zero, new Vector3(boy + Kalinlik, Kalinlik, 0.6f), Gorunum.KafaKalemRengi());
                    break;
            }
            hepsi.Add(c);
        }

        static Transform Parca(Transform ebeveyn, Vector3 konum, Vector3 olcek, Color renk)
        {
            var kup = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(kup.GetComponent<Collider>());
            kup.layer = Katman.D2;
            kup.transform.SetParent(ebeveyn, false);
            kup.transform.localPosition = konum;
            kup.transform.localScale = olcek;
            var r = kup.GetComponent<Renderer>();
            r.sharedMaterial = Malzeme();
            var blok = new MaterialPropertyBlock();
            blok.SetColor("_BaseColor", renk);
            blok.SetColor("_Color", renk);
            r.SetPropertyBlock(blok);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return kup.transform;
        }

        void NoktalariGuncelle(float uzunluk)
        {
            foreach (var d in noktalar)
            {
                bool acik = Mathf.Abs(d.localPosition.x) <= uzunluk / 2f;
                if (d.gameObject.activeSelf != acik) d.gameObject.SetActive(acik);
            }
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
            if (yas > omur)
            {
                hepsi.Remove(this);
                Destroy(gameObject);
                return;
            }
            // Kahverengi çizgi iki ucundan uzar — The brown line grows from both ends
            if (Tur == MurekkepTuru.Buyuyen && yas <= BuyumeSuresi + 0.1f)
            {
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(yas / BuyumeSuresi));
                float uzunluk = boy * Mathf.Lerp(1f, BuyumeKati, t) + Kalinlik;
                if (kutu) kutu.size = new Vector2(uzunluk, Kalinlik);
                NoktalariGuncelle(uzunluk);
            }
            // Son 1,5 saniyede incelerek silinir (uyarı) — Thins out over the last 1.5 s as a warning
            float kalan = omur - yas;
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
