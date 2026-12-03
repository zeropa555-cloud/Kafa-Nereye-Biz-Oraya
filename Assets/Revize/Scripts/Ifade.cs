// ============================================================================
// Kafa Nereye Biz Oraya · Ifade.cs
// Mekanik: Duygu ifadeleri (5-8 ya da kumandada LT + yön): karakterin başının üstünde balon çıkar,
//          ortağın ekranında da görünür.
// Neden:   Mikrofonu olmayan oyuncuların da hızlı iletişim kurabilmesi için.
// ============================================================================

// Duygu ifadeleri (5-8 ya da kumandada LT + yön): karakterin başının üstünde balon çıkar, ortağın ekranında da görünür.
// Emotes (5-8, or LT + d-pad on a gamepad): a bubble pops above the character and shows on the partner's screen too.

using UnityEngine;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>İfade listesi ve dünyadaki balon — Emote list and the in-world bubble</summary>
    public static class Ifade
    {
        public static readonly string[] Idler = { "gul", "sasir", "alkis", "kalp" };
        /// <summary>Ekrandaki yazı: "KAFA güldü" — HUD line: "KAFA laughed"</summary>
        public static readonly string[] Fiiller = { "güldü", "şaşırdı", "alkışladı", "kalp gönderdi" };
        public static readonly string[] FiillerSen = { "güldün", "şaşırdın", "alkışladın", "kalp gönderdin" };
        public static readonly string[] Adlar = { "Gül", "Şaşır", "Alkış", "Kalp" };
        public static int Sayi => Idler.Length;

        static Sprite[] ikonlar;
        static Sprite daire;

        public static Sprite Ikon(int no)
        {
            if (ikonlar == null)
            {
                ikonlar = new Sprite[Idler.Length];
                for (int i = 0; i < Idler.Length; i++)
                {
                    var t = Resources.Load<Texture2D>("Ifade/" + Idler[i]);
                    if (t != null) ikonlar[i] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
                }
            }
            return no >= 0 && no < ikonlar.Length ? ikonlar[no] : null;
        }

        /// <summary>Kodla çizilen yumuşak kenarlı daire — Code-drawn soft-edged circle</summary>
        static Sprite Daire()
        {
            if (daire != null) return daire;
            const int n = 128;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var p = new Color32[n * n];
            float r = n * 0.5f - 1f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n * 0.5f, n * 0.5f));
                    byte a = (byte)(Mathf.Clamp01(r - d) * 255f);
                    p[y * n + x] = new Color32(255, 255, 255, a);
                }
            t.SetPixels32(p);
            t.Apply();
            daire = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return daire;
        }

        /// <summary>Her iki bilgisayarda çağrılır (IfadeGosterRpc) — Called on both PCs</summary>
        public static void Goster(Rol rol, int no)
        {
            if (no < 0 || no >= Idler.Length) return;
            if (Arayuz.I != null) Arayuz.I.IfadeGoster(rol, no);
            var gk = GovdeKontrol.I;
            if (gk == null) return;
            Transform hedef = rol == Rol.Kafa ? (gk.Rb2 != null ? gk.Rb2.transform : null) : (gk.Cc != null ? gk.Cc.transform : null);
            if (hedef == null) return;
            Balon(hedef, rol, no);
            SesYonetici.Cal(Ses.Ping, 1.2f + no * 0.12f);
        }

        static void Balon(Transform hedef, Rol rol, int no)
        {
            int katman = rol == Rol.Kafa ? Katman.D2 : Katman.D3;
            var go = new GameObject("IfadeBalonu", typeof(RectTransform), typeof(Canvas));
            go.layer = katman;
            var tuval = go.GetComponent<Canvas>();
            tuval.renderMode = RenderMode.WorldSpace;
            tuval.sortingOrder = 50;
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100f, 100f);
            go.transform.localScale = Vector3.one * 0.012f;

            var halka = Resim(go.transform, Daire(), Renkler.Of(rol), 100f, katman);
            Resim(go.transform, Daire(), new Color32(250, 248, 242, 255), 86f, katman);
            var ikon = Resim(go.transform, Ikon(no), new Color32(23, 24, 29, 255), 60f, katman);
            if (ikon.sprite == null) ikon.enabled = false;
            halka.raycastTarget = false;

            var b = go.AddComponent<IfadeBalonu>();
            b.Hedef = hedef;
            b.Yukari = rol == Rol.Kafa ? 2.1f : 2.5f;
            b.Katman = katman;
        }

        static Image Resim(Transform t, Sprite s, Color c, float boy, int katman)
        {
            var g = new GameObject("Resim", typeof(RectTransform), typeof(Image));
            g.layer = katman;
            g.transform.SetParent(t, false);
            var im = g.GetComponent<Image>();
            im.sprite = s; im.color = c; im.raycastTarget = false; im.preserveAspect = true;
            im.rectTransform.sizeDelta = new Vector2(boy, boy);
            return im;
        }
    }

    /// <summary>Balon karakteri izler, kameraya döner, büyüyüp yükselir ve söner — Bubble follows, faces the camera, pops, rises and fades</summary>
    public class IfadeBalonu : MonoBehaviour
    {
        public Transform Hedef;
        public float Yukari;
        public int Katman;
        const float Omur = 2.2f;
        float baslangic;
        CanvasGroup grup;

        void Start()
        {
            baslangic = Time.unscaledTime;
            grup = gameObject.AddComponent<CanvasGroup>();
            grup.interactable = false;
            grup.blocksRaycasts = false;
        }

        void LateUpdate()
        {
            float t = Time.unscaledTime - baslangic;
            if (t > Omur || Hedef == null) { Destroy(gameObject); return; }
            transform.position = Hedef.position + Vector3.up * (Yukari + t * 0.25f);
            var kam = KameraRig.Kamera;
            if (kam != null && (kam.cullingMask & (1 << Katman)) == 0 && KameraRig.Ortak != null) kam = KameraRig.Ortak;
            if (kam != null) transform.rotation = kam.transform.rotation;
            float giris = Mathf.Clamp01(t / 0.18f);
            float olcek = Mathf.Lerp(0.4f, 1f, 1f - Mathf.Pow(1f - giris, 3f)) + Mathf.Sin(Mathf.Clamp01(t / 0.35f) * Mathf.PI) * 0.15f;
            transform.localScale = Vector3.one * 0.012f * olcek;
            grup.alpha = Mathf.Clamp01((Omur - t) / 0.4f);
        }
    }
}
