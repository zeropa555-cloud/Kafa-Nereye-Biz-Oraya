// ============================================================================
// Kafa Nereye Biz Oraya · Atolye.cs
// Mekanik: Atölyede oyuncuların kodla kurduğu bölümü sayfaya ve odaya yerleştirir; kod her
//          değiştiğinde iki bilgisayar da yeniden kurar.
// Neden:   Oyuncuların kendi bölümlerini kurması tekrar oynanabilirliği çok artırıyor.
// ============================================================================

// Atölyede oyuncuların kodla kurduğu bölümü sayfaya ve odaya yerleştirir; kod her değiştiğinde iki bilgisayar da yeniden kurar.
// Builds the players' coded workshop level on the page and in the room; both PCs rebuild it whenever the code changes.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Ağ objelerini ve durumunu sadece sunucu ayarlar; parçalar sahne kurucudan gelir — Only server sets net state; parts come from scene builder</summary>
    public class Atolye : MonoBehaviour
    {
        public static Atolye I { get; private set; }

        [Header("Sahne kurucu atar")]
        public Bolum Bolum;
        public KutuNet[] Havuz;
        public Transform Cikis2D;
        public Material Blok, Silgi, Engel, Gizli, Yasak, Duvar, Zemin, Cam, Catlak, Izgara, Imlec;
        [Header("Hazır parçalar (kapalı durur, kodda varsa açılır)")]
        public GameObject Salter, Plaka, Hedef, Saat, Bekci, BekciMetre3D, KaranlikPerde;
        public KapiInen[] Kapilar;
        public AynaIsigi Ayna;
        public Transform AynaFener, AynaCam;
        public KutuNet Miknatis;
        public MiknatisAlani MiknatisAlani;
        public Rigidbody2D[] Demirler;
        public ZamanHareketli[] ZamanSilgileri, ZamanPlatformlari;
        public KaranlikSayfa Karanlik;
        public CamKoprusu Kopru;
        [Header("Yeni parçalar (#48): kodda yoksa kapalı — New parts (#48): disabled when not in the code")]
        public BalonAlani Balon;
        public Transform BalonPompa, BalonSepet;
        public SapanAlani Sapan;
        public Transform SapanOda;
        public Transform[] SapanSayfa;
        public TersAlani Ters;
        public Transform TersSovale;
        public MuzikKutusuAlani Muzik;
        public Transform MuzikOda;
        public Rigidbody2D[] NotaHavuz;
        public SlaytAlani Slayt;
        public Transform SlaytOda;
        public GameObject[] SlaytHavuz;            // Her birinde üç model: Model_0 (kütük), Model_1 (sal), Model_2 (çatı) — three models each
        [Header("Izgaraların dünyadaki yeri")]
        public float SayfaX0 = 3708f;
        public float OdaX0 = 3705f, OdaZ0 = 40f;

        Transform uretilen2D, uretilen3D, engeller, izgara2D, izgara3D, imlec2D, imlec3D;
        string kurulanKod;
        readonly List<GameObject> karanlikta = new List<GameObject>();

        public AtolyeVeri Veri { get; private set; } = AtolyeVeri.Varsayilan();

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; }

        void Start()
        {
            uretilen2D = Bos("Uretilen2D");
            uretilen3D = Bos("Uretilen3D");
            engeller = Bos("Engeller");
            izgara2D = Bos("Izgara2D");
            izgara3D = Bos("Izgara3D");
            IzgaraKur();
            imlec2D = Parca(PrimitiveType.Cube, transform, "Imlec2D", Vector3.zero, new Vector3(1f, 1f, 0.05f), Imlec, Katman.D2, false).transform;
            imlec3D = Parca(PrimitiveType.Cube, transform, "Imlec3D", Vector3.zero, new Vector3(1f, 0.05f, 1f), Imlec, Katman.D3, false).transform;
            IzgaraGoster(false);
            Kur(Veri);
        }

        Transform Bos(string ad)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(transform, false);
            return go.transform;
        }

        static GameObject Parca(PrimitiveType tur, Transform ebeveyn, string ad, Vector3 konum, Vector3 boyut, Material m, int katman, bool carpisma)
        {
            var go = GameObject.CreatePrimitive(tur);
            go.name = ad;
            if (!carpisma) DestroyImmediate(go.GetComponent<Collider>()); // Hemen sil: aynı objeye 2D çarpıştırıcı eklenebilsin — Destroy now so a 2D collider can be added to the same object
            go.layer = katman;
            go.transform.SetParent(ebeveyn, false);
            go.transform.position = konum;
            go.transform.localScale = boyut;
            var r = go.GetComponent<Renderer>();
            if (m != null) r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        public Vector3 SayfaHucre(int x, int y) => new Vector3(SayfaX0 + x + 0.5f, y - 0.5f, 0f);
        public Vector3 OdaHucre(int x, int z) => new Vector3(OdaX0 + x + 0.5f, 0f, OdaZ0 + z + 0.5f);
        public bool SayfadanHucre(Vector3 p, out int x, out int y)
        {
            x = Mathf.FloorToInt(p.x - SayfaX0);
            y = Mathf.FloorToInt(p.y + 1f);
            return x >= 0 && y >= 0 && x < AtolyeVeri.G && y < AtolyeVeri.Y;
        }
        public bool OdadanHucre(Vector3 p, out int x, out int z)
        {
            x = Mathf.FloorToInt(p.x - OdaX0);
            z = Mathf.FloorToInt(p.z - OdaZ0);
            return x >= 0 && z >= 0 && x < AtolyeVeri.OG && z < AtolyeVeri.OZ;
        }

        void Update()
        {
            var od = OyunDurumu.I;
            if (od == null || !od.IsSpawned) return;
            string kod = od.AtolyeKod.Value.ToString();
            if (kod != kurulanKod)
            {
                var v = AtolyeVeri.Coz(kod);
                kurulanKod = kod;
                if (v != null)
                {
                    Veri = v;
                    Kur(v);
                    if (od.IsServer && od.Faz == Asama.Atolye) SunucuKutular();
                }
            }

            // Düzenlerken her şey görünür; oynarken kırmızı duvar plaka/hedefle kalkar — All visible while editing; in play the red wall lifts via plate/target
            bool duzen = AtolyeArayuz.Duzenleniyor;
            bool oynuyor = od.OyunAktif && od.BolumNo.Value == Bolum.AtolyeNo;
            if (engeller != null) engeller.gameObject.SetActive(duzen || !(Bolum.IsSpawned && Bolum.Acik.Value));
            bool karanlik = Veri.Karanlik && oynuyor;
            if (KaranlikPerde != null && KaranlikPerde.activeSelf != karanlik) KaranlikPerde.SetActive(karanlik);
            if (Karanlik != null && Karanlik.enabled != karanlik) Karanlik.enabled = karanlik;
        }

        /// <summary>Sunucu: ağ durumunu kur (kırmızı duvar, ayna, demir, sahte camlar) ve kutuları yerleştir — Server: set net state and place boxes</summary>
        public void SunucuKutular()
        {
            var od = OyunDurumu.I;
            if (od == null || !od.IsServer) return;
            var v = AtolyeVeri.Coz(od.AtolyeKod.Value.ToString()) ?? Veri;
            BolumAyarla(v);
            Bolum.SunucuSifirla();
            if (Havuz != null)
                for (int i = 0; i < Havuz.Length; i++)
                {
                    if (Havuz[i] == null) continue;
                    if (i < v.Kutular.Count) Havuz[i].YeniBaslangic(OdaHucre(v.Kutular[i].x, v.Kutular[i].z) + Vector3.up * 0.6f);
                    else Havuz[i].Gizle();
                }
            if (Miknatis != null)
            {
                if (AtolyeVeri.Var(v.Miknatis)) Miknatis.YeniBaslangic(OdaHucre(v.Miknatis.x, v.Miknatis.z) + Vector3.up * 0.6f);
                else Miknatis.Gizle();
            }
            if (Kopru != null) Kopru.SahteAyarla(SahteMaske(v));
        }

        void BolumAyarla(AtolyeVeri v)
        {
            Bolum.BaslangictaAcik = !v.Acici;     // Plaka ya da hedef varsa kırmızı duvar onlarla kalkar — With a plate or target the red wall lifts through them
            Bolum.AynaBaslangic = 0f;
            Bolum.KapiGecisX = 0f;                // Kapı sadece KAFA şaltere bastıkça açık — Door is open only while KAFA holds the switch
            float d0 = v.Demir.Count > 0 ? SayfaHucre(v.Demir[0].x, 0).x : SayfaX0;
            float d1 = v.Demir.Count > 1 ? SayfaHucre(v.Demir[1].x, 0).x : SayfaX0;
            Bolum.DemirBaslangic = new Vector2(d0, d1);
            Bolum.OlumUstY = AtolyeVeri.Var(v.Sovale) ? Y0Ust : 1000f;   // Ters yer çekiminde tavanın üstünden de düşülür — with reverse gravity you can fall off the top too
        }

        float Y0Ust => AtolyeVeri.Y + 5f;

        /// <summary>Yeni parçaları koddaki yerlerine taşır, kullanılmayanları kapatır — Moves the new parts to their coded spots, disables unused ones</summary>
        void YeniParcalar(AtolyeVeri v)
        {
            // Balon: odada pompa, sayfada sepet — Balloon: pump in the room, basket on the page
            if (Balon != null)
            {
                bool pompa = AtolyeVeri.Var(v.Pompa), sepet = AtolyeVeri.Var(v.Sepet);
                if (BalonPompa != null) { BalonPompa.gameObject.SetActive(pompa); if (pompa) BalonPompa.position = OdaHucre(v.Pompa.x, v.Pompa.z); }
                if (BalonSepet != null)
                {
                    BalonSepet.gameObject.SetActive(sepet);
                    if (sepet)
                    {
                        Vector3 h = SayfaHucre(v.Sepet.x, v.Sepet.y);
                        Balon.SepetX = h.x; Balon.TabanY = h.y + 0.5f;
                        BalonSepet.position = new Vector3(h.x, h.y + 0.5f, 0f);
                        if (Balon.Sepet != null) Balon.Sepet.position = BalonSepet.position;
                    }
                }
                Balon.Yukseklik = 7f; Balon.IgneYuksekligi = 999f;   // Atölyede iğne yok: fazla şişen balon yine patlar — no pin in the workshop: overinflating still pops it
                Balon.enabled = pompa && sepet;
            }

            // Sapan: odada dev sapan, sayfada en çok iki küçük sapan (önündeki 3 m fırlatır) — Slingshot: giant one in the room, up to two small ones on the page
            if (Sapan != null)
            {
                bool oda = AtolyeVeri.Var(v.DevSapan);
                if (SapanOda != null) { SapanOda.gameObject.SetActive(oda); if (oda) SapanOda.position = OdaHucre(v.DevSapan.x, v.DevSapan.z); }
                var rampalar = new List<SapanAlani.Rampa>();
                for (int i = 0; SapanSayfa != null && i < SapanSayfa.Length; i++)
                {
                    if (SapanSayfa[i] == null) continue;
                    bool var_ = i < v.Sapanlar.Count;
                    SapanSayfa[i].gameObject.SetActive(var_);
                    if (!var_) continue;
                    Vector3 h = SayfaHucre(v.Sapanlar[i].x, v.Sapanlar[i].y);
                    float taban = h.y - 0.5f;
                    SapanSayfa[i].position = new Vector3(h.x, taban, 0.7f);
                    rampalar.Add(new SapanAlani.Rampa { X0 = h.x - 1.5f, X1 = h.x + 1.5f, YMax = taban + 3f });
                }
                Sapan.Rampalar = rampalar.ToArray();
                Sapan.enabled = oda;   // Sayfada sapan yoksa da lastikler çizilsin — draw the bands even without a page slingshot
            }

            // Ters yer çekimi: odada şövale, bütün sayfa döner — Reverse gravity: easel in the room, the whole page flips
            if (Ters != null)
            {
                bool var_ = AtolyeVeri.Var(v.Sovale);
                if (TersSovale != null) { TersSovale.gameObject.SetActive(var_); if (var_) TersSovale.position = OdaHucre(v.Sovale.x, v.Sovale.z); }
                Ters.X0 = SayfaX0 - 2f; Ters.X1 = SayfaX0 + AtolyeVeri.G + 2f;
                Ters.enabled = var_;
            }

            // Müzik kutusu: odada kutu, sayfada en çok dört nota (çeyrek tur arayla) — Music box: box in the room, up to four notes (a quarter turn apart)
            if (Muzik != null)
            {
                bool kutu = AtolyeVeri.Var(v.MuzikKutusu);
                if (MuzikOda != null) { MuzikOda.gameObject.SetActive(kutu); if (kutu) MuzikOda.position = OdaHucre(v.MuzikKutusu.x, v.MuzikKutusu.z); }
                var notalar = new List<MuzikKutusuAlani.Nota>();
                for (int i = 0; NotaHavuz != null && i < NotaHavuz.Length; i++)
                {
                    if (NotaHavuz[i] == null) continue;
                    bool var_ = i < v.Notalar.Count;
                    NotaHavuz[i].gameObject.SetActive(var_);
                    if (!var_) continue;
                    Vector3 h = SayfaHucre(v.Notalar[i].x, v.Notalar[i].y);
                    var n = new MuzikKutusuAlani.Nota { Rb = NotaHavuz[i], TabanY = h.y + 0.5f, Genlik = 3f, Faz0 = i * Mathf.PI / 2f };
                    n.Gp = NotaHavuz[i].GetComponent<GolgePlatform>();
                    float y0 = n.TabanY + n.Genlik * (0.5f - 0.5f * Mathf.Cos(n.Faz0));
                    NotaHavuz[i].position = new Vector2(h.x, y0); NotaHavuz[i].transform.position = new Vector3(h.x, y0, 0f);
                    n.Y = y0;
                    notalar.Add(n);
                }
                Muzik.Notalar = notalar.ToArray();
                Muzik.enabled = kutu;
            }

            // Slayt makinesi: odada projektör, sayfada üç slaydın platformları — Slide projector: projector in the room, the three slides' platforms on the page
            if (Slayt != null)
            {
                bool makine = AtolyeVeri.Var(v.Projektor);
                if (SlaytOda != null) { SlaytOda.gameObject.SetActive(makine); if (makine) SlaytOda.position = OdaHucre(v.Projektor.x, v.Projektor.z); }
                var platlar = new List<GameObject>();
                var slayt = new List<int>();
                for (int i = 0; SlaytHavuz != null && i < SlaytHavuz.Length; i++)
                {
                    var p = SlaytHavuz[i];
                    if (p == null) continue;
                    bool var_ = i < v.Slaytlar.Count;
                    p.SetActive(var_);
                    if (!var_) continue;
                    var s = v.Slaytlar[i];
                    Vector3 h = SayfaHucre(s.x, s.y);
                    p.transform.position = new Vector3(h.x, h.y + 0.5f, 0f);
                    for (int k = 0; k < 3; k++)
                    {
                        var m = p.transform.Find("Model_" + k);
                        if (m != null) m.gameObject.SetActive(k == s.s);
                    }
                    var c = p.GetComponent<Collider2D>();
                    if (c != null) c.enabled = true;
                    platlar.Add(p); slayt.Add(s.s);
                }
                Slayt.Platformlar = platlar.ToArray();
                Slayt.PlatformSlayt = slayt.ToArray();
                Slayt.enabled = makine;
                Slayt.Yenile();
            }
        }

        static int SahteMaske(AtolyeVeri v)
        {
            int maske = 0, i = 0;
            for (int z = 0; z < AtolyeVeri.OZ; z++)
                for (int x = 0; x < AtolyeVeri.OG; x++)
                {
                    byte h = v.OdaAl(x, z);
                    if (h != AtolyeVeri.Cam && h != AtolyeVeri.SahteCam) continue;
                    if (h == AtolyeVeri.SahteCam && i < 31) maske |= 1 << i;
                    i++;
                }
            return maske;
        }

        // Kurulum — Build
        void Temizle(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var c = t.GetChild(i);
                c.SetParent(null, false); // Hemen ayır: aynı karede yeniden kurulanlarla karışmasın — Detach now so it doesn't mix with same-frame rebuilds
                Destroy(c.gameObject);
            }
        }

        void Kur(AtolyeVeri v)
        {
            if (uretilen2D == null) return;
            Temizle(uretilen2D); Temizle(uretilen3D); Temizle(engeller);
            karanlikta.Clear();
            BolumAyarla(v);

            // Sayfa: aynı türden yan yana hücreler tek parça (KAFA ek yerine takılmasın) — Page: merge same-type neighbor cells (KAFA won't snag on seams)
            for (int y = 0; y < AtolyeVeri.Y; y++)
            {
                int x = 0;
                while (x < AtolyeVeri.G)
                {
                    byte t = v.Al(x, y);
                    if (t == AtolyeVeri.Bos) { x++; continue; }
                    int bas = x;
                    while (x < AtolyeVeri.G && v.Al(x, y) == t) x++;
                    SayfaParcasi(t, bas, x - bas, y);
                }
            }
            if (Cikis2D != null) Cikis2D.position = new Vector3(SayfaX0 + v.Cikis2DX + 0.5f, v.Cikis2DY - 1f, 0f);

            Yerlestir(Salter, v.Salter, true, Vector3.zero);
            Yerlestir(Bekci, v.Bekci, true, new Vector3(0f, 0.5f, 0.6f));
            if (BekciMetre3D != null) BekciMetre3D.SetActive(AtolyeVeri.Var(v.Bekci));

            for (int i = 0; ZamanSilgileri != null && i < ZamanSilgileri.Length; i++)
                ZamanAyarla(ZamanSilgileri[i], i < v.ZamanSilgi.Count ? v.ZamanSilgi[i] : ((byte, byte)?)null, new Vector2(3f, 0f), 2f, i * 0.33f, 0.2f);
            for (int i = 0; ZamanPlatformlari != null && i < ZamanPlatformlari.Length; i++)
                ZamanAyarla(ZamanPlatformlari[i], i < v.ZamanPlatform.Count ? v.ZamanPlatform[i] : ((byte, byte)?)null, new Vector2(0f, 3f), 4f, i * 0.08f, -0.3f);

            if (MiknatisAlani != null && Demirler != null)
            {
                bool varDemir = v.Demir.Count > 0;
                for (int i = 0; i < Demirler.Length; i++)
                {
                    if (Demirler[i] == null) continue;
                    bool aktif = i < v.Demir.Count;
                    Demirler[i].gameObject.SetActive(aktif);
                    if (!aktif) continue;
                    Vector3 h = SayfaHucre(v.Demir[i].x, v.Demir[i].y);
                    MiknatisAlani.Raylar[i] = new Vector2(Mathf.Max(SayfaX0 + 1.5f, h.x - 5f), Mathf.Min(SayfaX0 + AtolyeVeri.G - 1.5f, h.x + 5f));
                    MiknatisAlani.PlatformY[i] = h.y + 0.2f;
                    Demirler[i].position = new Vector2(h.x, h.y + 0.2f);
                    Demirler[i].transform.position = Demirler[i].position;
                }
                MiknatisAlani.gameObject.SetActive(varDemir);
            }

            // Oda: zemin (çukur ve camlarda yok), duvarlar, camlar — Room: floor (none on pits/glass), walls, glass
            for (int z = 0; z < AtolyeVeri.OZ; z++)
            {
                int x = 0;
                while (x < AtolyeVeri.OG)
                {
                    bool zemin = OdaZemini(v.OdaAl(x, z));
                    int bas = x;
                    while (x < AtolyeVeri.OG && OdaZemini(v.OdaAl(x, z)) == zemin) x++;
                    if (!zemin) continue;
                    var p = OdaHucre(bas, z);
                    Parca(PrimitiveType.Cube, uretilen3D, "Zemin", new Vector3(OdaX0 + bas + (x - bas) / 2f, -0.5f, p.z), new Vector3(x - bas, 1f, 1f), Zemin, Katman.D3, true);
                }
                x = 0;
                while (x < AtolyeVeri.OG)
                {
                    if (v.OdaAl(x, z) != AtolyeVeri.Duvar) { x++; continue; }
                    int bas = x;
                    while (x < AtolyeVeri.OG && v.OdaAl(x, z) == AtolyeVeri.Duvar) x++;
                    var p = OdaHucre(bas, z);
                    Parca(PrimitiveType.Cube, uretilen3D, "Duvar", new Vector3(OdaX0 + bas + (x - bas) / 2f, 1f, p.z), new Vector3(x - bas, 2f, 1f), Duvar, Katman.D3, true);
                }
            }
            CamlariKur(v);
            YeniParcalar(v);
            if (Bolum.Cikis3D != null) Bolum.Cikis3D.position = OdaHucre(v.Cikis3DX, v.Cikis3DZ) + Vector3.up * 1.5f;

            // Kapılar (KAFA şaltere basınca iner), plaka, hedef, saat, ayna — Doors (lower when KAFA hits the switch), plate, target, clock, mirror
            for (int i = 0; Kapilar != null && i < Kapilar.Length; i++)
            {
                if (Kapilar[i] == null) continue;
                bool aktif = i < v.Kapilar.Count;
                Kapilar[i].gameObject.SetActive(aktif);
                if (aktif) Kapilar[i].Ayarla(OdaHucre(v.Kapilar[i].x, v.Kapilar[i].z) + Vector3.up * 1.5f);
            }
            Yerlestir(Plaka, v.Plaka, false, Vector3.zero);
            Yerlestir(Hedef, v.Hedef, false, Vector3.up * 2.2f);
            Yerlestir(Saat, v.Saat, false, Vector3.up * 1.6f);
            if (Ayna != null)
            {
                bool var_ = AtolyeVeri.Var(v.Ayna);
                if (var_)
                {
                    Vector3 h = OdaHucre(v.Ayna.x, v.Ayna.z);
                    AynaCam.position = h + Vector3.up * 1.5f;
                    float fx = h.x - 6f < OdaX0 + 1f ? h.x + 6f : h.x - 6f; // Fener aynanın yanında, ışığı aynaya tutar — Lantern sits beside the mirror, aimed at it
                    AynaFener.position = new Vector3(fx, 0f, h.z);
                }
                Ayna.gameObject.SetActive(var_);
            }

            // Karanlıkta sadece fenerin aydınlattığı yerde görünen parçalar — Parts visible only where the lantern lights the dark
            if (Karanlik != null)
            {
                foreach (Transform c in uretilen2D) if (c.name != "Gizli") karanlikta.Add(c.gameObject);
                foreach (Transform c in engeller) karanlikta.Add(c.gameObject);
                bool acik = Karanlik.enabled;
                Karanlik.Sayfa = new Rect(SayfaX0 - 1f, -2f, AtolyeVeri.G + 2f, AtolyeVeri.Y + 4f);
                Karanlik.Yenile(karanlikta.ToArray());
                Karanlik.enabled = acik;
            }
        }

        static bool OdaZemini(byte h) => h == AtolyeVeri.Zemin || h == AtolyeVeri.Duvar;

        void SayfaParcasi(byte t, int bas, int uzun, int y)
        {
            Vector3 merkez = new Vector3(SayfaX0 + bas + uzun / 2f, y - 0.5f, 0f);
            switch (t)
            {
                case AtolyeVeri.Blok:
                {
                    var go = Parca(PrimitiveType.Cube, uretilen2D, "Blok", merkez, new Vector3(uzun, 1f, 2f), Blok, Katman.D2, false);
                    go.AddComponent<BoxCollider2D>().size = Vector2.one;
                    break;
                }
                case AtolyeVeri.Silgi:
                {
                    var go = Parca(PrimitiveType.Cube, uretilen2D, "Silgi", merkez, new Vector3(uzun, 0.8f, 1.2f), Silgi, Katman.D2, false);
                    var c = go.AddComponent<BoxCollider2D>();
                    c.size = Vector2.one;
                    c.isTrigger = true;
                    go.AddComponent<Tehlike2D>();
                    break;
                }
                case AtolyeVeri.Engel:
                {
                    var go = Parca(PrimitiveType.Cube, engeller, "Engel", merkez, new Vector3(uzun, 1f, 2f), Engel, Katman.D2, false);
                    go.AddComponent<BoxCollider2D>().size = Vector2.one;
                    break;
                }
                case AtolyeVeri.Gizli:
                {
                    var go = Parca(PrimitiveType.Cube, uretilen2D, "Gizli", merkez, new Vector3(uzun, 0.5f, 2f), Gizli, Katman.D2, false);
                    go.transform.position = merkez + Vector3.up * 0.25f;
                    go.AddComponent<BoxCollider2D>().size = Vector2.one;
                    go.AddComponent<RolIpucu>().GorenRol = Rol.Beden; // Sadece BEDEN görür, KAFA'ya tarif eder — Only BEDEN sees it and describes it to KAFA
                    break;
                }
                case AtolyeVeri.Yasak:
                {
                    var go = new GameObject("KalemYasak");
                    go.layer = Katman.D2;
                    go.transform.SetParent(uretilen2D, false);
                    go.transform.position = merkez;
                    var c = go.AddComponent<BoxCollider2D>();
                    c.isTrigger = true;
                    c.size = new Vector2(uzun, 1f);
                    go.AddComponent<KalemYasak>();
                    Parca(PrimitiveType.Quad, go.transform, "Gorsel", merkez + new Vector3(0f, 0f, 1.2f), new Vector3(uzun, 1f, 1f), Yasak, Katman.D2, false);
                    break;
                }
            }
        }

        void ZamanAyarla(ZamanHareketli z, (byte x, byte y)? konum, Vector2 genlik, float periyot, float faz, float yOfset)
        {
            if (z == null) return;
            z.gameObject.SetActive(konum.HasValue);
            if (!konum.HasValue) return;
            Vector3 h = SayfaHucre(konum.Value.x, konum.Value.y);
            z.Bolum = Bolum;
            z.Merkez = new Vector2(h.x, h.y + yOfset);
            z.Genlik = genlik;
            z.Periyot = periyot;
            z.Faz = faz;
        }

        void Yerlestir(GameObject go, (byte x, byte y) p, bool sayfa, Vector3 ofset)
        {
            if (go == null) return;
            bool var_ = AtolyeVeri.Var(p);
            go.SetActive(var_);
            if (!var_) return;
            Vector3 h = sayfa ? SayfaHucre(p.x, p.y) + Vector3.down * 0.5f : OdaHucre(p.x, p.y);
            go.transform.position = h + ofset;
        }

        void CamlariKur(AtolyeVeri v)
        {
            if (Kopru == null) return;
            var parcalar = new List<CamParca>();
            for (int z = 0; z < AtolyeVeri.OZ; z++)
                for (int x = 0; x < AtolyeVeri.OG; x++)
                {
                    byte h = v.OdaAl(x, z);
                    if ((h != AtolyeVeri.Cam && h != AtolyeVeri.SahteCam) || parcalar.Count >= 31) continue;
                    Vector3 p = OdaHucre(x, z);
                    var cam = new GameObject("Cam");
                    cam.layer = Katman.D3;
                    cam.transform.SetParent(uretilen3D, false);
                    cam.transform.position = p + Vector3.down * 0.1f;
                    cam.AddComponent<BoxCollider>().size = new Vector3(1f, 0.2f, 1f);
                    Parca(PrimitiveType.Cube, cam.transform, "Gorsel", cam.transform.position, new Vector3(0.96f, 0.2f, 0.96f), Cam, Katman.D3, false);
                    // Sahte camın kırmızı X'i: sadece KAFA görür, BEDEN'e söyler — Fake glass red X: only KAFA sees it and tells BEDEN
                    var x_ = new GameObject("SahteIsareti");
                    x_.layer = Katman.D3;
                    x_.transform.SetParent(uretilen3D, false);
                    x_.transform.position = p + Vector3.up * 0.03f;
                    Parca(PrimitiveType.Cube, x_.transform, "X1", x_.transform.position, new Vector3(0.9f, 0.04f, 0.12f), Catlak, Katman.D3, false).transform.rotation = Quaternion.Euler(0f, 45f, 0f);
                    Parca(PrimitiveType.Cube, x_.transform, "X2", x_.transform.position, new Vector3(0.9f, 0.04f, 0.12f), Catlak, Katman.D3, false).transform.rotation = Quaternion.Euler(0f, -45f, 0f);
                    x_.AddComponent<RolIpucu>().GorenRol = Rol.Kafa;
                    var cp = cam.AddComponent<CamParca>();
                    cp.Kopru = Kopru;
                    cp.Index = parcalar.Count;
                    cp.Catlak = x_;
                    parcalar.Add(cp);
                }
            Kopru.Parcalar = parcalar.ToArray();
            Kopru.Uygula();
        }

        void IzgaraKur()
        {
            const float k = 0.04f;
            for (int x = 0; x <= AtolyeVeri.G; x++)
                Parca(PrimitiveType.Cube, izgara2D, "D", new Vector3(SayfaX0 + x, AtolyeVeri.Y / 2f - 1f, 1.05f), new Vector3(k, AtolyeVeri.Y, k), Izgara, Katman.D2, false);
            for (int y = 0; y <= AtolyeVeri.Y; y++)
                Parca(PrimitiveType.Cube, izgara2D, "Y", new Vector3(SayfaX0 + AtolyeVeri.G / 2f, y - 1f, 1.05f), new Vector3(AtolyeVeri.G, k, k), Izgara, Katman.D2, false);
            for (int x = 0; x <= AtolyeVeri.OG; x++)
                Parca(PrimitiveType.Cube, izgara3D, "D", new Vector3(OdaX0 + x, 0.025f, OdaZ0 + AtolyeVeri.OZ / 2f), new Vector3(k, k, AtolyeVeri.OZ), Izgara, Katman.D3, false);
            for (int z = 0; z <= AtolyeVeri.OZ; z++)
                Parca(PrimitiveType.Cube, izgara3D, "Y", new Vector3(OdaX0 + AtolyeVeri.OG / 2f, 0.025f, OdaZ0 + z), new Vector3(AtolyeVeri.OG, k, k), Izgara, Katman.D3, false);
        }

        public void IzgaraGoster(bool goster)
        {
            if (izgara2D != null) izgara2D.gameObject.SetActive(goster);
            if (izgara3D != null) izgara3D.gameObject.SetActive(goster);
            if (!goster) ImlecGoster(false, false);
        }

        public void ImlecGoster(bool sayfa, bool oda, int x = 0, int y = 0)
        {
            if (imlec2D == null) return;
            imlec2D.gameObject.SetActive(sayfa);
            imlec3D.gameObject.SetActive(oda);
            if (sayfa) imlec2D.position = SayfaHucre(x, y) + new Vector3(0f, 0f, -1.1f);
            if (oda) imlec3D.position = OdaHucre(x, y) + Vector3.up * 0.04f;
        }
    }
}
