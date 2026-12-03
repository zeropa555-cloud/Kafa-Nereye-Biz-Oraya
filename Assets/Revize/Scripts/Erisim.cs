// ============================================================================
// Kafa Nereye Biz Oraya · Erisim.cs
// Mekanik: Tuş atamayı ve erişim ayarlarını (altyazı boyutu, renk körü modu, yüksek kontrast)
//          yönetir.
// Neden:   Renk körü ve işitme zorluğu olan oyuncuların da oynayabilmesi için.
// ============================================================================

// Tuş atamayı ve erişim ayarlarını (altyazı boyutu, renk körü modu, yüksek kontrast) yönetir.
// Handles key rebinding and accessibility settings (subtitle size, color-blind mode, high contrast).

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Atanabilir eylemler; sıra Erişim sayfasındaki listeyle aynı — Bindable actions; order matches the Accessibility page list</summary>
    public enum Eylem
    {
        KafaSol, KafaSag, KafaZipla,
        BedenIleri, BedenGeri, BedenSol, BedenSag, BedenZipla, BedenEgil, BedenSabitle, BedenFirlat, BedenKos,
        Isaret, KutuSifirla, BasKonus, Mikrofon
    }

    /// <summary>Tuşlar PlayerPrefs'te (kn_tus_*); yön okları KAFA için hep çalışır — Keys in PlayerPrefs (kn_tus_*); arrows always work for KAFA</summary>
    public static class Tuslar
    {
        public static readonly Key[] Varsayilan =
        {
            Key.A, Key.D, Key.Space,
            Key.W, Key.S, Key.A, Key.D, Key.Space, Key.C, Key.F, Key.E, Key.LeftShift,
            Key.Q, Key.R, Key.V, Key.T
        };

        public static readonly string[] Adlar =
        {
            "KAFA · sola", "KAFA · sağa", "KAFA · zıpla",
            "BEDEN · ileri", "BEDEN · geri", "BEDEN · sola", "BEDEN · sağa", "BEDEN · zıpla", "BEDEN · eğil",
            "BEDEN · sabitle", "BEDEN · fırlat", "BEDEN · koş",
            "İşaret (ping)", "Kutuları sıfırla", "Bas-konuş", "Mikrofon aç/kapat"
        };

        static Key[] onbellek;

        public static Key Al(Eylem e)
        {
            if (onbellek == null)
            {
                onbellek = new Key[Varsayilan.Length];
                for (int i = 0; i < onbellek.Length; i++)
                    onbellek[i] = (Key)PlayerPrefs.GetInt("kn_tus_" + i, (int)Varsayilan[i]);
            }
            return onbellek[(int)e];
        }

        /// <summary>Atar; tuş aynı grupta kullanılıyorsa ikisi yer değiştirir — Binds; swaps if the key is used in the same group</summary>
        public static bool Ata(Eylem e, Key k)
        {
            Al(e);
            bool takas = false;
            for (int i = 0; i < onbellek.Length; i++)
            {
                if (i == (int)e || onbellek[i] != k || !AyniGrup((Eylem)i, e)) continue;
                onbellek[i] = onbellek[(int)e];
                PlayerPrefs.SetInt("kn_tus_" + i, (int)onbellek[i]);
                takas = true;
            }
            onbellek[(int)e] = k;
            PlayerPrefs.SetInt("kn_tus_" + (int)e, (int)k);
            PlayerPrefs.Save();
            return takas;
        }

        public static void Sifirla()
        {
            for (int i = 0; i < Varsayilan.Length; i++) PlayerPrefs.DeleteKey("kn_tus_" + i);
            PlayerPrefs.Save();
            onbellek = null;
        }

        // KAFA ve BEDEN tuşları bağımsız; ortak tuşlar ikisiyle de çakışmamalı — KAFA/BEDEN keys independent; shared keys must not clash with either
        static int Grup(Eylem e) => e <= Eylem.KafaZipla ? 0 : e <= Eylem.BedenKos ? 1 : 2;
        static bool AyniGrup(Eylem a, Eylem b) { int x = Grup(a), y = Grup(b); return x == y || x == 2 || y == 2; }

        public static KeyControl Kontrol(Keyboard kb, Eylem e)
        {
            var k = Al(e);
            return k == Key.None ? null : kb[k];
        }

        public static bool Basili(Keyboard kb, Eylem e) { var c = Kontrol(kb, e); return c != null && c.isPressed; }
        public static bool Basildi(Keyboard kb, Eylem e) { var c = Kontrol(kb, e); return c != null && c.wasPressedThisFrame; }
        public static bool Birakildi(Keyboard kb, Eylem e) { var c = Kontrol(kb, e); return c != null && c.wasReleasedThisFrame; }

        public static string Ad(Eylem e) => TusAdi(Al(e));

        public static string TusAdi(Key k)
        {
            switch (k)
            {
                case Key.Space: return "Space";
                case Key.LeftShift: case Key.RightShift: return "Shift";
                case Key.LeftCtrl: case Key.RightCtrl: return "Ctrl";
                case Key.LeftAlt: case Key.RightAlt: return "Alt";
                case Key.Tab: return "Tab";
                case Key.Enter: return "Enter";
                case Key.Backspace: return "Bksp";
                case Key.UpArrow: return "↑";
                case Key.DownArrow: return "↓";
                case Key.LeftArrow: return "←";
                case Key.RightArrow: return "→";
                case Key.None: return "-";
            }
            string s = k.ToString();
            if (s.StartsWith("Digit")) return s.Substring(5);
            if (s.StartsWith("Numpad")) return "Num" + s.Substring(6);
            return s.ToUpperInvariant();
        }

        /// <summary>Atanamaz: menü, sekme, işlev tuşları, hızlı mesajlar (1–4) — Unbindable: menu, tab, function keys, quick messages (1–4)</summary>
        public static bool Yasak(Key k) =>
            k == Key.None || k == Key.Escape || k == Key.Tab || k == Key.M ||
            (k >= Key.F1 && k <= Key.F12) || (k >= Key.Digit1 && k <= Key.Digit4);
    }

    public static class Erisim
    {
        public static int AltyaziBoyut   // 0 küçük, 1 orta, 2 büyük — 0 small, 1 medium, 2 large
        {
            get => PlayerPrefs.GetInt("kn_altyazi", 1);
            set { PlayerPrefs.SetInt("kn_altyazi", Mathf.Clamp(value, 0, 2)); PlayerPrefs.Save(); }
        }

        public static bool AltyaziArka
        {
            get => PlayerPrefs.GetInt("kn_altyazi_arka", 1) == 1;
            set { PlayerPrefs.SetInt("kn_altyazi_arka", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool RenkKoru
        {
            get => PlayerPrefs.GetInt("kn_renkkoru", 0) == 1;
            set { PlayerPrefs.SetInt("kn_renkkoru", value ? 1 : 0); PlayerPrefs.Save(); RenkKoruModu.Yenile(); }
        }

        /// <summary>Tek basışla fırlatma: E'ye bir bas güç dolsun, bir daha bas fırlat (basılı tutmak gerekmez) — One-press throw: press E to charge, press again to throw</summary>
        public static bool TekBasisFirlat
        {
            get => PlayerPrefs.GetInt("kn_tekbasis", 0) == 1;
            set { PlayerPrefs.SetInt("kn_tekbasis", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Görsel ses işaretleri: önemli seslerde ekranın solunda yazı — Visual sound cues: captions on the left for important sounds</summary>
        public static bool SesIsaretleri
        {
            get => PlayerPrefs.GetInt("kn_sesisareti", 0) == 1;
            set { PlayerPrefs.SetInt("kn_sesisareti", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Oyun içi arayüz boyutu: 0 = %100, 1 = %115, 2 = %130 — In-game HUD size</summary>
        public static int ArayuzBoyut
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt("kn_arayuz", 0), 0, 2);
            set { PlayerPrefs.SetInt("kn_arayuz", Mathf.Clamp(value, 0, 2)); PlayerPrefs.Save(); ArayuzDegisti?.Invoke(); }
        }
        public static float ArayuzOlcek => ArayuzBoyut == 2 ? 1.3f : ArayuzBoyut == 1 ? 1.15f : 1f;
        public static event System.Action ArayuzDegisti;

        /// <summary>Yüksek kontrast: etkileşimli nesnelere kalın renkli çerçeve — High contrast: thick colored outline on interactive objects</summary>
        public static bool YuksekKontrast
        {
            get => PlayerPrefs.GetInt("kn_kontrast", 0) == 1;
            set { PlayerPrefs.SetInt("kn_kontrast", value ? 1 : 0); PlayerPrefs.Save(); YuksekKontrastModu.Yenile(); }
        }

        /// <summary>Altyazı punto (orta = 34, eski değer) — Subtitle size (medium = 34, legacy value)</summary>
        public static int AltyaziPunto => AltyaziBoyut == 0 ? 28 : AltyaziBoyut == 2 ? 44 : 34;

        static readonly string[] BoyutAdlari = { "KÜÇÜK", "ORTA", "BÜYÜK" };
        public static string BoyutAdi => BoyutAdlari[Mathf.Clamp(AltyaziBoyut, 0, 2)];

        /// <summary>Ara sahne / bitiş altyazısı: İngilizce seçiliyse İngilizce — Cutscene / ending subtitle: English if selected</summary>
        public static string Altyazi(Replik r)
        {
            if (Dil.Ingilizce)
            {
                if (!string.IsNullOrEmpty(r.En)) return r.En;
                if (Dil.IngilizceAltyazi.TryGetValue(r.Id ?? "", out var en)) return en;
            }
            return r.Tr;
        }

        public static void AltyaziUygula(Text t, int temelPunto)
        {
            if (t == null) return;
            int p = Mathf.RoundToInt(temelPunto * AltyaziPunto / 34f);
            if (t.fontSize != p) t.fontSize = p;
            var o = t.GetComponent<Outline>();
            if (o == null) { o = t.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, 0.85f); o.effectDistance = new Vector2(2f, -2f); }
            o.enabled = AltyaziArka;
        }
    }

    /// <summary>Renk körü: kırmızı → macenta, yeşil → camgöbeği; kapatınca geri döner — Color-blind: red → magenta, green → cyan; reverts when off</summary>
    public class RenkKoruModu : MonoBehaviour
    {
        static RenkKoruModu I;
        static readonly Color Tehlike = new Color32(230, 60, 200, 255);
        static readonly Color Guvenli = new Color32(40, 200, 230, 255);

        readonly Dictionary<Material, Color> malzeme = new Dictionary<Material, Color>();
        readonly Dictionary<Graphic, Color> grafik = new Dictionary<Graphic, Color>();
        readonly Dictionary<SpriteRenderer, Color> sprite = new Dictionary<SpriteRenderer, Color>();
        float sonTarama = -10f;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), ColorId = Shader.PropertyToID("_Color");

        void Awake() { I = this; }

        public static void Yenile()
        {
            if (I == null) return;
            if (!Erisim.RenkKoru) I.GeriAl();
            I.sonTarama = -10f;
        }

        static bool Donustur(Color c, out Color yeni)
        {
            yeni = c;
            Color.RGBToHSV(c, out float h, out float s, out float v);
            if (s < 0.45f || v < 0.3f) return false;
            float d = h * 360f;
            if (d < 14f || d > 344f) { yeni = new Color(Tehlike.r * v, Tehlike.g * v, Tehlike.b * v, c.a); return true; }
            if (d > 85f && d < 165f) { yeni = new Color(Guvenli.r * v, Guvenli.g * v, Guvenli.b * v, c.a); return true; }
            return false;
        }

        void LateUpdate()
        {
            if (!Erisim.RenkKoru || Time.unscaledTime - sonTarama < 0.5f) return;
            sonTarama = Time.unscaledTime;
            foreach (var r in FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                if (r is SpriteRenderer sr)
                {
                    // Dönüşen renkler aralık dışında: tekrar taramada yeniden dönmez — Converted colors fall outside range: not re-converted on rescan
                    if (Donustur(sr.color, out var y)) { if (!sprite.ContainsKey(sr)) sprite[sr] = sr.color; sr.color = y; }
                    continue;
                }
                if (r is ParticleSystemRenderer) continue;
                var m = r.sharedMaterial;
                if (m == null) continue;
                int id = m.HasProperty(BaseColor) ? BaseColor : m.HasProperty(ColorId) ? ColorId : -1;
                if (id < 0) continue;
                var c = m.GetColor(id);
                if (!Donustur(c, out var yc)) continue;
                var ornek = r.material; // Örnek malzeme: kalıcı varlığa dokunma — Instance material: don't touch the asset
                if (!malzeme.ContainsKey(ornek)) malzeme[ornek] = c;
                ornek.SetColor(id, yc);
            }
            foreach (var g in FindObjectsByType<Graphic>(FindObjectsInactive.Exclude))
            {
                if (g is Text) continue;
                // Kod bazı renkleri her kare yazar: her taramada yeniden dönüştür — Code rewrites some colors each frame: convert on every scan
                if (Donustur(g.color, out var y)) { if (!grafik.ContainsKey(g)) grafik[g] = g.color; g.color = y; }
            }
        }

        void GeriAl()
        {
            foreach (var kv in malzeme)
                if (kv.Key != null) { if (kv.Key.HasProperty(BaseColor)) kv.Key.SetColor(BaseColor, kv.Value); if (kv.Key.HasProperty(ColorId)) kv.Key.SetColor(ColorId, kv.Value); }
            foreach (var kv in grafik) if (kv.Key != null) kv.Key.color = kv.Value;
            foreach (var kv in sprite) if (kv.Key != null && Donustur(kv.Value, out var y) && kv.Key.color == y) kv.Key.color = kv.Value;
            malzeme.Clear(); grafik.Clear(); sprite.Clear();
        }
    }

    /// <summary>
    /// Yüksek kontrast: kutular, musluk, şalter, plakalar, camlar, gölge basamakları ve tehlikeler kalın çerçeve alır.
    /// Çerçeve kaynağın görünürlüğünü izler: gizli platform KAFA'ya görünmüyorsa çerçevesi de görünmez.
    /// High contrast: boxes, tap, switches, plates, glass, shadow steps and hazards get a thick outline.
    /// The outline mirrors its source's visibility: a hidden platform KAFA can't see stays hidden.
    /// </summary>
    [DefaultExecutionOrder(1000)] // RolIpucu gibi görünürlük betiklerinden sonra — After visibility scripts like RolIpucu
    public class YuksekKontrastModu : MonoBehaviour
    {
        static YuksekKontrastModu I;
        static readonly Color Oda = new Color32(255, 214, 0, 255);     // Odada sarı — Yellow in the room
        static readonly Color Sayfa = new Color32(22, 22, 34, 255);    // Açık sayfada koyu — Dark on the light page
        static readonly Color Tehlike = new Color32(235, 40, 40, 255); // Silgi / tehlike kırmızı — Eraser / hazard red
        static readonly Color Gizli = new Color32(0, 200, 255, 255);   // Gizli platform camgöbeği — Hidden platform cyan

        static readonly System.Type[] Hedefler =
        {
            typeof(KutuNet), typeof(SuMuslugu), typeof(Salter2D), typeof(CamParca), typeof(GolgePlatform),
            typeof(Tehlike2D), typeof(BaskiPlakasiNet), typeof(HedefNet), typeof(AynaIsigi), typeof(ZamanSaati),
            typeof(TakasNoktasi), typeof(BolumCikisi), typeof(KapiInen), typeof(RolIpucu), typeof(MutfakAleti), typeof(VantilatorAleti), typeof(MuzikKutusuAleti), typeof(TersAleti), typeof(RenkliKalemAleti), typeof(SapanAleti), typeof(DominoAleti), typeof(BalonAleti), typeof(PencereAleti), typeof(SandikAleti), typeof(MakaraAleti), typeof(KatlamaAleti), typeof(DaktiloAleti), typeof(SaksiAleti), typeof(SulamaAleti), typeof(KarAleti), typeof(TrenAleti), typeof(SlaytAleti)
        };

        class Cerceve { public Renderer Kaynak, Kendi; }
        readonly Dictionary<Renderer, Cerceve> cerceveler = new Dictionary<Renderer, Cerceve>();
        readonly List<Renderer> silinecek = new List<Renderer>();
        Shader shader;
        float sonTarama = -10f;
        MaterialPropertyBlock blok;
        static readonly int RenkId = Shader.PropertyToID("_Color"), KalinId = Shader.PropertyToID("_Kalin"), CekId = Shader.PropertyToID("_Cek");
        readonly Dictionary<Color, Material> malzemeler = new Dictionary<Color, Material>();

        void Awake() { I = this; blok = new MaterialPropertyBlock(); }

        public static void Yenile()
        {
            if (I == null) return;
            if (!Erisim.YuksekKontrast) I.Temizle();
            I.sonTarama = -10f;
        }

        Material Malzeme(Color c)
        {
            if (malzemeler.TryGetValue(c, out var m) && m != null) return m;
            m = new Material(shader) { name = "Cerceve", color = c };
            m.SetColor(RenkId, c);
            malzemeler[c] = m;
            return m;
        }

        void LateUpdate()
        {
            if (!Erisim.YuksekKontrast) return;
            if (shader == null) { shader = Shader.Find("KafaNereye/Cerceve"); if (shader == null) return; }
            if (Time.unscaledTime - sonTarama > 1f) { sonTarama = Time.unscaledTime; Tara(); }

            // Görünürlüğü kaynağa eşitle — Mirror the source's visibility
            silinecek.Clear();
            foreach (var kv in cerceveler)
            {
                var c = kv.Value;
                if (c.Kaynak == null || c.Kendi == null) { silinecek.Add(kv.Key); continue; }
                bool gorunur = c.Kaynak.enabled && c.Kaynak.gameObject.activeInHierarchy;
                if (c.Kendi.enabled != gorunur) c.Kendi.enabled = gorunur;
                if (c.Kendi.gameObject.layer != c.Kaynak.gameObject.layer) c.Kendi.gameObject.layer = c.Kaynak.gameObject.layer;
            }
            foreach (var r in silinecek) { if (cerceveler.TryGetValue(r, out var c) && c.Kendi) Destroy(c.Kendi.gameObject); cerceveler.Remove(r); }
        }

        void Tara()
        {
            foreach (var tip in Hedefler)
                foreach (var o in FindObjectsByType(tip, FindObjectsInactive.Exclude))
                {
                    var bilesen = o as Component;
                    if (bilesen == null) continue;
                    // Gizli platformlar dışındaki RolIpucu'lar (ör. sahte cam işareti) çerçevelenmez — Only hidden-platform RolIpucu objects get outlined
                    if (bilesen is RolIpucu && !bilesen.name.StartsWith("Gizli")) continue;
                    Color renk = bilesen is Tehlike2D ? Tehlike : bilesen is RolIpucu ? Gizli : bilesen.gameObject.layer == Katman.D2 ? Sayfa : Oda;
                    foreach (var r in bilesen.GetComponentsInChildren<MeshRenderer>(true))
                        if (!cerceveler.ContainsKey(r)) Ekle(r, renk);
                }
        }

        void Ekle(MeshRenderer r, Color renk)
        {
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null || r.GetComponent<TextMesh>() != null || r.name == "Cerceve") return;
            if (r.transform.parent != null && r.transform.parent.name == "SabitIsareti") return; // Sabit kutu çizgileri zaten belirgin — Pinned-box edges are already visible
            var go = new GameObject("Cerceve");
            go.layer = r.gameObject.layer;
            go.transform.SetParent(r.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Malzeme(renk);
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            // Kalınlık nesnenin en ince yerine göre: ince plakalar da çerçeve alır — Thickness from the thinnest side: thin plates get outlined too
            Vector3 b = r.bounds.size;
            float ince = Mathf.Max(0.02f, Mathf.Min(b.x, Mathf.Min(b.y, b.z)));
            float kalin = Mathf.Clamp(ince * 0.25f, 0.02f, go.layer == Katman.D2 ? 0.09f : 0.06f);
            blok.Clear();
            blok.SetColor(RenkId, renk);
            blok.SetFloat(KalinId, kalin);
            blok.SetFloat(CekId, ince * 0.5f);
            mr.SetPropertyBlock(blok);
            cerceveler[r] = new Cerceve { Kaynak = r, Kendi = mr };
        }

        void Temizle()
        {
            foreach (var kv in cerceveler) if (kv.Value.Kendi) Destroy(kv.Value.Kendi.gameObject);
            cerceveler.Clear();
        }
    }
}
