// ============================================================================
// Kafa Nereye Biz Oraya · SesIsareti.cs
// Mekanik: Görsel ses işareti (Erişim+): önemli bir ses çalınca ekranın sol kenarında kısa bir yazı
//          çıkar, duymayan oyuncu da ne olduğunu bilir.
// Neden:   Duymayan oyuncunun da sesli ipuçlarını kaçırmaması için (erişilebilirlik).
// ============================================================================

// Görsel ses işareti (Erişim+): önemli bir ses çalınca ekranın sol kenarında kısa bir yazı çıkar, duymayan oyuncu da ne olduğunu bilir.
// Visual sound cue (Access+): when an important sound plays, a short caption appears on the left edge so players who can't hear still know.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KafaNereye
{
    public class SesIsareti : MonoBehaviour
    {
        static SesIsareti I;
        const int EnFazla = 4;      // Aynı anda en çok 4 işaret — At most 4 cues at once
        const float Sure = 2.2f;    // Ekranda kalma süresi — Time on screen

        class Isaret { public RectTransform Kok; public Image Arka, Serit; public Text Yazi; public float Zaman = -10f; public string Metin; }
        readonly List<Isaret> isaretler = new List<Isaret>();
        Font font;

        /// <summary>Ses işareti göster (ayar kapalıysa hiçbir şey yapmaz) — Show a cue (does nothing when the setting is off)</summary>
        public static void Goster(string metin, Color renk)
        {
            if (I == null || !Erisim.SesIsaretleri || string.IsNullOrEmpty(metin)) return;
            I.Ekle(metin, renk);
        }

        /// <summary>Oyun sesleri için hazır yazılar; sık sesler (zıplama, tık) bilerek yok — Captions for game sounds; frequent ones (jump, tick) left out on purpose</summary>
        public static void SesCaldi(KafaNereye.Ses s)
        {
            switch (s)
            {
                case KafaNereye.Ses.CamKirildi: Goster("Cam kırıldı", new Color32(120, 200, 255, 255)); break;
                case KafaNereye.Ses.Plaka: Goster("Plaka basıldı", new Color32(255, 214, 0, 255)); break;
                case KafaNereye.Ses.HedefVuruldu: Goster("Hedef vuruldu", new Color32(255, 214, 0, 255)); break;
                case KafaNereye.Ses.KapiAcildi: Goster("Kapı açıldı", new Color32(80, 214, 120, 255)); break;
                case KafaNereye.Ses.Dustu: Goster("Biri düştü", new Color32(235, 70, 70, 255)); break;
                case KafaNereye.Ses.Ping: Goster("İşaret (ping)", new Color32(255, 170, 60, 255)); break;
                case KafaNereye.Ses.BolumBitti: Goster("Bölüm bitti", new Color32(80, 214, 120, 255)); break;
            }
        }

        public void Kur(Font metinFont)
        {
            I = this;
            font = metinFont;
            var cgo = new GameObject("SesIsareti_Canvas");
            cgo.transform.SetParent(transform, false);
            var c = cgo.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 12;
            var o = cgo.AddComponent<CanvasScaler>();
            o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            o.referenceResolution = new Vector2(1920, 1080);
            o.matchWidthOrHeight = 0.5f;
            for (int i = 0; i < EnFazla; i++) isaretler.Add(Yap(cgo.transform, i));
        }

        Isaret Yap(Transform ebeveyn, int i)
        {
            var k = new Isaret();
            var go = new GameObject("Isaret" + i, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            k.Kok = go.GetComponent<RectTransform>();
            k.Kok.anchorMin = k.Kok.anchorMax = new Vector2(0f, 0.5f);
            k.Kok.pivot = new Vector2(0f, 0.5f);
            k.Kok.sizeDelta = new Vector2(330, 50);
            k.Arka = go.GetComponent<Image>();
            k.Arka.color = new Color(0.08f, 0.08f, 0.11f, 0.85f);
            k.Arka.raycastTarget = false;
            var s = new GameObject("Serit", typeof(RectTransform), typeof(Image));
            s.transform.SetParent(go.transform, false);
            var sr = s.GetComponent<RectTransform>();
            sr.anchorMin = new Vector2(0f, 0f); sr.anchorMax = new Vector2(0f, 1f);
            sr.pivot = new Vector2(0f, 0.5f); sr.sizeDelta = new Vector2(8f, 0f); sr.anchoredPosition = Vector2.zero;
            k.Serit = s.GetComponent<Image>();
            k.Serit.raycastTarget = false;
            var y = new GameObject("Yazi", typeof(RectTransform), typeof(Text));
            y.transform.SetParent(go.transform, false);
            var yr = y.GetComponent<RectTransform>();
            yr.anchorMin = Vector2.zero; yr.anchorMax = Vector2.one;
            yr.offsetMin = new Vector2(22f, 0f); yr.offsetMax = new Vector2(-10f, 0f);
            k.Yazi = y.GetComponent<Text>();
            k.Yazi.font = font;
            k.Yazi.fontSize = 24;
            k.Yazi.alignment = TextAnchor.MiddleLeft;
            k.Yazi.color = Color.white;
            k.Yazi.raycastTarget = false;
            k.Yazi.horizontalOverflow = HorizontalWrapMode.Overflow;
            DilCevirici.Atla(k.Yazi); // Çeviriyi kendimiz yapıyoruz — We translate it ourselves
            go.SetActive(false);
            return k;
        }

        void Ekle(string metin, Color renk)
        {
            string yazi = "[ " + Dil.T(metin) + " ]";
            // Aynı ses art arda çalarsa yenisini açma, süresini tazele — Same cue again: refresh it instead of stacking
            foreach (var k in isaretler)
                if (k.Kok.gameObject.activeSelf && k.Metin == yazi) { k.Zaman = Time.unscaledTime; return; }
            Isaret bos = null;
            foreach (var k in isaretler) if (!k.Kok.gameObject.activeSelf && (bos == null)) bos = k;
            if (bos == null) { bos = isaretler[0]; foreach (var k in isaretler) if (k.Zaman < bos.Zaman) bos = k; }
            bos.Metin = yazi;
            bos.Yazi.text = yazi;
            bos.Serit.color = renk;
            bos.Zaman = Time.unscaledTime;
            bos.Kok.sizeDelta = new Vector2(Mathf.Max(220f, bos.Yazi.preferredWidth + 44f), 50f);
            bos.Kok.gameObject.SetActive(true);
        }

        void Update()
        {
            // Yeniler üstte, eskiler aşağı kayar — Newest on top, older ones slide down
            isaretler.Sort((a, b) => b.Zaman.CompareTo(a.Zaman));
            int sira = 0;
            float olcek = Erisim.ArayuzOlcek;
            foreach (var k in isaretler)
            {
                float t = Time.unscaledTime - k.Zaman;
                bool goster = t < Sure && Erisim.SesIsaretleri;
                if (k.Kok.gameObject.activeSelf != goster) k.Kok.gameObject.SetActive(goster);
                if (!goster) continue;
                float giris = Mathf.Clamp01(t / 0.15f), cikis = Mathf.Clamp01((Sure - t) / 0.4f);
                Vector2 hedef = new Vector2(20f, 60f - sira * 58f * olcek);
                k.Kok.anchoredPosition = new Vector2(Mathf.Lerp(-k.Kok.sizeDelta.x, hedef.x, 1f - Mathf.Pow(1f - giris, 3f)), hedef.y);
                k.Kok.localScale = new Vector3(olcek, olcek, 1f);
                var a = k.Arka.color; a.a = 0.85f * cikis; k.Arka.color = a;
                var s = k.Serit.color; s.a = cikis; k.Serit.color = s;
                var y = k.Yazi.color; y.a = cikis; k.Yazi.color = y;
                sira++;
            }
        }
    }
}
