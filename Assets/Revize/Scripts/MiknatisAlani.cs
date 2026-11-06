// 11. bölümde BEDEN'in odadaki mıknatısıyla sayfadaki demir platformları raylarında kaydırıp KAFA'yı taşıtır.
// Level 11: BEDEN's room magnet slides iron platforms along rails on the page to carry KAFA.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Mıknatıs uzaklaşınca platform yerinde kalır; yerleri Bolum.DemirX ağ değişkeninde (iki PC'de aynı) — Platforms stay put; synced via Bolum.DemirX</summary>
    public class MiknatisAlani : MonoBehaviour
    {
        public Bolum Bolum;
        public KutuNet Miknatis;
        public Rigidbody2D[] Platformlar = new Rigidbody2D[2];
        public Vector2[] Raylar = new Vector2[2];   // Her platform merkezinin gidebileceği x aralığı — x range each platform center can travel
        public float[] PlatformY = new float[2];
        public float YakinZ = 55.5f;                // Mıknatıs bu derinlikten sonra sayfayı "görür" — Magnet affects the page beyond this depth
        public float CekmeMenzili = 1.5f;           // Rayın ucundan bu kadar dışarıdayken de çeker — Still pulls this far past the rail end
        public float Hiz = 5f;                      // m/sn: üstündeki KAFA düşmesin — m/s: slow enough that KAFA stays on
        public Renderer DuvarSeridi;                // Odadaki demir şerit (çekerken parlar) — Iron strip in the room (glows while pulling)

        static readonly Color CekimRengi = new Color32(120, 190, 255, 255);
        float[] yerel;
        GolgePlatform[] gp;
        Renderer[][] gorsel;
        Color[][] asil;
        Color seritAsil;
        MaterialPropertyBlock blok;
        bool[] sonCekim;
        bool hazir;

        void Start()
        {
            int n = Platformlar.Length;
            yerel = new float[n]; gp = new GolgePlatform[n]; gorsel = new Renderer[n][]; asil = new Color[n][]; sonCekim = new bool[n];
            for (int i = 0; i < n; i++)
            {
                yerel[i] = Baslangic(i);
                gp[i] = Platformlar[i].GetComponent<GolgePlatform>();
                gorsel[i] = Platformlar[i].GetComponentsInChildren<Renderer>();
                asil[i] = new Color[gorsel[i].Length];
                for (int k = 0; k < gorsel[i].Length; k++) asil[i][k] = Renk(gorsel[i][k]);
                var p = new Vector2(yerel[i], PlatformY[i]);
                Platformlar[i].position = p; Platformlar[i].transform.position = p;
            }
            if (DuvarSeridi) seritAsil = Renk(DuvarSeridi);
            if (Miknatis) Miknatis.HareketeBak = true; // Tutunca kutupları duvara dönsün — Poles face the wall while held
            hazir = true;
        }

        static Color Renk(Renderer r)
        {
            var m = r != null ? r.sharedMaterial : null;
            return m == null ? Color.white : m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
        }

        float Baslangic(int i) => i == 0 ? Bolum.DemirBaslangic.x : Bolum.DemirBaslangic.y;
        static float Al(Vector2 v, int i) => i == 0 ? v.x : v.y;

        bool MiknatisYakin(out float x)
        {
            x = 0f;
            if (Miknatis == null) return false;
            Vector3 p = Miknatis.transform.position;
            x = p.x;
            return p.z >= YakinZ && p.y < 4f;
        }

        bool Cekiyor(int i, bool yakin, float mx) =>
            yakin && mx >= Raylar[i].x - CekmeMenzili && mx <= Raylar[i].y + CekmeMenzili;

        void FixedUpdate()
        {
            if (!hazir || Bolum == null) return;
            float dt = Time.fixedDeltaTime;
            bool yakin = MiknatisYakin(out float mx);
            Vector2 hedef = Bolum.IsSpawned ? Bolum.DemirX.Value : Bolum.DemirBaslangic;

            // Sunucu: platformları mıknatısa kaydırır, yerlerini herkese yazar — Server moves platforms and syncs positions
            if (Sunucu.Mi && Bolum.IsSpawned)
            {
                Vector2 yeni = hedef;
                for (int i = 0; i < Platformlar.Length && i < 2; i++)
                {
                    if (!Cekiyor(i, yakin, mx)) continue;
                    float h = Mathf.Clamp(mx, Raylar[i].x, Raylar[i].y);
                    float v = Mathf.MoveTowards(Al(yeni, i), h, Hiz * dt);
                    if (i == 0) yeni.x = v; else yeni.y = v;
                }
                if (yeni != hedef) Bolum.DemirX.Value = yeni;
                hedef = yeni;
            }

            bool herhangi = false;
            for (int i = 0; i < Platformlar.Length && i < 2; i++)
            {
                float h = Al(hedef, i);
                bool sicrama = Mathf.Abs(h - yerel[i]) > 3f; // Büyük sıçrama = bölüm baştan alındı — Large jump means the level was restarted
                yerel[i] = sicrama ? h : Mathf.MoveTowards(yerel[i], h, Hiz * 1.6f * dt);
                var rb = Platformlar[i];
                Vector2 kh = new Vector2(yerel[i], PlatformY[i]);
                Vector2 hiz = (kh - rb.position) / dt;
                if (gp[i] != null) gp[i].Hiz = sicrama ? Vector2.zero : hiz;
                if (sicrama) { rb.position = kh; rb.transform.position = kh; }
                else rb.MovePosition(kh);

                bool cek = Cekiyor(i, yakin, mx);
                herhangi |= cek;
                if (cek != sonCekim[i]) { sonCekim[i] = cek; Boya(gorsel[i], asil[i], cek); }
            }
            if (DuvarSeridi && herhangi != seritParlak)
            {
                seritParlak = herhangi;
                Boya(new[] { DuvarSeridi }, new[] { seritAsil }, herhangi);
            }
        }

        bool seritParlak;

        void Boya(Renderer[] rs, Color[] asilRenk, bool cek)
        {
            if (blok == null) blok = new MaterialPropertyBlock();
            for (int k = 0; k < rs.Length; k++)
            {
                if (rs[k] == null) continue;
                rs[k].GetPropertyBlock(blok);
                Color c = cek ? Color.Lerp(asilRenk[k], CekimRengi, 0.6f) : asilRenk[k];
                blok.SetColor("_BaseColor", c);
                blok.SetColor("_Color", c);
                rs[k].SetPropertyBlock(blok);
            }
        }
    }
}
