// ============================================================================
// Kafa Nereye Biz Oraya · PencereAlani.cs
// Mekanik: Çatı penceresi (#47, Çatı Katı 1. bölüm): BEDEN odadaki pencerenin kolunu sol tık basılı
//          tutarak çevirir.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Çatı penceresi (#47, Çatı Katı 1. bölüm): BEDEN odadaki pencerenin kolunu sol tık basılı tutarak çevirir.
// Pencere açıldıkça içeri giren ışık sayfada yana kayar; karanlıktaki tahta platformlar sadece ışığın altındayken sağlamdır.
// Her yeni basışta kol ters yöne döner (açar / kapatır). KAFA "biraz daha", "dur" diye yön verir.
// Skylight (#47, Attic level 1): BEDEN holds left click to turn the crank of the room's skylight.
// As the window opens, the light falling in slides sideways on the page; the wooden platforms in the dark are only solid inside the light.
// Each new press turns the crank the other way (open / close). KAFA guides with "a bit more", "stop".

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class PencereAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public Transform Isik;                     // Sayfadaki ışık hüzmesi (saydam dörtgen) — Light shaft on the page (transparent quad)
        public float IsikX0, IsikX1;               // Pencere kapalıyken / tam açıkken ışığın x'i — Light x when closed / fully open
        public float IsikYariGenislik = 3.2f;      // Işığın yarı genişliği — Half width of the light
        public Collider2D[] Platformlar;           // Sadece ışıktayken sağlam — Solid only while lit
        public Renderer[] PlatformGorselleri;      // Karanlıkta sönük, ışıkta parlak — Dim in the dark, bright in the light
        public Color KaranlikRenk = new Color32(92, 78, 66, 255), AydinlikRenk = new Color32(236, 190, 110, 255);
        [Header("Oda (3D)")]
        public Transform Kanat;                    // Menteşesinden dönen cam kanat — Glass sash turning on its hinge
        public float KanatAciAcik = 70f;
        public Transform Kol;                      // Dönen kol — Turning crank
        public Transform OdaIsigi;                 // Odada yere düşen ışık lekesi — Light patch on the room floor
        public Transform Huzme;                    // Pencereden lekeye uzanan ışık hüzmesi (ileri ekseni boyunca ölçeklenir) — Light shaft from the window to the patch
        public Transform HuzmeGovde;               // Hüzmenin saydam gövdesi (z'de boy) — The shaft's transparent body (length in z)
        public float OdaIsikX0, OdaIsikX1;
        public Transform Merkez;
        [Header("Ayar")]
        public float Hiz = 0.12f;                  // Saniyede açılma — Opening per second
        public float Menzil = 3.5f;

        static readonly List<PencereAlani> hepsi = new List<PencereAlani>();
        static readonly int renkId = Shader.PropertyToID("_BaseColor"), renkId2 = Shader.PropertyToID("_Color");
        MaterialPropertyBlock mpb;
        float gorunen, kolAci, isikTaban = -1f;
        float[] parlaklik;
        Quaternion kanatTaban;

        public static PencereAlani Bul(Bolum b) => b != null ? b.GetComponent<PencereAlani>() : null;

        public float Aciklik => Bolum != null && Bolum.IsSpawned ? Bolum.PencereAciklik.Value : 0f;
        public bool Cevriliyor => Bolum != null && Bolum.IsSpawned && Bolum.PencereCevriliyor.Value;
        public bool Aciliyor => Bolum == null || !Bolum.IsSpawned || Bolum.PencereAcilacak.Value;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        /// <summary>Işığın sayfadaki x'i; pencere kapalıysa ışık yok — Light x on the page; no light when closed</summary>
        public float IsikX(float a) => Mathf.Lerp(IsikX0, IsikX1, a);
        public bool IsikVar(float a) => a > 0.02f;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            mpb = new MaterialPropertyBlock();
            parlaklik = new float[PlatformGorselleri != null ? PlatformGorselleri.Length : 0];
            if (Kanat) kanatTaban = Kanat.localRotation;
            if (Isik) isikTaban = Isik.localScale.x;
            Carpisma(0f);
            PlatformlariGuncelle(0f, true);
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN kola bastı: her yeni basışta yön değişir; uçtaysa geri döner — BEDEN pressed the crank: direction flips each press; at an end it turns back</summary>
        public void Bas(bool tekBasis)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            if (tekBasis && Bolum.PencereCevriliyor.Value) { Bolum.PencereCevriliyor.Value = false; return; }
            float a = Bolum.PencereAciklik.Value;
            bool ac = a <= 0.01f ? true : a >= 0.99f ? false : !Bolum.PencereAcilacak.Value;
            Bolum.PencereAcilacak.Value = ac;
            Bolum.PencereCevriliyor.Value = true;
        }

        public void Birak()
        {
            if (Bolum != null && Bolum.IsServer && Bolum.PencereCevriliyor.Value) Bolum.PencereCevriliyor.Value = false;
        }

        public static void HepsiniBirak()
        {
            foreach (var p in hepsi) if (p != null) p.Birak();
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın pencere kolu — Fallback: crank horizontally near the chest point</summary>
        public static PencereAlani Yakindaki(Vector3 goz, float menzil)
        {
            PencereAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var p in hepsi)
            {
                if (p == null || p.Merkez == null || !p.isActiveAndEnabled) continue;
                Vector3 f = p.Merkez.position - goz; f.y = 0f;
                float d = f.magnitude - 0.8f;
                if (d <= menzil && d < enYakin) { enYakin = d; en = p; }
            }
            return en;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned) return;
            if (Sunucu.Mi)
            {
                if (!Aktif) { if (Bolum.PencereCevriliyor.Value) Bolum.PencereCevriliyor.Value = false; }
                else if (Bolum.PencereCevriliyor.Value)
                {
                    if (BedenUzak()) Bolum.PencereCevriliyor.Value = false;
                    else
                    {
                        float a = Bolum.PencereAciklik.Value + (Bolum.PencereAcilacak.Value ? 1f : -1f) * Hiz * Time.fixedDeltaTime;
                        if (a >= 1f || a <= 0f) { a = Mathf.Clamp01(a); Bolum.PencereCevriliyor.Value = false; }
                        Bolum.PencereAciklik.Value = a;
                    }
                }
            }
            // Çarpışma ağdaki değere göre (sunucu KAFA'yı burada yürütür) — Collision follows the networked value (the server runs KAFA here)
            Carpisma(Aciklik);
        }

        bool BedenUzak()
        {
            var gk = GovdeKontrol.I;
            if (gk == null || gk.Cc == null || Merkez == null) return false;
            Vector3 f = Merkez.position - gk.Cc.transform.position; f.y = 0f;
            return f.magnitude - 0.8f > Menzil;
        }

        /// <summary>Işığın altındaki platformlar sağlam — Platforms under the light are solid</summary>
        void Carpisma(float a)
        {
            bool isik = IsikVar(a);
            float x = IsikX(a);
            if (Platformlar != null)
                for (int i = 0; i < Platformlar.Length; i++)
                {
                    var c = Platformlar[i];
                    if (c == null) continue;
                    bool lit = isik && Mathf.Abs(c.transform.position.x - x) <= IsikYariGenislik;   // Kapalı çarpıştırıcının sınırı boş döner, o yüzden konum — A disabled collider has empty bounds, so use the position
                    if (c.enabled != lit) c.enabled = lit;
                }
        }

        /// <summary>Platform renkleri: karanlıkta sönük, ışıkta parlak, yumuşak geçiş — Platform colours: dim in the dark, bright in the light, eased</summary>
        void PlatformlariGuncelle(float a, bool ani)
        {
            bool isik = IsikVar(a);
            float x = IsikX(a);
            if (PlatformGorselleri == null || mpb == null) return;
            for (int i = 0; i < PlatformGorselleri.Length; i++)
            {
                var r = PlatformGorselleri[i];
                if (r == null) continue;
                bool lit = isik && Mathf.Abs(r.bounds.center.x - x) <= IsikYariGenislik;
                parlaklik[i] = ani ? (lit ? 1f : 0f) : Mathf.MoveTowards(parlaklik[i], lit ? 1f : 0f, Time.deltaTime * 6f);
                Color renk = Color.Lerp(KaranlikRenk, AydinlikRenk, parlaklik[i]);
                r.GetPropertyBlock(mpb);
                mpb.SetColor(renkId, renk);
                mpb.SetColor(renkId2, renk);
                r.SetPropertyBlock(mpb);
            }
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            float dt = Time.deltaTime;
            float a = Aciklik;
            gorunen = Mathf.MoveTowards(gorunen, a, 0.6f * dt);
            if (Mathf.Abs(gorunen - a) > 0.2f) gorunen = a;
            PlatformlariGuncelle(a, false);

            // Sayfadaki ışık: x'i açıklığa göre; açılırken genişleyip belirir — Page light: x follows the opening; fades in as it opens
            if (Isik)
            {
                Vector3 p = Isik.position; p.x = IsikX(gorunen); Isik.position = p;
                float k = IsikVar(gorunen) ? Mathf.Clamp01(gorunen / 0.08f) : 0f;
                Vector3 s = Isik.localScale; s.x = Mathf.Max(0.001f, isikTaban * k); Isik.localScale = s;
            }
            if (OdaIsigi)
            {
                Vector3 p = OdaIsigi.position; p.x = Mathf.Lerp(OdaIsikX0, OdaIsikX1, gorunen); OdaIsigi.position = p;
                OdaIsigi.gameObject.SetActive(IsikVar(gorunen));
            }
            // Hüzme pencereden lekeye bakar ve boyu ona göre uzar — The shaft aims from the window at the patch and stretches to reach it
            if (Huzme && OdaIsigi)
            {
                bool acik = IsikVar(gorunen);
                if (Huzme.gameObject.activeSelf != acik) Huzme.gameObject.SetActive(acik);
                Vector3 yon = OdaIsigi.position - Huzme.position;
                if (acik && yon.sqrMagnitude > 0.01f)
                {
                    Huzme.rotation = Quaternion.LookRotation(yon);
                    if (HuzmeGovde)
                    {
                        HuzmeGovde.localPosition = new Vector3(0f, 0f, yon.magnitude / 2f);
                        Vector3 s = HuzmeGovde.localScale; s.z = yon.magnitude; HuzmeGovde.localScale = s;
                    }
                }
            }
            if (Kanat) Kanat.localRotation = kanatTaban * Quaternion.Euler(-KanatAciAcik * gorunen, 0f, 0f);
            if (Kol && Cevriliyor && Aktif)
            {
                kolAci += (Aciliyor ? 1f : -1f) * 240f * dt;
                Kol.localRotation = Quaternion.Euler(0f, kolAci, 0f);   // Tavandan sarkan çubuğun kolu dikey eksende döner — the hanging pole's crank turns about the vertical
            }
        }

        public string DurumYazisi()
        {
            int y = Mathf.RoundToInt(Aciklik * 100f);
            string yon = Cevriliyor ? (Aciliyor ? "<color=#FFD54A>açılıyor</color>" : "<color=#6AC8FF>kapanıyor</color>") : "duruyor";
            return "Pencere: <color=#FFD54A>%" + y + "</color>  ·  " + yon + "  ·  " + (Erisim.TekBasisFirlat ? "sol tık: çevir / dur" : "sol tık basılı tut: çevir") + "  ·  her basış yön değiştirir";
        }

        public string KafaYazisi()
        {
            if (!IsikVar(Aciklik)) return "Pencere kapalı  ·  platformlar karanlıkta";
            return Cevriliyor ? (Aciliyor ? "Işık ileri kayıyor" : "Işık geri kayıyor") : "Işık duruyor";
        }
    }
}
