// ============================================================================
// Kafa Nereye Biz Oraya · BuyutecAlani.cs
// Mekanik: Banyodaki büyüteç bulmacası (#25): BEDEN büyüteci aynaya yaklaştırınca KAFA'nın
//          sayfasında mercek açılır, içindeki minik platformlar büyüyüp basılabilir olur.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Banyodaki büyüteç bulmacası (#25): BEDEN büyüteci aynaya yaklaştırınca KAFA'nın sayfasında mercek açılır, içindeki minik platformlar büyüyüp basılabilir olur.
// Bathroom magnifier puzzle (#25): when BEDEN holds the magnifier near the mirror, a lens appears on KAFA's page and tiny platforms inside grow walkable.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Durum büyütecin konumundan; ağ değişkeni yok, çarpışmayı sunucu açar — Derived from magnifier position; no net var, server toggles collision</summary>
    public class BuyutecAlani : MonoBehaviour
    {
        public Bolum Bolum;
        public KutuNet Buyutec;
        public Transform[] Platformlar = new Transform[0];
        public Transform[] Yazilar = new Transform[0];
        public Transform Mercek;
        public Renderer AynaSerit;                       // Odada: büyütecin çalıştığı ayna (yakınken parlar) — In room: the mirror it works on (glows when near)

        public float Yaricap = 3.6f;
        public float YakinZ = 55.5f;                     // Büyüteç bu derinlikten sonra sayfayı "görür" — Past this depth the magnifier "sees" the page
        public float AynaXMin = -1e6f, AynaXMax = 1e6f;  // Aynanın yatay sınırları — Mirror's horizontal bounds
        public float LensY0, LensYOlcek, LensYMin = -100f, LensYMax = 100f;
        public float KucukOlcek = 0.25f;                 // Küçükken asıl boyun bu oranı — Shrunk size as a fraction of full size
        public float YaziBuyuk = 5f;                     // Yazı mercekte bu kat büyür — Text scale inside the lens
        public float Hiz = 4f;

        static readonly Color ParlakRenk = new Color32(190, 150, 255, 255);
        Vector3[] pOlcek, yOlcek;
        float[] ps, ys;
        Collider2D[][] pc;
        Color aynaAsil;
        MaterialPropertyBlock blok;
        bool sonParlak, hazir;

        public static BuyutecAlani Bul(Bolum b) => b != null ? b.GetComponent<BuyutecAlani>() : null;

        /// <summary>Büyüteç aynaya yakın mı (BEDEN'e gösterilir) — Is the magnifier near the mirror (shown to BEDEN)</summary>
        public bool Yakin => Lens(out _);

        void Start()
        {
            int n = Platformlar.Length;
            pOlcek = new Vector3[n]; ps = new float[n]; pc = new Collider2D[n][];
            for (int i = 0; i < n; i++)
            {
                if (Platformlar[i] == null) continue;
                pOlcek[i] = Platformlar[i].localScale;
                pc[i] = Platformlar[i].GetComponents<Collider2D>();
                ps[i] = KucukOlcek;
                Uygula(i);
            }
            int m = Yazilar.Length;
            yOlcek = new Vector3[m]; ys = new float[m];
            for (int i = 0; i < m; i++)
            {
                if (Yazilar[i] == null) continue;
                yOlcek[i] = Yazilar[i].localScale;
                ys[i] = 1f;
            }
            if (AynaSerit)
            {
                var mat = AynaSerit.sharedMaterial;
                aynaAsil = mat == null ? Color.white : mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : mat.color;
            }
            if (Mercek) Mercek.gameObject.SetActive(false);
            hazir = true;
        }

        bool Lens(out Vector2 merkez)
        {
            merkez = Vector2.zero;
            if (Buyutec == null) return false;
            Vector3 p = Buyutec.transform.position;
            if (p.z < YakinZ || p.x < AynaXMin || p.x > AynaXMax) return false;
            float y = Mathf.Clamp(LensY0 + (p.y - 1.4f) * LensYOlcek, LensYMin, LensYMax);
            merkez = new Vector2(p.x, y);
            return true;
        }

        bool Icinde(Vector2 lens, Vector3 nokta) => ((Vector2)nokta - lens).sqrMagnitude <= Yaricap * Yaricap;

        void FixedUpdate()
        {
            if (!hazir) return;
            bool aktif = Bolum == null || Bolum.BuBolumde;
            bool yakin = Lens(out Vector2 lens) && aktif;
            float dt = Time.fixedDeltaTime;
            for (int i = 0; i < Platformlar.Length; i++)
            {
                if (Platformlar[i] == null) continue;
                float hedef = yakin && Icinde(lens, Platformlar[i].position) ? 1f : KucukOlcek;
                float yeni = Mathf.MoveTowards(ps[i], hedef, Hiz * dt);
                if (Mathf.Approximately(yeni, ps[i])) continue;
                ps[i] = yeni;
                Uygula(i);
            }
        }

        void Uygula(int i)
        {
            var t = Platformlar[i];
            float s = ps[i];
            t.localScale = new Vector3(pOlcek[i].x * s, pOlcek[i].y * Mathf.Lerp(0.6f, 1f, s), pOlcek[i].z);
            bool dolu = s >= 0.85f; // Ancak neredeyse tam büyükken üstünde durulur — Only walkable when nearly full size
            if (pc[i] != null) foreach (var c in pc[i]) if (c != null && c.enabled != dolu) c.enabled = dolu;
        }

        void Update()
        {
            if (!hazir) return;
            bool aktif = Bolum == null || Bolum.BuBolumde;
            bool yakin = Lens(out Vector2 lens) && aktif;

            if (Mercek)
            {
                if (Mercek.gameObject.activeSelf != yakin) Mercek.gameObject.SetActive(yakin);
                if (yakin)
                {
                    Mercek.position = new Vector3(lens.x, lens.y, Mercek.position.z);
                    Mercek.localScale = Vector3.one * Yaricap * (1f + Mathf.Sin(Time.time * 3f) * 0.015f);
                }
            }

            for (int i = 0; i < Yazilar.Length; i++)
            {
                if (Yazilar[i] == null) continue;
                float hedef = yakin && Icinde(lens, Yazilar[i].position) ? YaziBuyuk : 1f;
                ys[i] = Mathf.MoveTowards(ys[i], hedef, YaziBuyuk * 3f * Time.deltaTime);
                Yazilar[i].localScale = yOlcek[i] * ys[i];
            }

            if (AynaSerit && yakin != sonParlak)
            {
                sonParlak = yakin;
                if (blok == null) blok = new MaterialPropertyBlock();
                AynaSerit.GetPropertyBlock(blok);
                Color c = yakin ? Color.Lerp(aynaAsil, ParlakRenk, 0.55f) : aynaAsil;
                blok.SetColor("_BaseColor", c);
                blok.SetColor("_Color", c);
                AynaSerit.SetPropertyBlock(blok);
            }
        }
    }
}
