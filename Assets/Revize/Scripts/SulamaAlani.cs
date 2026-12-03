// ============================================================================
// Kafa Nereye Biz Oraya · SulamaAlani.cs
// Mekanik: Sulama (#49, Bahçe 5. bölüm): bahçede dört fasulye tarhı var; her tarh KAFA'nın
//          sayfasında bir fasulye sırığına bağlı.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Sulama (#49, Bahçe 5. bölüm): bahçede dört fasulye tarhı var; her tarh KAFA'nın sayfasında bir fasulye sırığına bağlı.
// BEDEN sulama kovasını eline alır (sol tık), tarhın yanına taşır ve tarha sol tıklayınca kovayı eğip döker: su süzgeçten
// toprağa yağar, o sırık hızla büyür, tepesindeki yaprak tırmanılabilir bir platform olur. Sırık bir süre taze kalır, sonra solar.
// Kovada iki dökümlük su var: boşalınca BEDEN kovayı hortum makarasına götürür, makaraya tıklar; kova askıdaki tabancanın
// altına konur, su akıp kovayı doldurur, kova yine BEDEN'in eline döner. Boş bir yere tıklayınca kova yere bırakılır.
// Watering (#49, Garden level 5): four bean beds in the garden; each bed is tied to a beanstalk on KAFA's page.
// BEDEN picks up the watering can (left-click), carries it to a bed and left-clicks the bed to tilt and pour it: water
// showers from the rose onto the soil, the stalk shoots up and the leaf on top becomes a climbable platform. It wilts later.
// The can holds two pours: when empty, BEDEN carries it to the hose reel and clicks the reel; the can is set under the
// hanging spray gun, water fills it, and it goes back into BEDEN's hand. Clicking an empty spot puts the can down.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class SulamaAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public Rigidbody2D[] Yapraklar;            // Kinematik yaprak platformları (kök yürünen üst yüzde) — kinematic leaf platforms (root at the walkable top)
        public Transform[] Saplar;                 // Sırık gövdeleri (tabandan yaprağa uzanır) — stalk stems (from the base up to the leaf)
        public float[] YaprakX, UstY;              // Yaprağın x'i ve tam büyüdüğündeki üst yüzü — leaf x and its top when fully grown
        public float TabanY = -2.2f;               // Solmuş sırığın yaprak yüksekliği — leaf height of a wilted stalk
        public float SapAltY = -3f;
        [Header("Oda (3D)")]
        public Transform[] Fideler;                // Tarhlardaki fideler (boyla büyür) — plants in the beds (grow with the stalk)
        public Collider[] TarhCarp;                // Tarhların tıklama kutuları (yakınlık ve döküm yeri için) — the beds' click boxes (reach and pour spot)
        public float TarhToprakY = 0.45f;          // Tarh kökünden toprak yüzüne yükseklik — soil height above the bed root
        public Transform Kova;                     // Taşınan sulama kovası (kök tabanda, emzik yerel +X) — the carried can (root at the base, spout local +X)
        public Collider KovaCarp;                  // Yerdeyken tıklanır; eldeyken kapalı — clickable on the ground, off while held
        public Transform KovaSu;                   // Ağızdaki su yüzeyi — water surface in the filler mouth
        public Vector3 KovaEmzik = new Vector3(0.456f, 0.456f, 0f);        // Süzgecin yerel ucu — the rose tip (local)
        public Vector3 KovaEmzikYon = new Vector3(0.52f, 0.85f, 0f);       // Emziğin yerel yönü — the spout direction (local)
        public Vector3 KovaAgiz = new Vector3(-0.075f, 0.385f, 0f);        // Üst ağız (yerel) — the filler mouth (local)
        public Vector3 KovaBasKonum;               // Bölüm başında kovanın yeri — the can's start position
        public float KovaBasYaw;
        public Transform Makara;                   // Hortum makarası arabası (kök tabanda) — the hose reel cart (root at the base)
        public Vector3 TabancaUc = new Vector3(0f, 0.655f, -0.45f);        // Askıdaki tabancanın ucu (makaraya göre) — the hanging gun's nozzle (reel-local)
        public Material SuMat;                     // Su akışı ve damlalar — water stream and droplets
        [Header("Ayar")]
        public int KovaKapasite = 2;
        public float BuyumeSuresi = 1.2f, TazeSure = 9f, SolmaSuresi = 4f;
        public float TarhErisim = 1.7f, MakaraErisim = 2.2f;   // BEDEN'in yakınlık sınırları — how close BEDEN must be

        const float DokumSure = 1.6f, DolumSure = 2.1f;
        static readonly string[] sayi = { "1", "2", "3", "4" };
        static readonly List<SulamaAlani> hepsi = new List<SulamaAlani>();

        // Sunucu — server
        readonly float[] sulandi = { -100f, -100f, -100f, -100f };
        float sonTik = -10f, mesgul = -10f;
        // Görüntü — visuals
        float[] gorunen;
        GolgePlatform[] gp;
        Collider2D[] carp;
        Vector3[] fideTaban;
        int sonSayac = -1, sonDolum = -1, dokumTarh = -1;
        float dokumBas = -10f, dolumBas = -10f, kovaGorunen;
        Vector3 suTaban;
        LineRenderer[] dus;                        // Süzgeçten çıkan üç ince akış — three thin streams from the rose
        LineRenderer hortumAkis;
        Transform[] damla, sicrama;
        AudioSource akisSesi;
        Vector3 sonGovde;
        float sallanma;

        public static SulamaAlani Bul(Bolum b) => b != null && b.GetComponent<SulamaAlani>() is SulamaAlani a && a.enabled ? a : null;

        /// <summary>BEDEN'in elinde kova olan etkin alan (yoksa null) — the active area whose can BEDEN is holding (or null)</summary>
        public static SulamaAlani KovaEldeki()
        {
            foreach (var a in hepsi)
                if (a != null && a.Bolum != null && a.Bolum.IsSpawned && a.Bolum.BuBolumde && a.Bolum.SulamaKovaElde.Value) return a;
            return null;
        }

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        int N => Yapraklar != null ? Mathf.Min(4, Yapraklar.Length) : 0;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;
        public int Su => Bolum != null && Bolum.IsSpawned ? Bolum.SulamaSu.Value : KovaKapasite;
        public bool Elde => Bolum != null && Bolum.IsSpawned && Bolum.SulamaKovaElde.Value;
        float Boy(int i) => Bolum != null && Bolum.IsSpawned ? Mathf.Clamp01(Bolum.SulamaBoy.Value[i]) : 0f;
        float Kalan(int i) => Bolum != null && Bolum.IsSpawned ? Bolum.SulamaKalan.Value[i] : 0f;

        void Start()
        {
            int n = N;
            gorunen = new float[n]; gp = new GolgePlatform[n]; carp = new Collider2D[n];
            for (int i = 0; i < n; i++)
            {
                if (!Yapraklar[i]) continue;
                gp[i] = Yapraklar[i].GetComponent<GolgePlatform>();
                carp[i] = Yapraklar[i].GetComponent<Collider2D>();
            }
            fideTaban = new Vector3[Fideler != null ? Fideler.Length : 0];
            for (int i = 0; i < fideTaban.Length; i++) if (Fideler[i]) fideTaban[i] = Fideler[i].localScale;
            kovaGorunen = KovaKapasite;
            if (KovaSu) suTaban = KovaSu.localPosition;
            SuGorselleriniKur();
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>Tarh, makara ya da yerdeki kova tıklandı (kova elde değilken) — a bed, the reel or the can on the ground was clicked (can not held)</summary>
        public void Tikla(int no)
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif) return;
            if (no == -2) { KovaAl(); return; }
            SesYonetici.Herkese(Ses.Tik);   // Elde kova yok: önce kovayı al — no can in hand: pick it up first
        }

        void KovaAl()
        {
            if (Bolum.SulamaKovaElde.Value || Time.time < mesgul) return;
            Bolum.SulamaKovaElde.Value = true;
            SesYonetici.Herkese(Ses.Tut);
        }

        /// <summary>Kova eldeyken BEDEN sol tıkladı: tarha dök, makarada doldur ya da yere bırak
        /// BEDEN left-clicked with the can in hand: pour on a bed, fill at the reel, or put it down</summary>
        public void EldeTikla(GovdeKontrol gk)
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif || gk == null || gk.Cc == null) return;
            if (Time.time < mesgul || Time.time - sonTik < 0.3f) return;   // Dökerken/dolarken bekle; çift tıklama sayılmaz — wait while pouring/filling; ignore double clicks
            sonTik = Time.time;
            if (KovaCarp) KovaCarp.enabled = false;
            if (Physics.SphereCast(gk.GogusNoktasi, 0.3f, gk.BakisYonu, out RaycastHit h, Ayar.TutmaMesafesi,
                    Katman.Maske3D, QueryTriggerInteraction.Ignore))
            {
                var a = SulamaAleti.Bul(h.collider);
                if (a != null && a.Alan == this)
                {
                    if (a.No >= 0) { Sula(a.No, gk); return; }
                    if (a.No == -1) { Doldur(gk); return; }
                }
            }
            KovayiBirak(gk);
        }

        static float YatayUzaklik(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        void Sula(int i, GovdeKontrol gk)
        {
            if (i < 0 || i >= N) return;
            Vector3 p = gk.Cc.transform.position;
            bool yakin = TarhCarp != null && i < TarhCarp.Length && TarhCarp[i] && YatayUzaklik(TarhCarp[i].ClosestPoint(p), p) <= TarhErisim;
            if (!yakin || Bolum.SulamaSu.Value <= 0) { SesYonetici.Herkese(Ses.Tik); return; }   // Uzak ya da kova boş — too far or the can is empty
            Bolum.SulamaSu.Value--;
            sulandi[i] = Time.time + 0.55f;   // Su toprağa değince büyümeye başlar — growth starts when the water lands
            Bolum.SulamaSonTarh.Value = i;
            Bolum.SulamaSayac.Value++;
            mesgul = Time.time + DokumSure;
        }

        void Doldur(GovdeKontrol gk)
        {
            bool yakin = Makara && YatayUzaklik(Makara.position, gk.Cc.transform.position) <= MakaraErisim;
            if (!yakin || Bolum.SulamaSu.Value >= KovaKapasite) { SesYonetici.Herkese(Ses.Tik); return; }
            Bolum.SulamaSu.Value = KovaKapasite;
            Bolum.SulamaDolum.Value++;
            mesgul = Time.time + DolumSure;
        }

        void KovayiBirak(GovdeKontrol gk)
        {
            var g = gk.Cc.transform;
            Vector3 ileri = Vector3.ProjectOnPlane(g.forward, Vector3.up);
            ileri = ileri.sqrMagnitude > 0.0001f ? ileri.normalized : Vector3.forward;
            Vector3 sag = Vector3.Cross(Vector3.up, ileri);
            Vector3 yer = g.position + ileri * 0.75f + sag * 0.2f;
            yer.y = g.position.y - gk.Cc.height * 0.5f;
            if (Physics.Raycast(yer + Vector3.up * 1.2f, Vector3.down, out RaycastHit h, 3f, Katman.Maske3D, QueryTriggerInteraction.Ignore)
                && h.collider != gk.Cc) yer.y = h.point.y;
            float yaw = Quaternion.LookRotation(ileri).eulerAngles.y - 90f;   // Emzik ileri baksın — spout facing forward
            Bolum.SulamaKovaYer.Value = new Vector4(yer.x, yer.y, yer.z, yaw);
            Bolum.SulamaKovaElde.Value = false;
            SesYonetici.Herkese(Ses.Tut);
        }

        /// <summary>Bölüm baştan başlarken sunucu sayaçları da sıfırlanır — server timers reset with the level</summary>
        public void Sifirla()
        {
            for (int i = 0; i < sulandi.Length; i++) sulandi[i] = -100f;
            mesgul = -10f;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned) return;
            float dt = Time.fixedDeltaTime;
            int n = N;

            if (Bolum.IsServer)
            {
                Vector4 boy = Bolum.SulamaBoy.Value, kalan = Bolum.SulamaKalan.Value;
                for (int i = 0; i < n; i++)
                {
                    float gecen = Time.time - sulandi[i];
                    if (gecen < 0f) { kalan[i] = TazeSure; continue; }   // Su yolda — the water is on its way
                    bool taze = Aktif && gecen < TazeSure;
                    boy[i] = taze ? Mathf.MoveTowards(boy[i], 1f, dt / BuyumeSuresi) : Mathf.MoveTowards(boy[i], 0f, dt / SolmaSuresi);
                    kalan[i] = taze ? Mathf.Ceil((TazeSure - gecen) * 2f) / 2f : 0f;   // Yarım saniyelik adımlar: ağ trafiği az olsun — half-second steps keep traffic low
                }
                if (boy != Bolum.SulamaBoy.Value) Bolum.SulamaBoy.Value = boy;
                if (kalan != Bolum.SulamaKalan.Value) Bolum.SulamaKalan.Value = kalan;
            }

            // Yapraklar boya göre yükselir; büyürken hızlı, solarken yavaş — leaves follow the growth: quick up, slow down
            for (int i = 0; i < n; i++)
            {
                var rb = Yapraklar[i];
                if (!rb) continue;
                float hedef = Boy(i);
                float yeni = Mathf.MoveTowards(gorunen[i], hedef, dt * (hedef > gorunen[i] ? 2.5f : 0.6f));
                float y0 = TabanY + gorunen[i] * (UstY[i] - TabanY), y1 = TabanY + yeni * (UstY[i] - TabanY);
                if (gp[i]) gp[i].Hiz = new Vector2(0f, (y1 - y0) / dt);
                gorunen[i] = yeni;
                rb.MovePosition(new Vector2(YaprakX[i], y1));
                if (carp[i]) { bool ac = yeni > 0.12f; if (carp[i].enabled != ac) carp[i].enabled = ac; }
            }
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            if (Bolum == null || gorunen == null) return;
            float dt = Time.deltaTime, t = Time.time;
            for (int i = 0; i < N; i++)
            {
                float g = gorunen[i];
                float kalan = Kalan(i);
                bool soluyor = g > 0.05f && kalan <= 2.5f;   // Son saniyeler: yaprak titrer — last seconds: the leaf trembles
                if (Saplar != null && i < Saplar.Length && Saplar[i])
                {
                    float ust = TabanY + g * (UstY[i] - TabanY);
                    float boy = Mathf.Max(0.05f, ust - SapAltY);
                    var s = Saplar[i];
                    s.position = new Vector3(YaprakX[i], SapAltY + boy / 2f, s.position.z);
                    var sc = s.localScale; sc.y = boy / 2f; s.localScale = sc;
                    s.rotation = Quaternion.Euler(0f, 0f, soluyor ? 3f * Mathf.Sin(t * 18f) : 0f);
                }
                if (Yapraklar[i] && Yapraklar[i].transform.childCount > 0)
                {
                    var m = Yapraklar[i].transform.GetChild(0);
                    m.localRotation = Quaternion.Euler(0f, 0f, soluyor ? 6f * Mathf.Sin(t * 18f) : 0f);
                }
                if (Fideler != null && i < Fideler.Length && Fideler[i])
                    Fideler[i].localScale = fideTaban[i] * (0.15f + 0.85f * g);   // Fide tekdüze büyür (yapraklar ezilmez) — the plant grows uniformly (leaves don't squash)
            }
            KovaGorseli(t, dt);
        }

        static float Yumusak(float a, float b, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, x));

        /// <summary>Kovanın yeri ve duruşu, döküm/dolum hareketi, su akışı ve ses — the can's pose, pour/fill motion, water streams and sound</summary>
        void KovaGorseli(float t, float dt)
        {
            if (!Kova) return;
            bool yayinda = Bolum.IsSpawned;
            int sayac = yayinda ? Bolum.SulamaSayac.Value : 0, dolum = yayinda ? Bolum.SulamaDolum.Value : 0;
            if (sayac != sonSayac) { if (sonSayac >= 0 && sayac > sonSayac) { dokumBas = t; dokumTarh = Bolum.SulamaSonTarh.Value; } sonSayac = sayac; }
            if (dolum != sonDolum) { if (sonDolum >= 0 && dolum > sonDolum) dolumBas = t; sonDolum = dolum; }

            var gk = GovdeKontrol.I;
            Transform govde = gk != null && gk.Cc != null ? gk.Cc.transform : null;
            bool elde = Elde && govde != null;
            if (KovaCarp && KovaCarp.enabled == elde) KovaCarp.enabled = !elde;

            // Temel duruş: sağ elde (yürürken sallanır) ya da yerde — base pose: in the right hand (swings while walking) or on the ground
            Vector3 poz; Quaternion don;
            if (elde)
            {
                float yarim = gk.Cc.height * 0.5f;
                Vector3 hiz = (govde.position - sonGovde) / Mathf.Max(dt, 0.001f); hiz.y = 0f;
                sallanma = Mathf.Lerp(sallanma, Mathf.Clamp01(hiz.magnitude / 6f), dt * 6f);
                float s = Mathf.Sin(t * 9f) * sallanma;
                poz = govde.position + govde.right * 0.5f + govde.forward * (0.1f + 0.06f * s) + Vector3.up * (-yarim + 0.08f + 0.03f * Mathf.Abs(s));
                don = govde.rotation * Quaternion.Euler(0f, -90f, 0f) * Quaternion.Euler(0f, 0f, 8f * s);
            }
            else
            {
                Vector4 y = yayinda ? Bolum.SulamaKovaYer.Value : Vector4.zero;
                bool bas = y == Vector4.zero;
                poz = bas ? KovaBasKonum : new Vector3(y.x, y.y, y.z);
                don = Quaternion.Euler(0f, bas ? KovaBasYaw : y.w, 0f);
            }
            if (govde != null) sonGovde = govde.position;

            // Döküm: kova öne uzanır ve eğilir, süzgeçten su yağar — pour: the can reaches forward and tilts, water showers from the rose
            float da = t - dokumBas, df = t - dolumBas;
            bool dokuyor = false, doluyor = false;
            float zeminY = 0f;
            if (elde && da < DokumSure && TarhCarp != null && dokumTarh >= 0 && dokumTarh < TarhCarp.Length && TarhCarp[dokumTarh])
            {
                var tc = TarhCarp[dokumTarh];
                Vector3 yakin = tc.ClosestPoint(govde.position);
                Vector3 ice = tc.bounds.center - yakin; ice.y = 0f;
                Vector3 hedef = yakin + Vector3.ClampMagnitude(ice, 0.4f);
                zeminY = tc.transform.position.y + TarhToprakY;
                Vector3 yon = hedef - govde.position; yon.y = 0f;
                yon = yon.sqrMagnitude > 0.001f ? yon.normalized : govde.forward;
                float k = Yumusak(0f, 0.35f, da) * (1f - Yumusak(DokumSure - 0.35f, DokumSure, da));
                Vector3 dPoz = govde.position + yon * 0.62f + govde.right * 0.12f;
                dPoz.y = Mathf.Max(zeminY + 0.25f, govde.position.y - gk.Cc.height * 0.5f + 0.35f);
                Quaternion dDon = Quaternion.LookRotation(yon) * Quaternion.Euler(0f, -90f, 0f) * Quaternion.Euler(0f, 0f, -72f * k);
                poz = Vector3.Lerp(poz, dPoz, k); don = Quaternion.Slerp(don, dDon, k);
                dokuyor = da > 0.33f && da < DokumSure - 0.3f;
            }
            // Dolum: kova askıdaki tabancanın altına konur, su akar, sonra ele döner — fill: the can sits under the hanging gun, fills, returns to the hand
            else if (elde && df < DolumSure && Makara)
            {
                float k = Yumusak(0f, 0.3f, df) * (1f - Yumusak(DolumSure - 0.3f, DolumSure, df));
                Vector3 uc = Makara.TransformPoint(TabancaUc);
                Quaternion fDon = Makara.rotation;
                Vector3 fPoz = uc + Vector3.down * 0.27f - fDon * KovaAgiz;
                fPoz.y = Makara.position.y;
                poz = Vector3.Lerp(poz, fPoz, k); don = Quaternion.Slerp(don, fDon, k);
                doluyor = df > 0.35f && df < DolumSure - 0.35f;
            }
            Kova.SetPositionAndRotation(poz, don);

            // Kovadaki su: dolarken yükselir, dökerken azalır — water in the can: rises while filling, drops while pouring
            bool hareketli = elde && (da < DokumSure || df < DolumSure);
            float oranHiz = doluyor ? KovaKapasite / 1.35f : dokuyor ? 1f / 0.9f : hareketli ? 0f : 3f;
            kovaGorunen = Mathf.MoveTowards(kovaGorunen, Su, dt * oranHiz);
            if (KovaSu)
            {
                float oran = Mathf.Clamp01(kovaGorunen / Mathf.Max(1, KovaKapasite));
                if (KovaSu.gameObject.activeSelf != oran > 0.02f) KovaSu.gameObject.SetActive(oran > 0.02f);
                KovaSu.localPosition = suTaban + Vector3.down * (0.05f * (1f - oran));
            }

            // Akışlar — streams
            LineRenderer akanCizgi = null;
            if (dus != null)
            {
                if (dokuyor)
                {
                    Vector3 uc = Kova.TransformPoint(KovaEmzik);
                    Vector3 yon = Kova.TransformDirection(KovaEmzikYon).normalized;
                    Vector3 yan = Kova.forward;
                    for (int j = 0; j < dus.Length; j++)
                        DusCiz(dus[j], uc + yan * (0.02f * (j - 1)), (yon + yan * (0.09f * (j - 1)) + Vector3.down * (0.05f * j)).normalized * 1.5f, zeminY, t + j * 0.13f);
                    akanCizgi = dus[1];
                    Sicrat(dus[1].GetPosition(dus[1].positionCount - 1), t, true);
                }
                else foreach (var l in dus) if (l.enabled) l.enabled = false;
            }
            if (hortumAkis != null)
            {
                if (doluyor)
                {
                    Vector3 uc = Makara.TransformPoint(TabancaUc), agiz = Kova.TransformPoint(KovaAgiz);
                    hortumAkis.enabled = true; hortumAkis.positionCount = 6;
                    for (int j = 0; j < 6; j++)
                    {
                        float u = j / 5f;
                        Vector3 p = Vector3.Lerp(uc, agiz + Vector3.up * 0.01f, u);
                        p.x += Mathf.Sin(t * 23f + j) * 0.006f * u; p.z += Mathf.Cos(t * 19f + j) * 0.006f * u;
                        hortumAkis.SetPosition(j, p);
                    }
                    akanCizgi = hortumAkis;
                    Sicrat(agiz, t, false);
                }
                else if (hortumAkis.enabled) hortumAkis.enabled = false;
            }
            if (akanCizgi == null && sicrama != null) foreach (var s in sicrama) if (s && s.gameObject.activeSelf) s.gameObject.SetActive(false);
            DamlaCiz(akanCizgi, t);

            if (akisSesi != null)
            {
                bool cal = akanCizgi != null;
                if (cal && !akisSesi.isPlaying) akisSesi.Play();
                else if (!cal && akisSesi.isPlaying) akisSesi.Stop();
                if (cal) { akisSesi.volume = (SesYonetici.I != null ? SesYonetici.I.EfektSesi : 0.8f) * 0.55f; akisSesi.pitch = doluyor ? 0.85f : 1.15f; }
            }
        }

        /// <summary>Atış eğrisiyle ince su akışı (toprağa değene kadar) — a thin projectile stream until it reaches the soil</summary>
        static void DusCiz(LineRenderer l, Vector3 bas, Vector3 v, float zeminY, float faz)
        {
            const int n = 14;
            l.enabled = true; l.positionCount = n;
            float a = 0.5f * 9.8f, b = -v.y, c = zeminY - bas.y;   // bas.y + v.y·u − a·u² = zeminY
            float d = b * b - 4f * a * c;
            float tUc = d >= 0f ? Mathf.Clamp((-b + Mathf.Sqrt(d)) / (2f * a), 0.05f, 1.2f) : 0.6f;
            for (int i = 0; i < n; i++)
            {
                float u = tUc * i / (n - 1);
                Vector3 p = bas + v * u + Vector3.down * (a * u * u);
                p += new Vector3(Mathf.Sin(faz * 31f + i), 0f, Mathf.Cos(faz * 27f + i)) * (0.004f * i / n);
                l.SetPosition(i, p);
            }
        }

        /// <summary>Akış boyunca kayan damlalar (akışa hareket hissi verir) — droplets sliding along the stream (gives it motion)</summary>
        void DamlaCiz(LineRenderer l, float t)
        {
            if (damla == null) return;
            bool ac = l != null && l.enabled && l.positionCount > 1;
            for (int i = 0; i < damla.Length; i++)
            {
                var d = damla[i];
                if (!d) continue;
                if (!ac) { if (d.gameObject.activeSelf) d.gameObject.SetActive(false); continue; }
                float u = Mathf.Repeat(t * 1.6f + i / (float)damla.Length, 1f) * (l.positionCount - 1);
                int a = Mathf.FloorToInt(u), b = Mathf.Min(a + 1, l.positionCount - 1);
                d.position = Vector3.Lerp(l.GetPosition(a), l.GetPosition(b), u - a);
                if (!d.gameObject.activeSelf) d.gameObject.SetActive(true);
            }
        }

        /// <summary>Suyun değdiği yerde sıçrayan damlalar — droplets splashing where the water lands</summary>
        void Sicrat(Vector3 nokta, float t, bool genis)
        {
            if (sicrama == null) return;
            for (int i = 0; i < sicrama.Length; i++)
            {
                var s = sicrama[i];
                if (!s) continue;
                float f = t * 2.4f + i * 0.37f, u = Mathf.Repeat(f, 1f);
                float a = i * 2.39996f + Mathf.Floor(f) * 1.3f;
                float r = (genis ? 0.22f : 0.08f) * u;
                s.position = nokta + new Vector3(Mathf.Cos(a) * r, (genis ? 0.16f : 0.07f) * 4f * u * (1f - u), Mathf.Sin(a) * r);
                s.localScale = Vector3.one * (0.028f * (1f - 0.6f * u));
                if (!s.gameObject.activeSelf) s.gameObject.SetActive(true);
            }
        }

        void SuGorselleriniKur()
        {
            if (!Kova || SuMat == null) return;
            int katman = Kova.gameObject.layer;
            LineRenderer Cizgi(string ad, float g0, float g1)
            {
                var go = new GameObject(ad); go.layer = katman; go.transform.SetParent(transform, false);
                var l = go.AddComponent<LineRenderer>();
                l.useWorldSpace = true; l.sharedMaterial = SuMat; l.startWidth = g0; l.endWidth = g1;
                l.numCapVertices = 3; l.numCornerVertices = 2; l.positionCount = 0; l.enabled = false;
                l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.receiveShadows = false;
                return l;
            }
            Transform Top(string ad, float r)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = ad; go.layer = katman; go.transform.SetParent(transform, false); go.transform.localScale = Vector3.one * r;
                Destroy(go.GetComponent<Collider>());
                var mr = go.GetComponent<MeshRenderer>(); mr.sharedMaterial = SuMat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.SetActive(false); return go.transform;
            }
            dus = new[] { Cizgi("SuDus_1", 0.026f, 0.016f), Cizgi("SuDus_2", 0.03f, 0.018f), Cizgi("SuDus_3", 0.026f, 0.016f) };
            hortumAkis = Cizgi("HortumAkis", 0.045f, 0.035f);
            damla = new Transform[8];
            for (int i = 0; i < damla.Length; i++) damla[i] = Top("SuDamla_" + i, 0.04f);
            sicrama = new Transform[7];
            for (int i = 0; i < sicrama.Length; i++) sicrama[i] = Top("SuSicrama_" + i, 0.028f);
            akisSesi = gameObject.AddComponent<AudioSource>();
            akisSesi.clip = SuSesi.Akis; akisSesi.loop = true; akisSesi.playOnAwake = false; akisSesi.spatialBlend = 0f;
        }

        string SirikDurumu()
        {
            var s = new System.Text.StringBuilder();
            for (int i = 0; i < N; i++)
            {
                if (i > 0) s.Append("  ");
                float g = Boy(i), k = Kalan(i);
                if (g < 0.1f) s.Append(sayi[i]).Append(": <color=#9A8A70>kuru</color>");
                else if (k > 0f) s.Append(sayi[i]).Append(": <color=").Append(k <= 2.5f ? "#FF9A3D" : "#6AD46A").Append(">").Append(Mathf.CeilToInt(k)).Append(" sn</color>");
                else s.Append(sayi[i]).Append(": <color=#FF9A3D>soluyor</color>");
            }
            return s.ToString();
        }

        public string DurumYazisi()
        {
            int su = Su;
            string kova;
            if (!Elde) kova = "<color=#FFD54A>Kovayı al: kovaya sol tık</color>";
            else if (su > 0) kova = "Kova elinde: " + su + "/" + KovaKapasite + "  ·  tarhın yanında sol tık: dök  ·  boş yere sol tık: bırak";
            else kova = "<color=#FF5A4A>Kova boş: hortum makarasına götür, sol tık</color>";
            return "Sırıklar  " + SirikDurumu() + "\n" + kova;
        }

        public string KafaYazisi() => "Sırıklar  " + SirikDurumu() + "  ·  kovada " + Su + " su";
    }
}
