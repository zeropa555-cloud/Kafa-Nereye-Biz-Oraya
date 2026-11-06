// Bir bölümü yönetir: başlangıç, oda derinliği, kilit, kapılar, çıkış ve ayna/zaman/mıknatıs/su gibi bölüme özel ağ durumları.
// Manages one level: spawn, room depth, lock, doors, exit and level-specific network state like mirror, time, magnet and water.

using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    public class Bolum : NetworkBehaviour
    {
        public int No;
        public string Ad = "Bölüm";
        public bool Atolye;
        /// <summary>Bölümün dünyası (Çalışma Masası, Mutfak, Çocuk Odası, Bahçe) — Level's world (Desk, Kitchen, Kids' Room, Garden)</summary>
        public string Dunya = "Çalışma Masası";
        [TextArea] public string Ipucu = "";
        public Transform Baslangic2D;
        public Transform Baslangic3D;
        [Header("Gölge bağlantısı: odada bu derinlik aralığındaki kutuların gölgesi sayfaya düşer")]
        public float GolgeZMin = 56f;
        public float GolgeZMax = 60f;
        [Header("Sayfadaki şalter basılıyken gizlenen / görünen şeyler (odadaki kapı gibi)")]
        public GameObject[] SalterlaGizle;
        public GameObject[] SalterlaGoster;
        [Tooltip("BEDEN kapı açıkken bu x'i geçerse kapı kalıcı olarak açık kalır (0 = kapalı)")]
        public float KapiGecisX;
        [Header("BEDEN'in odadaki çıkış bölgesi")]
        public Transform Cikis3D;
        public Vector3 Cikis3DBoyut = new Vector3(3f, 4f, 3f);
        public float Z3D = 50f;
        public float OlumY = -10f;
        /// <summary>Ters yer çekiminde bunun üstüne çıkan KAFA düşmüş sayılır — With gravity flipped, KAFA above this counts as fallen</summary>
        public float OlumUstY = 1000f;
        public float BaslangicYaw = 90f;
        public bool BaslangictaAcik;
        public GameObject[] AcilincaGizle;
        public GameObject[] AcilincaGoster;
        public KutuNet[] Kutular;
        public float AynaBaslangic;
        /// <summary>Mıknatıs bölümü: iki demir platformun başlangıç x'leri — Magnet level: start x of the two iron platforms</summary>
        public Vector2 DemirBaslangic;

        public readonly NetworkVariable<bool> Acik = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<bool> Salter = new NetworkVariable<bool>(false);
        /// <summary>BEDEN açık kapıdan geçti: kapı artık hep açık — BEDEN passed the open door: door stays open</summary>
        public readonly NetworkVariable<bool> KapiKilit = new NetworkVariable<bool>(false);
        public bool KapiAcik => Salter.Value || KapiKilit.Value;
        /// <summary>Ayna bölümü: yansıyan ışının açısı (derece); sunucu yazar, herkes görür — Mirror level: reflected beam angle (deg), server-written</summary>
        public readonly NetworkVariable<float> AynaAci = new NetworkVariable<float>(0f);
        /// <summary>Zaman bölümü: zamanın durduğu an (sunucu saati, -1 = akıyor) — Time level: freeze moment (server time, -1 = running)</summary>
        public readonly NetworkVariable<double> ZamanDonma = new NetworkVariable<double>(-1);
        /// <summary>Toplam durma süresi (sayfa saati = gerçek saat - bu) — Total frozen time (page clock = real clock - this)</summary>
        public readonly NetworkVariable<double> ZamanBirikmis = new NetworkVariable<double>(0);
        public readonly NetworkVariable<Vector2> DemirX = new NetworkVariable<Vector2>(Vector2.zero);
        /// <summary>Sessiz bölüm: bekçinin gürültü ölçeği (0..1, sunucu yazar) — Silent level: guard noise meter (0..1, server-written)</summary>
        public readonly NetworkVariable<float> Gurultu = new NetworkVariable<float>(0f);
        public readonly NetworkVariable<int> UyanmaSayisi = new NetworkVariable<int>(0);
        public readonly NetworkVariable<byte> Cikista = new NetworkVariable<byte>(0);

        /// <summary>Rol takası: ikisi aynı anda noktadayken roller değişir; TakasGerekli ise çıkış takastan sonra — Role swap; exit needs swap if required</summary>
        public Transform Takas2D, Takas3D;
        public bool TakasGerekli;
        public Vector2 Takas2DBoyut = new Vector2(2.2f, 2.4f);
        public Vector3 Takas3DBoyut = new Vector3(3f, 4f, 3f);
        /// <summary>bit0: KAFA noktada, bit1: BEDEN noktada, bit2: takas yapıldı — bit0 KAFA on point, bit1 BEDEN on point, bit2 swapped</summary>
        public readonly NetworkVariable<byte> TakasDurum = new NetworkVariable<byte>(0);

        public float SuBaslangic = -3f;
        public readonly NetworkVariable<float> Su = new NetworkVariable<float>(-3f);
        /// <summary>bit0: musluk açık, bit1: tıpa açık — bit0 tap open, bit1 plug open</summary>
        public readonly NetworkVariable<byte> SuMusluk = new NetworkVariable<byte>(0);
        /// <summary>Eriyen mürekkep duvarları (bit i: i. duvar eridi) — Melted ink walls (bit i: wall i melted)</summary>
        public readonly NetworkVariable<int> SuEriyen = new NetworkVariable<int>(0);
        /// <summary>Mutfak (#31): bit0 ocak, bit1 buzdolabı, bit2 su donmuş, bit3 buhar var — Kitchen: stove, fridge, frozen, steam</summary>
        public readonly NetworkVariable<byte> Mutfak = new NetworkVariable<byte>(0);
        /// <summary>Terazi (#32): sol ve sağ kefedeki kutu sayısı — Scale: box count on the left and right pans</summary>
        public readonly NetworkVariable<int> TeraziSol = new NetworkVariable<int>(0);
        public readonly NetworkVariable<int> TeraziSag = new NetworkVariable<int>(0);
        /// <summary>Vantilatör (#33): 0 kapalı, 1 sağa, -1 sola esiyor — Fan: 0 off, 1 blowing right, -1 blowing left</summary>
        public readonly NetworkVariable<int> Ruzgar = new NetworkVariable<int>(0);
        /// <summary>Yelkenli arabaların x konumu (x: 1. araba, y: 2. araba) — Sail carts' x positions</summary>
        public Vector2 YelkenBaslangic;
        public readonly NetworkVariable<Vector2> Yelken = new NetworkVariable<Vector2>(Vector2.zero);
        /// <summary>Müzik kutusu (#34): kolun evresi (radyan) ve şu an çevriliyor mu — Music box: crank phase (radians) and whether it is being turned</summary>
        public readonly NetworkVariable<float> MuzikFaz = new NetworkVariable<float>(0f);
        public readonly NetworkVariable<bool> MuzikCevriliyor = new NetworkVariable<bool>(false);
        /// <summary>Ters yer çekimi (#35): defter ters mi — Reverse gravity: is the notebook flipped</summary>
        public readonly NetworkVariable<bool> Ters = new NetworkVariable<bool>(false);
        /// <summary>Renkli kalemler (#36): seçili mürekkep (0 düz, 1 sarı, 2 mavi, 3 kahverengi) — Coloured pens: selected ink</summary>
        public readonly NetworkVariable<int> KalemTuru = new NetworkVariable<int>(0);
        /// <summary>Sapan (#37): gerginlik (0-1) ve şu an geriliyor mu — Slingshot: tension (0-1) and whether it's being pulled</summary>
        public readonly NetworkVariable<float> SapanGerginlik = new NetworkVariable<float>(0f);
        public readonly NetworkVariable<bool> SapanGeriliyor = new NetworkVariable<bool>(false);
        /// <summary>Domino (#38): baştan kaç taş devrildi, kaçı yeniden kalktı, düşen taş dikildi mi — Domino: tiles down from the start, tiles back up, fallen tile stood up</summary>
        public readonly NetworkVariable<int> DominoDevrik = new NetworkVariable<int>(0);
        public readonly NetworkVariable<int> DominoKalkan = new NetworkVariable<int>(0);
        public readonly NetworkVariable<bool> DominoDizili = new NetworkVariable<bool>(false);
        /// <summary>Balon (#40): içindeki hava (0-1), pompalanıyor mu, kaç kez patladı — Balloon: air (0-1), being pumped, pop count</summary>
        public readonly NetworkVariable<float> BalonHava = new NetworkVariable<float>(0f);
        public readonly NetworkVariable<bool> BalonPompa = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<int> BalonPatlama = new NetworkVariable<int>(0);
        /// <summary>Çatı penceresi (#47): açıklık (0-1), kol dönüyor mu, açma yönünde mi — Skylight: opening (0-1), crank turning, opening direction</summary>
        public readonly NetworkVariable<float> PencereAciklik = new NetworkVariable<float>(0f);
        public readonly NetworkVariable<bool> PencereCevriliyor = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<bool> PencereAcilacak = new NetworkVariable<bool>(true);
        /// <summary>Eski sandık (#47): kapak açık mı, sayfadaki eşya (-1 yok) — Old chest: lid open, item on the page (-1 none)</summary>
        public readonly NetworkVariable<bool> SandikAcik = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<int> SandikEsya = new NetworkVariable<int>(-1);
        /// <summary>İp makarası (#47): sarım (0-1), sarılıyor mu — Rope reel: winding (0-1), being wound</summary>
        public readonly NetworkVariable<float> MakaraSarim = new NetworkVariable<float>(0f);
        public readonly NetworkVariable<bool> MakaraCevriliyor = new NetworkVariable<bool>(false);
        public bool TakasYapildi => (TakasDurum.Value & 4) != 0;

        float kafaCikisZamani = -10f, bedenCikisZamani = -10f, salterZamani = -10f;

        static List<Bolum> liste;

        public static int Sayi { get { Yenile(); return liste.Count; } }

        /// <summary>Atölye bölümünün numarası; normal bölüm sırasına girmez — Workshop level number; not part of normal order</summary>
        public const int AtolyeNo = 99;
        static Bolum atolye;
        public static Bolum AtolyeBolumu
        {
            get
            {
                if (atolye == null) atolye = FindObjectsByType<Bolum>().FirstOrDefault(b => b.Atolye);
                return atolye;
            }
        }

        public static Bolum Get(int no)
        {
            if (no == AtolyeNo && AtolyeBolumu != null) return atolye;
            Yenile();
            return liste[Mathf.Clamp(no, 0, liste.Count - 1)];
        }

        static void Yenile()
        {
            if (liste != null && liste.Count > 0 && liste[0] != null) return;
            liste = FindObjectsByType<Bolum>().Where(b => !b.Atolye).OrderBy(b => b.No).ToList();
        }

        void OnDestroy() { liste = null; atolye = null; }

        public override void OnNetworkSpawn()
        {
            if (IsServer) { AynaAci.Value = AynaBaslangic; DemirX.Value = DemirBaslangic; Su.Value = SuBaslangic; Yelken.Value = YelkenBaslangic; }
            Acik.OnValueChanged += (_, __) => Uygula();
            Salter.OnValueChanged += (_, yeni) =>
            {
                Uygula();
                if (KapiKilit.Value) return;
                SesYonetici.Cal(yeni ? Ses.KapiAcildi : Ses.Plaka, yeni ? 1f : 0.7f);
                if (yeni && Arayuz.I != null && OyunDurumu.I != null && OyunDurumu.I.OyunAktif)
                    Arayuz.I.Bildir(Rol.Beden, "KAFA kapıyı açtı! Hadi geç!", Rol.Kafa, "Kapı açık! BEDEN geçene kadar şalterde bekle.");
            };
            KapiKilit.OnValueChanged += (_, yeni) =>
            {
                Uygula();
                if (yeni && Arayuz.I != null)
                    Arayuz.I.Bildir(Rol.Kafa, "BEDEN geçti! Artık şalterden inebilirsin.", Rol.Beden, "Geçtin! Kapı açık kalacak.");
            };
            if (IsServer) Acik.Value = BaslangictaAcik;
            ZamanDonma.OnValueChanged += (_, yeni) =>
            {
                if (yeni < 0 || Arayuz.I == null || OyunDurumu.I == null || !OyunDurumu.I.OyunAktif || OyunDurumu.I.BolumNo.Value != No) return;
                string sn = Ayar.ZamanDurmaSuresi.ToString("0");
                Arayuz.I.Bildir(Rol.Kafa, $"Zaman durdu! {sn} saniyen var, koş!", Rol.Beden, $"Sayfada zaman durdu ({sn} sn).");
            };
            Uygula();
        }

        /// <summary>İki bilgisayarda da aynı olan saat (sunucu saati) — Clock shared by both PCs (server time)</summary>
        public static double Simdi
        {
            get
            {
                var nm = NetworkManager.Singleton;
                return nm != null && nm.IsListening ? nm.ServerTime.Time : Time.timeAsDouble;
            }
        }

        public bool ZamanDurdu => ZamanDonma.Value >= 0 && Simdi < ZamanDonma.Value + Ayar.ZamanDurmaSuresi;

        /// <summary>Sayfadaki hareketli şeylerin saati: zaman durunca o da durur — Clock for moving page objects; stops when time freezes</summary>
        public double SayfaZamani()
        {
            double simdi = Simdi, bas = ZamanDonma.Value, birikmis = ZamanBirikmis.Value;
            if (bas >= 0)
            {
                if (simdi < bas + Ayar.ZamanDurmaSuresi) return bas - birikmis;
                birikmis += Ayar.ZamanDurmaSuresi; // Durma bitti ama sunucu henüz yazmadıysa da doğru hesapla — Correct even if freeze ended but server hasn't written yet
            }
            return simdi - birikmis;
        }

        /// <summary>0 = saat hazır, 1 = zaman durmuş, 2 = saat yeniden doluyor — 0 ready, 1 frozen, 2 recharging</summary>
        public int SaatDurumu()
        {
            if (ZamanDurdu) return 1;
            double bas = ZamanDonma.Value;
            if (bas >= 0 && Simdi < bas + Ayar.ZamanDurmaSuresi + Ayar.ZamanBekleme) return 2;
            return 0;
        }

        double zamanSonBitis = -100;

        public bool BuBolumde => OyunDurumu.I != null && OyunDurumu.I.IsSpawned && OyunDurumu.I.BolumNo.Value == No;

        /// <summary>Sessiz bölüm: oyuncu mikrofon seviyesini bildirir, sunucu gürültüye çevirir — Silent level: player reports mic level, server turns it into noise</summary>
        [Rpc(SendTo.Server)]
        public void SesBildirRpc(float enerji, float sure)
        {
            if (!BuBolumde) return;
            SessizBekci.Duyur(SessizBekci.SesPayi(Mathf.Clamp01(enerji)) * Mathf.Clamp(sure, 0f, 0.5f));
        }

        /// <summary>BEDEN saate tıkladı (sunucu): hazırsa zamanı durdurur — BEDEN clicked the clock (server): freezes time if ready</summary>
        public bool ZamanDurdur()
        {
            if (!IsServer || ZamanDurdu) return false;
            double simdi = Simdi;
            if (ZamanDonma.Value >= 0)
            {
                zamanSonBitis = ZamanDonma.Value + Ayar.ZamanDurmaSuresi;
                ZamanBirikmis.Value += Ayar.ZamanDurmaSuresi;
                ZamanDonma.Value = -1;
            }
            if (simdi < zamanSonBitis + Ayar.ZamanBekleme) return false;
            ZamanDonma.Value = simdi;
            return true;
        }

        void Uygula()
        {
            bool acik = Acik.Value;
            if (AcilincaGizle != null)
                foreach (var g in AcilincaGizle) if (g) g.SetActive(!acik);
            if (AcilincaGoster != null)
                foreach (var g in AcilincaGoster) if (g) g.SetActive(acik);
            bool s = KapiAcik;
            if (SalterlaGizle != null)
                foreach (var g in SalterlaGizle) if (g) g.SetActive(!s);
            if (SalterlaGoster != null)
                foreach (var g in SalterlaGoster) if (g) g.SetActive(s);
        }

        // Sunucu — Server
        public void Ac()
        {
            if (!IsServer || Acik.Value) return;
            Acik.Value = true;
            SesYonetici.Herkese(Ses.KapiAcildi);
        }

        public void SalterBasili() { if (IsServer) salterZamani = Time.time; }

        public void CikistaBildir(Rol r)
        {
            if (!IsServer) return;
            if (r == Rol.Kafa) kafaCikisZamani = Time.time;
            else if (r == Rol.Beden) bedenCikisZamani = Time.time;
        }

        void FixedUpdate()
        {
            if (!IsSpawned || !IsServer) return;
            bool salter = Time.time - salterZamani < 0.15f;
            var gk3 = GovdeKontrol.I;
            if (Cikis3D != null && gk3 != null)
            {
                Vector3 f = gk3.Cc.transform.position - Cikis3D.position;
                if (Mathf.Abs(f.x) < Cikis3DBoyut.x / 2f && Mathf.Abs(f.y) < Cikis3DBoyut.y / 2f && Mathf.Abs(f.z) < Cikis3DBoyut.z / 2f)
                    bedenCikisZamani = Time.time;
            }
            if (Salter.Value != salter) Salter.Value = salter;
            TakasYokla(gk3);
            // BEDEN açık kapıdan geçince kapı kalıcı açılır (KAFA şalterden inebilir) — Door stays open once BEDEN passes (KAFA may leave the switch)
            if (KapiGecisX != 0f && Salter.Value && !KapiKilit.Value && gk3 != null && gk3.Cc.transform.position.x > KapiGecisX)
                KapiKilit.Value = true;

            bool k = Time.time - kafaCikisZamani < 0.15f, b = Time.time - bedenCikisZamani < 0.15f;
            byte durum = (byte)((k ? 1 : 0) | (b ? 2 : 0));
            if (Cikista.Value != durum) Cikista.Value = durum;

            var od = OyunDurumu.I;
            if (k && b && Acik.Value && TakasGerekli && !TakasYapildi && Time.time - sonTakasUyari > 6f)
            {
                sonTakasUyari = Time.time;
                TakasUyariRpc(); // Çıkıştalar ama takas yapılmadı: neden bitmediğini söyle — At exits but no swap yet: tell players why it didn't end
            }
            if (k && b && Acik.Value && (!TakasGerekli || TakasYapildi) && od != null && od.OyunAktif && od.BolumNo.Value == No)
                od.BolumBitti();
        }

        float sonTakasUyari = -10f;

        [Rpc(SendTo.ClientsAndHost)]
        void TakasUyariRpc()
        {
            if (Arayuz.I != null)
                Arayuz.I.Bildir(Rol.Kafa, "Önce mor takas noktalarına aynı anda basın: roller değişmeden bölüm bitmez.",
                                Rol.Beden, "Önce mor takas noktalarına aynı anda basın: roller değişmeden bölüm bitmez.");
        }

        void TakasYokla(GovdeKontrol gk)
        {
            if (Takas2D == null || Takas3D == null || gk == null) return;
            var od = OyunDurumu.I;
            if (od == null || !od.OyunAktif || od.AraSahnede || od.BolumNo.Value != No) return;
            Vector2 f2 = gk.Rb2.position - (Vector2)Takas2D.position;
            bool k = Mathf.Abs(f2.x) < Takas2DBoyut.x / 2f && f2.y > -0.5f && f2.y < Takas2DBoyut.y;
            Vector3 f3 = gk.Cc.transform.position - Takas3D.position;
            bool b = Mathf.Abs(f3.x) < Takas3DBoyut.x / 2f && Mathf.Abs(f3.y) < Takas3DBoyut.y / 2f && Mathf.Abs(f3.z) < Takas3DBoyut.z / 2f;
            byte d = (byte)((TakasDurum.Value & 4) | (k ? 1 : 0) | (b ? 2 : 0));
            if (k && b && (d & 4) == 0)
            {
                d |= 4;
                od.RolleriDegistir();
            }
            if (TakasDurum.Value != d) TakasDurum.Value = d;
        }

        public void SunucuSifirla()
        {
            if (!IsServer) return;
            TakasDurum.Value = 0;
            Acik.Value = BaslangictaAcik;
            Salter.Value = false;
            KapiKilit.Value = false;
            Cikista.Value = 0;
            AynaAci.Value = AynaBaslangic;
            DemirX.Value = DemirBaslangic;
            Su.Value = SuBaslangic;
            SuMusluk.Value = 0;
            SuEriyen.Value = 0;
            Mutfak.Value = 0;
            TeraziSol.Value = 0;
            TeraziSag.Value = 0;
            Ruzgar.Value = 0;
            Yelken.Value = YelkenBaslangic;
            MuzikFaz.Value = 0f;
            MuzikCevriliyor.Value = false;
            Ters.Value = false;
            KalemTuru.Value = 0;
            SapanGerginlik.Value = 0f;
            SapanGeriliyor.Value = false;
            DominoDevrik.Value = 0;
            DominoKalkan.Value = 0;
            DominoDizili.Value = false;
            BalonHava.Value = 0f;
            BalonPompa.Value = false;
            PencereAciklik.Value = 0f;
            PencereCevriliyor.Value = false;
            PencereAcilacak.Value = true;
            SandikAcik.Value = false;
            SandikEsya.Value = -1;
            MakaraSarim.Value = 0f;
            MakaraCevriliyor.Value = false;
            Gurultu.Value = 0f;
            ZamanDonma.Value = -1;
            ZamanBirikmis.Value = 0;
            zamanSonBitis = -100;
            kafaCikisZamani = bedenCikisZamani = salterZamani = -10f;
            KutulariSifirla();
            var kopru = GetComponent<CamKoprusu>();
            if (kopru != null) kopru.Karistir();
        }

        public void KutulariSifirla()
        {
            if (Kutular == null) return;
            foreach (var k in Kutular)
            {
                if (k == null) continue;
                // Plakaya oturmuş ya da hedefi vurmuş kutu yerinde kalır — Boxes on a plate or that hit the target stay in place
                if (!Acik.Value || !k.Kilitli.Value) k.Sifirla();
            }
        }
    }
}
