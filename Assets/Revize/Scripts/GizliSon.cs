// ============================================================================
// Kafa Nereye Biz Oraya · GizliSon.cs
// Mekanik: Gizli son (#39): bütün defter parçaları bulunduysa bitişten sonra parçalar uçup tek bir
//          sayfada birleşir ve defterin sahibinin gizli notu yazılır.
// Neden:   Keşfetmeyi ödüllendirmek ve hikâyeye bir sır katmak için.
// ============================================================================

// Gizli son (#39): bütün defter parçaları bulunduysa bitişten sonra parçalar uçup tek bir sayfada birleşir ve defterin sahibinin gizli notu yazılır.
// Secret ending (#39): if every notebook piece was found, after the ending the pieces fly in, join into one page and the notebook owner's hidden note is written out.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KafaNereye
{
    public class GizliSon : MonoBehaviour
    {
        public static bool Aktif { get; private set; }

        /// <summary>Defterin sahibinin gizli notu — The notebook owner's hidden note</summary>
        public const string Not =
            "Sevgili okuyan,\n\n" +
            "Bu defteri yazarken kafamla bedenim hep başka yerlerdeydi. Biri sayfada hayal kuruyor, öbürü odada iş görüyordu.\n\n" +
            "Sayfaları yırtıp her yere saçtım; kimse bulamaz sandım.\n\n" +
            "Ama siz ikiniz birlikte her parçayı buldunuz.\n" +
            "Demek ki kafa nereye giderse, biz oraya.\n\n" +
            "— Defterin sahibi";

        Font baslikFont, metinFont;
        RectTransform sayfa;
        Text baslik, yazi, gec;
        Image karartma;
        readonly List<RectTransform> parcalar = new List<RectTransform>();
        readonly List<Vector2> baslar = new List<Vector2>(), hedefler = new List<Vector2>();
        readonly List<float> donusler = new List<float>();
        float t0;
        string notCeviri;

        public static void Ac(Font baslikF, Font metinF)
        {
            if (Aktif) return;
            var go = new GameObject("GizliSon");
            var g = go.AddComponent<GizliSon>();
            g.baslikFont = baslikF; g.metinFont = metinF;
            g.Kur();
        }

        void Kur()
        {
            Aktif = true;
            t0 = Time.unscaledTime;
            var tuval = gameObject.AddComponent<Canvas>();
            tuval.renderMode = RenderMode.ScreenSpaceOverlay;
            tuval.sortingOrder = 900;
            var olcek = gameObject.AddComponent<CanvasScaler>();
            olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            olcek.referenceResolution = new Vector2(1920, 1080);
            olcek.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();

            karartma = Resim(transform, "Karartma", new Color(0.04f, 0.04f, 0.06f, 0f));
            Tam(karartma.rectTransform);

            var s = Resim(transform, "Sayfa", new Color(0.98f, 0.95f, 0.86f, 0f));
            sayfa = s.rectTransform;
            Yer(sayfa, new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(820f, 900f));
            // Defter çizgileri ve kenar çizgisi — Ruled lines and margin
            for (int i = 0; i < 18; i++)
            {
                var c = Resim(sayfa, "Cizgi", new Color(0.45f, 0.62f, 0.88f, 0.45f));
                Yer(c.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -90f - i * 44f), new Vector2(760f, 2f));
            }
            var kenar = Resim(sayfa, "Kenar", new Color(0.88f, 0.3f, 0.25f, 0.6f));
            Yer(kenar.rectTransform, new Vector2(0f, 0.5f), new Vector2(90f, 0f), new Vector2(3f, 880f));

            // Parçalar: her bölüm için bir tane, dışarıdan uçup ızgaraya oturur — Pieces: one per level, fly in and settle into a grid
            int n = Mathf.Max(1, DefterParcasi.Toplam);
            int sutun = 5, satir = Mathf.CeilToInt(n / (float)sutun);
            Vector2 hucre = new Vector2(820f / sutun, 900f / satir);
            var rnd = new System.Random(39);
            for (int i = 0; i < n; i++)
            {
                var p = Resim(transform, "Parca_" + (i + 1), new Color(0.96f, 0.92f, 0.8f, 1f));
                var o = p.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0.55f, 0.45f, 0.3f, 0.6f); o.effectDistance = new Vector2(2f, -2f);
                int cx = i % sutun, cy = i / sutun;
                Vector2 hedef = new Vector2(-410f + hucre.x * (cx + 0.5f), -20f + 450f - hucre.y * (cy + 0.5f));
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                Vector2 bas = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 1300f;
                Yer(p.rectTransform, new Vector2(0.5f, 0.5f), bas, hucre - new Vector2(4f, 4f));
                parcalar.Add(p.rectTransform); baslar.Add(bas); hedefler.Add(hedef);
                donusler.Add(((float)rnd.NextDouble() - 0.5f) * 720f);
            }

            baslik = Yazi(transform, Dil.T("GİZLİ SON  ·  Defterin kayıp sayfası"), baslikFont, 46, new Color32(255, 213, 74, 255), TextAnchor.MiddleCenter);
            Yer(baslik.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(1400f, 70f));
            yazi = Yazi(sayfa, "", metinFont, 34, new Color32(30, 40, 90, 255), TextAnchor.UpperLeft);
            yazi.horizontalOverflow = HorizontalWrapMode.Wrap;
            yazi.lineSpacing = 1.15f;
            Yer(yazi.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(30f, -20f), new Vector2(660f, 760f));
            gec = Yazi(transform, Dil.T("Kapatmak için bir tuşa bas"), metinFont, 24, new Color(1f, 1f, 1f, 0f), TextAnchor.MiddleCenter);
            Yer(gec.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(900f, 40f));
            notCeviri = Dil.T(Not);
            Basarim.Ac("defter_tamam");
            SesYonetici.Cal(Ses.Boyut, 0.7f);
        }

        void Update()
        {
            float t = Time.unscaledTime - t0;
            karartma.color = new Color(0.04f, 0.04f, 0.06f, Mathf.Clamp01(t / 0.6f) * 0.92f);
            // 0-3 sn: parçalar uçar — pieces fly in
            for (int i = 0; i < parcalar.Count; i++)
            {
                float u = Mathf.Clamp01((t - 0.3f - i * 0.06f) / 1.2f);
                float e = 1f - Mathf.Pow(1f - u, 3f);
                parcalar[i].anchoredPosition = Vector2.LerpUnclamped(baslar[i], hedefler[i], e);
                parcalar[i].localRotation = Quaternion.Euler(0f, 0f, donusler[i] * (1f - e));
            }
            // 3-4 sn: parçalar tek sayfada erir — pieces melt into one page
            float bir = Mathf.Clamp01((t - 0.3f - parcalar.Count * 0.06f - 1.2f) / 0.8f);
            var sc = sayfa.GetComponent<Image>(); sc.color = new Color(0.98f, 0.95f, 0.86f, bir);
            foreach (var p in parcalar) { var im = p.GetComponent<Image>(); var c = im.color; c.a = 1f - bir; im.color = c; p.GetComponent<Outline>().effectColor = new Color(0.55f, 0.45f, 0.3f, 0.6f * (1f - bir)); }
            // Sonra not harf harf yazılır — Then the note is written out letter by letter
            float yaziBas = 0.3f + parcalar.Count * 0.06f + 2.2f;
            int harf = Mathf.Clamp(Mathf.FloorToInt((t - yaziBas) * 28f), 0, notCeviri.Length);
            yazi.text = notCeviri.Substring(0, harf);
            gec.color = new Color(1f, 1f, 1f, Mathf.Clamp01((t - 4f) / 0.6f) * 0.8f);

            var kb = Keyboard.current; var fare = Mouse.current;
            bool tus = (kb != null && kb.anyKey.wasPressedThisFrame) || (fare != null && fare.leftButton.wasPressedThisFrame) || Kumanda.GecBasildi();
            if (t > 4f && tus)
            {
                // Yazı bitmediyse önce tamamla, sonra kapat — If still typing, finish it first, then close
                if (harf < notCeviri.Length) { t0 -= (notCeviri.Length - harf) / 28f + 0.1f; return; }
                Kapat();
            }
            else if (t > yaziBas + notCeviri.Length / 28f + 20f) Kapat();
        }

        void Kapat()
        {
            Aktif = false;
            Destroy(gameObject);
        }

        // ---- Küçük yardımcılar — Small helpers ----
        static Image Resim(Transform ebeveyn, string ad, Color renk)
        {
            var go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            var im = go.GetComponent<Image>();
            im.color = renk; im.raycastTarget = false;
            return im;
        }

        static Text Yazi(Transform ebeveyn, string metin, Font f, int boy, Color renk, TextAnchor hiza)
        {
            var go = new GameObject("Yazi", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(ebeveyn, false);
            var tx = go.GetComponent<Text>();
            tx.font = f != null ? f : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tx.fontSize = boy; tx.color = renk; tx.alignment = hiza; tx.text = metin; tx.raycastTarget = false;
            tx.supportRichText = true;
            return tx;
        }

        static void Tam(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }

        static void Yer(RectTransform rt, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            rt.anchorMin = rt.anchorMax = capa; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = konum; rt.sizeDelta = boyut;
        }
    }
}
