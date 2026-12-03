// ============================================================================
// Kafa Nereye Biz Oraya · KaranlikSayfa.cs
// Mekanik: Karanlık sayfa bölümünde (12. bölüm) BEDEN'in kafa fenerinin sayfada aydınlattığı
//          halkayı hesaplar; KAFA platformları sadece bu halkada görür.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Karanlık sayfa bölümünde (12. bölüm) BEDEN'in kafa fenerinin sayfada aydınlattığı halkayı hesaplar; KAFA platformları sadece bu halkada görür.
// In the Dark Page level (level 12) it computes the circle BEDEN's headlamp lights on the page; KAFA only sees platforms inside it.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Dolaplar ışığı keser; platformlar karanlıkta da sağlam, sadece görünmez; ışık senkron konumdan hesaplanır — Platforms stay solid; light from synced pose</summary>
    public class KaranlikSayfa : MonoBehaviour
    {
        public Bolum Bolum;
        public GameObject[] Gizliler;
        public Rect Sayfa;                     // ışığın düşebileceği sayfa alanı (x, y) — page area the light can reach
        public float Yaricap = 3.2f;
        public float DuvarZ = 59.95f;
        public float BasYuksekligi = 1.35f;    // fener BEDEN'in alnında — lamp sits on BEDEN's forehead

        Renderer[] rs;
        Bounds[] sinir;
        SpriteRenderer isik2D, isik3D;
        bool[] gorunur;
        Vector2 yumusak;
        bool vardi;

        void Start()
        {
            var spr = HalkaSprite();
            isik2D = Halka("FenerIsigi2D", spr, Katman.D2, new Color(1f, 0.93f, 0.6f, 0.55f));
            isik3D = Halka("FenerIsigi3D", spr, Katman.D3, new Color(1f, 0.9f, 0.45f, 0.85f));
            Yenile(Gizliler);
        }

        /// <summary>Karanlıkta saklanacak parçaları yeniden belirle; atölye her kurulumda çağırır — Reset hidden pieces; workshop calls on each build</summary>
        public void Yenile(GameObject[] gizliler)
        {
            if (rs != null) foreach (var r in rs) if (r) r.enabled = true;
            Gizliler = gizliler ?? new GameObject[0];
            var liste = new System.Collections.Generic.List<Renderer>();
            foreach (var g in Gizliler) if (g) liste.AddRange(g.GetComponentsInChildren<Renderer>(true));
            rs = liste.ToArray();
            gorunur = new bool[rs.Length];
            sinir = new Bounds[rs.Length];
            for (int i = 0; i < rs.Length; i++) { sinir[i] = rs[i].bounds; rs[i].enabled = !isActiveAndEnabled; } // sayfa parçaları sabit: sınırlar bir kez alınır — pieces are static, bounds cached once
        }

        void OnEnable()
        {
            // Yeniden açılınca hepsi görünür sayılsın ki ilk karede ışık dışındakiler gizlensin — Mark all visible so the first frame hides the rest
            if (gorunur != null) for (int i = 0; i < gorunur.Length; i++) gorunur[i] = true;
        }

        SpriteRenderer Halka(string ad, Sprite spr, int katman, Color renk)
        {
            var go = new GameObject(ad);
            go.layer = katman;
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spr;
            sr.color = renk;
            float olcek = Yaricap * 2f / spr.bounds.size.x;
            go.transform.localScale = new Vector3(olcek, olcek, 1f);
            sr.enabled = false;
            return sr;
        }

        static Sprite halkaSprite;
        static Sprite HalkaSprite()
        {
            if (halkaSprite != null) return halkaSprite;
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                    float a = Mathf.Clamp01((1f - d) / 0.35f);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply();
            halkaSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
            return halkaSprite;
        }

        /// <summary>Fenerin sayfada aydınlattığı nokta (duvara bakmıyorsa ya da önü kapalıysa yok) — Lit point on the page, if any</summary>
        bool IsikNoktasi(out Vector2 p)
        {
            p = default;
            var gk = GovdeKontrol.I;
            var od = OyunDurumu.I;
            if (gk == null || od == null || !gk.IsSpawned || od.BolumNo.Value != Bolum.No) return false;
            Vector3 o = gk.Cc.transform.position + Vector3.up * BasYuksekligi;
            Vector3 d = gk.BakisYonu;
            if (d.z < 0.05f) return false;
            float t = (DuvarZ - o.z) / d.z;
            if (t <= 0f || t > 40f) return false;
            // Arada dolap, kutu vb. varsa ışık sayfaya ulaşmaz — Furniture in between blocks the light
            if (Physics.Raycast(o, d, t - 0.15f, Katman.Maske3D, QueryTriggerInteraction.Ignore)) return false;
            Vector3 v = o + d * t;
            p = new Vector2(v.x, v.y);
            return Sayfa.Contains(p);
        }

        void Update()
        {
            if (rs == null || isik2D == null) return;
            bool var_ = IsikNoktasi(out Vector2 p);
            if (var_) yumusak = vardi ? Vector2.Lerp(yumusak, p, 1f - Mathf.Exp(-20f * Time.deltaTime)) : p;
            vardi = var_;

            isik2D.enabled = isik3D.enabled = var_;
            if (var_)
            {
                isik2D.transform.position = new Vector3(yumusak.x, yumusak.y, 1.3f);
                isik3D.transform.position = new Vector3(yumusak.x, yumusak.y, DuvarZ - 0.03f);
            }
            for (int i = 0; i < rs.Length; i++)
            {
                if (rs[i] == null) continue;
                bool g = false;
                if (var_)
                {
                    Bounds b = sinir[i];
                    float dx = Mathf.Max(b.min.x - yumusak.x, 0f, yumusak.x - b.max.x);
                    float dy = Mathf.Max(b.min.y - yumusak.y, 0f, yumusak.y - b.max.y);
                    float esik = gorunur[i] ? Yaricap * 1.05f : Yaricap * 0.9f; // histerezis: kenarda titremesin — hysteresis so it doesn't flicker
                    g = dx * dx + dy * dy < esik * esik;
                }
                if (g != gorunur[i]) { gorunur[i] = g; rs[i].enabled = g; }
            }
        }

        void OnDisable()
        {
            if (isik2D) isik2D.enabled = false;
            if (isik3D) isik3D.enabled = false;
            // Bölüm dışında görünür kalsın (düzenleyici, sunum geçişleri) — Stay visible outside the level (editor, transitions)
            if (rs != null) foreach (var r in rs) if (r) r.enabled = true;
        }
    }
}
