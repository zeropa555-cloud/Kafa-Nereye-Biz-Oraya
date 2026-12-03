// ============================================================================
// Kafa Nereye Biz Oraya · GovdeKontrol.cs
// Mekanik: KAFA'nın 2D sayfa karakterini ve BEDEN'in 3D oda karakterini sunucuda yürütür: hareket,
//          kalem çizgisi, kutu taşıma ve fırlatma.
// Neden:   İki farklı boyuttaki (2D sayfa, 3D oda) karakteri tek otoriteden yönetip senkron tutmak
//          için.
// ============================================================================

// KAFA'nın 2D sayfa karakterini ve BEDEN'in 3D oda karakterini sunucuda yürütür: hareket, kalem çizgisi, kutu taşıma ve fırlatma.
// Runs KAFA's 2D page character and BEDEN's 3D room character on the server: movement, pen lines, carrying and throwing boxes.

using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>İki oyuncu, iki bağlı dünya: kutuların gölgesi sayfada platform olur, şalter kapıyı açar; tüm fizik sunucuda — Two linked worlds; all physics runs on the server</summary>
    public class GovdeKontrol : NetworkBehaviour
    {
        public static GovdeKontrol I { get; private set; }

        [Header("2D karakter (KAFA)")]
        public Rigidbody2D Rb2;
        public NetworkTransform Nt2;
        public GameObject Gorsel2D;

        [Header("3D karakter (BEDEN)")]
        public CharacterController Cc;
        public NetworkTransform Nt3;
        public GameObject Gorsel3D;

        public readonly NetworkVariable<Vector2> Bakis = new NetworkVariable<Vector2>(new Vector2(90f, 10f)); // Beden'in kamera yönü (yaw, pitch) — Beden's camera direction (yaw, pitch)
        public readonly NetworkVariable<bool> Egik = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<bool> KutuTutuluyor = new NetworkVariable<bool>(false);
        /// <summary>Kafa'nın kalem mürekkebi, yavaşça dolar — Kafa's pen ink, refills slowly</summary>
        public readonly NetworkVariable<float> Murekkep = new NetworkVariable<float>(MurekkepMax);
        public const float MurekkepMax = 9f;
        /// <summary>Şu anki mürekkep sınırı (zor modda yarısı) — Current ink limit (half on hard)</summary>
        public static float MurekkepSiniri => Zor.Aktif ? MurekkepMax * Zor.MurekkepOrani : MurekkepMax;
        public const float MurekkepDolum = 1.1f;   // saniyede — per second
        public const float CizgiMaxParca = 3f;

        float kafaYatay;
        float kafaZiplaZamani = -10f;
        Vector2 bedenGirdi;   // x: yana, y: ileri (kameraya göre) — x: sideways, y: forward (camera-relative)
        bool bedenKosu;
        float bedenZiplaZamani = -10f;
        float sonKafaZiplama = -10f, sonBedenZiplama = -10f; // Sessiz bölüm: art arda zıplama — quiet level: jumping again
        float sonCizim = -10f;
        float dikeyHiz;
        KutuNet tutulan;
        Vector3 normalMerkez;
        GameObject model3D;

        void Awake()
        {
            I = this;
            var t = Gorsel3D != null ? Gorsel3D.transform.Find("MenuKarakter") : null;
            if (t != null) model3D = t.gameObject;
        }

        public override void OnNetworkSpawn()
        {
            I = this;
            normalMerkez = Cc.center;
            if (!IsServer) Cc.enabled = false;
            Rb2.sleepMode = RigidbodySleepMode2D.NeverSleep; // Dururken de şalter/çıkış algılansın — Keep detecting switch/exit while idle
            FizikAyarla();
        }

        /// <summary>Beden'in kameranın baktığı yön (nişan, tutma, fırlatma) — Beden's camera look direction (aim, grab, throw)</summary>
        public Vector3 BakisYonu
        {
            get
            {
                Vector2 b = Bakis.Value;
                return Quaternion.Euler(b.y, b.x, 0f) * Vector3.forward;
            }
        }

        public Vector3 GogusNoktasi => Cc.transform.position + Vector3.up * (Egik.Value ? 0.0f : 0.45f);

        bool Aktif => OyunDurumu.I != null && OyunDurumu.I.OyunAktif;

        bool Gonderen(Rol beklenen, RpcParams p) =>
            OyunDurumu.I != null && OyunDurumu.I.RolunVar(p.Receive.SenderClientId, beklenen) && Aktif && !OyunDurumu.I.AraSahnede;

        void FizikAyarla()
        {
            if (!IsServer) return;
            Rb2.simulated = Aktif;
            Cc.enabled = true;
        }

        [Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
        public void KafaEksenRpc(float yatay, RpcParams p = default)
        {
            if (!Gonderen(Rol.Kafa, p)) return;
            kafaYatay = Mathf.Clamp(yatay, -1f, 1f);
        }

        [Rpc(SendTo.Server)]
        public void KafaZiplaRpc(RpcParams p = default)
        {
            if (Gonderen(Rol.Kafa, p)) kafaZiplaZamani = Time.time;
        }

        /// <summary>Kafa fareyle sürükleyerek sayfaya geçici çizgi çizer — Kafa drags the mouse to draw a temporary line on the page</summary>
        [Rpc(SendTo.Server)]
        public void KafaCizRpc(Vector2 a, Vector2 b, RpcParams p = default)
        {
            if (!Gonderen(Rol.Kafa, p)) return;
            float boy = Vector2.Distance(a, b);
            if (boy < 0.15f || boy > CizgiMaxParca + 0.01f) return;
            if (Murekkep.Value < boy) return;
            if (KalemYasak.Icinde(a) || KalemYasak.Icinde(b) || KalemYasak.Icinde((a + b) * 0.5f)) return; // Silgi izi: çizilemez — Eraser trail: no drawing
            // Renkli kalemler: bölümde düz kalem çizmiyorsa önce BEDEN renk seçmeli — Coloured pens: if the plain pen is off here, BEDEN must pick a colour first
            var tur = RenkliKalemAlani.AktifTur(out bool duzYasak);
            if (tur == MurekkepTuru.Normal && duzYasak) return;
            // Karakterin içinden çizilemez (sıkışmasın) — Can't draw through the character (so it doesn't get stuck)
            Vector2 g = Rb2.position;
            Vector2 yon = (b - a) / boy;
            Vector2 en = a + yon * Mathf.Clamp(Vector2.Dot(g - a, yon), 0f, boy);
            if (Vector2.Distance(g, en) < 1.15f) return;
            Murekkep.Value -= boy;
            sonCizim = Time.time;
            CizgiOlusturRpc(a, b, (byte)tur);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void CizgiOlusturRpc(Vector2 a, Vector2 b, byte tur)
        {
            KalemCizgisi.Olustur(a, b, (MurekkepTuru)tur);
            SesYonetici.Cal(Ses.Tik, Random.Range(0.6f, 0.8f));
        }

        [Rpc(SendTo.ClientsAndHost)]
        void CizgileriSilRpc()
        {
            KalemCizgisi.HepsiniSil();
        }

        [Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
        public void BedenEksenRpc(Vector2 girdi, bool kosu, RpcParams p = default)
        {
            if (!Gonderen(Rol.Beden, p)) return;
            bedenGirdi = Vector2.ClampMagnitude(girdi, 1f);
            bedenKosu = kosu;
        }

        [Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
        public void BedenBakisRpc(float yaw, float pitch, RpcParams p = default)
        {
            if (OyunDurumu.I == null || !OyunDurumu.I.RolunVar(p.Receive.SenderClientId, Rol.Beden)) return;
            Bakis.Value = new Vector2(yaw, Mathf.Clamp(pitch, -60f, 70f));
        }

        [Rpc(SendTo.Server)]
        public void BedenZiplaRpc(RpcParams p = default)
        {
            if (Gonderen(Rol.Beden, p)) bedenZiplaZamani = Time.time;
        }

        [Rpc(SendTo.Server)]
        public void BedenEgilRpc(RpcParams p = default)
        {
            if (!Gonderen(Rol.Beden, p)) return;
            if (!Egik.Value) Egik.Value = true;
            else
            {
                // Üstünde tavan varsa kalkamaz — Can't stand up under a ceiling
                Vector3 bas = Cc.transform.position + Vector3.up * 0.2f;
                if (Physics.SphereCast(bas, Cc.radius * 0.9f, Vector3.up, out _, 1.2f, Katman.Maske3D, QueryTriggerInteraction.Ignore))
                    return;
                Egik.Value = false;
                Cc.enabled = false;
                Cc.transform.position += Vector3.up * 0.55f;
                Cc.enabled = true;
            }
        }

        /// <summary>BEDEN sol tuşu bıraktı: müzik kutusunun kolu durur — BEDEN released the button: the music box crank stops</summary>
        [Rpc(SendTo.Server)]
        public void BedenSolBirakRpc(RpcParams p = default)
        {
            if (!Gonderen(Rol.Beden, p)) return;
            MuzikKutusuAlani.HepsiniBirak();
            SapanAlani.HepsiniBirak();
            BalonAlani.HepsiniBirak();
            PencereAlani.HepsiniBirak();
            MakaraAlani.HepsiniBirak();
        }

        /// <summary>Bakış ışınının değdiği ilk daktilo parçası (yarım metre geriden atılır: masaya dayanınca da çalışsın)
        /// The first typewriter part the look ray touches (cast from half a metre back so it works when leaning on the desk)</summary>
        DaktiloAleti BakilanDaktiloParcasi()
        {
            Vector3 yon = BakisYonu;
            var vurus = Physics.SphereCastAll(GogusNoktasi - yon * 0.5f, 0.05f, yon, Ayar.TutmaMesafesi + 0.5f,
                Katman.Maske3D, QueryTriggerInteraction.Ignore);
            System.Array.Sort(vurus, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var h in vurus)
            {
                var d = DaktiloAleti.Bul(h.collider);
                if (d != null && d.Alan != null) return d;
            }
            return null;
        }

        [Rpc(SendTo.Server)]
        public void BedenTutRpc(bool muslukDahil = false, bool tekBasis = false, RpcParams p = default)
        {
            if (!Gonderen(Rol.Beden, p)) return;
            if (tutulan != null) { Birak(); SesYonetici.Herkese(Ses.Tut); SessizBekci.Duyur(Ayar.GurultuBirak); return; }
            // Elde sulama kovası varken sol tık: tarha dök, makarada doldur ya da yere bırak — with the watering can in hand: pour, fill or put down
            var eldeKova = SulamaAlani.KovaEldeki();
            if (eldeKova != null) { eldeKova.EldeTikla(this); return; }

            // Daktilo: kalın SphereCast göğüs hizasındaki boşluk çubuğuna takılıp tuşlara ulaşamıyordu; ince ışınla tam bakılan parçayı bul
            // Typewriter: the thick SphereCast caught the space bar at chest height and never reached the keys; find the exact part with a thin ray
            if (DaktiloAlani.Yakindaki(GogusNoktasi, 4f) != null)
            {
                var dkp = BakilanDaktiloParcasi();
                if (dkp != null) { dkp.Alan.Bas(dkp.Tur); return; }
            }

            // Ayna: sağına tıklanırsa sağa, soluna tıklanırsa sola döner — Mirror turns toward the clicked side
            if (Physics.SphereCast(GogusNoktasi, 0.3f, BakisYonu, out RaycastHit ah, Ayar.TutmaMesafesi,
                    Katman.Maske3D, QueryTriggerInteraction.Ignore))
            {
                var saat = ZamanSaati.Bul(ah.collider);
                if (saat != null && saat.Bolum != null)
                {
                    if (saat.Bolum.ZamanDurdur()) SesYonetici.Herkese(Ses.Ping);
                    else SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var musluk = SuMuslugu.Bul(ah.collider);
                if (musluk != null && musluk.Alan != null && (musluk.Tipa || muslukDahil))
                {
                    musluk.Alan.Tikla(musluk.Tipa);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var pa = PencereAleti.Bul(ah.collider);
                if (pa != null && pa.Alan != null)
                {
                    pa.Alan.Bas(tekBasis);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var sa = SandikAleti.Bul(ah.collider);
                if (sa != null && sa.Alan != null)
                {
                    sa.Alan.Tikla(sa.Tur);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var dk = DaktiloAleti.Bul(ah.collider);
                if (dk != null && dk.Alan != null)
                {
                    dk.Alan.Bas(dk.Tur);   // Sesi Bas çalar (tık ya da zil) — Bas plays the sound (click or bell)
                    return;
                }
                var sk = SaksiAleti.Bul(ah.collider);
                if (sk != null && sk.Alan != null && sk.Alan.Devrik(sk.No))
                {
                    sk.Alan.Dik(sk.No);   // Devrik saksıyı tabureye geri koy (sesi Dik çalar) — put the fallen pot back on its stool (Dik plays the sound)
                    return;
                }
                var ka = KarAleti.Bul(ah.collider);
                if (ka != null && ka.Alan != null)
                {
                    if (ka.Cesit == KarAleti.Tur.Kure) ka.Alan.Salla(); else ka.Alan.Lamba();   // Sesi alan çalar — the area plays the sound
                    return;
                }
                var su = SulamaAleti.Bul(ah.collider);
                if (su != null && su.Alan != null)
                {
                    su.Alan.Tikla(su.No);   // Kova yerdeyse: kovayı al; değilse "önce kovayı al" tıkı (sesi alan çalar) — pick up the can, or a "get the can first" click
                    return;
                }
                var sl = SlaytAleti.Bul(ah.collider);
                if (sl != null && sl.Alan != null)
                {
                    sl.Alan.Ilerle();   // Sesi alan çalar — the area plays the sound
                    return;
                }
                var tr = TrenAleti.Bul(ah.collider);
                if (tr != null && tr.Alan != null)
                {
                    tr.Alan.Makasla(tr.No);   // Sesi alan çalar — the area plays the sound
                    return;
                }
                var kt = KatlamaAleti.Bul(ah.collider);
                if (kt != null && kt.Alan != null)
                {
                    kt.Alan.Tikla();
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var ma = MakaraAleti.Bul(ah.collider);
                if (ma != null && ma.Alan != null)
                {
                    ma.Alan.Bas(tekBasis);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var bl = BalonAleti.Bul(ah.collider);
                if (bl != null && bl.Alan != null)
                {
                    bl.Alan.Bas(tekBasis);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var dm = DominoAleti.Bul(ah.collider);
                if (dm != null && dm.Alan != null)
                {
                    dm.Alan.Tikla(dm.Sira);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var sp = SapanAleti.Bul(ah.collider);
                if (sp != null && sp.Alan != null)
                {
                    sp.Alan.Ger(tekBasis);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var rk = RenkliKalemAleti.Bul(ah.collider);
                if (rk != null && rk.Alan != null)
                {
                    rk.Alan.Sec(rk.Tur);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var ta = TersAleti.Bul(ah.collider);
                if (ta != null && ta.Alan != null)
                {
                    ta.Alan.Tikla();
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var mk = MuzikKutusuAleti.Bul(ah.collider);
                if (mk != null && mk.Alan != null)
                {
                    mk.Alan.Basla(tekBasis);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var van = VantilatorAleti.Bul(ah.collider);
                if (van != null && van.Alan != null)
                {
                    van.Bas();   // Tuşsa o yön, gövdeyse sıradaki — a button picks its direction, the body cycles
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var alet = MutfakAleti.Bul(ah.collider);
                if (alet != null && alet.Alan != null)
                {
                    alet.Alan.Tikla(alet.Cesit);
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
                var ayna = AynaIsigi.Bul(ah.collider);
                if (ayna != null && ayna.Bolum != null)
                {
                    float yeni = Mathf.Clamp(ayna.Bolum.AynaAci.Value + ayna.Yon(ah.point, BakisYonu) * Ayar.AynaAdim,
                        -Ayar.AynaSinir, Ayar.AynaSinir);
                    ayna.Bolum.AynaAci.Value = yeni;
                    SesYonetici.Herkese(Ses.Tik);
                    return;
                }
            }

            // Işın küvet kenarına takıldıysa: önündeki musluk ya da tıpa — If the ray hit the tub rim: the tap or plug in front
            var onunde = SuMuslugu.Onundeki(GogusNoktasi, BakisYonu, MuslukMenzili, muslukDahil ? SuMuslugu.Tur.Hepsi : SuMuslugu.Tur.Tipa);
            if (onunde != null)
            {
                onunde.Alan.Tikla(onunde.Tipa);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var yakinPencere = PencereAlani.Yakindaki(GogusNoktasi, MuslukMenzili);
            if (yakinPencere != null)
            {
                yakinPencere.Bas(tekBasis);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var yakinSandik = SandikAlani.Yakindaki(GogusNoktasi, BakisYonu, MuslukMenzili, out int sandikTur);
            if (yakinSandik != null)
            {
                yakinSandik.Tikla(sandikTur);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var yakinKitap = KatlamaAlani.Yakindaki(GogusNoktasi, MuslukMenzili);
            if (yakinKitap != null)
            {
                yakinKitap.Tikla();
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var yakinMakara = MakaraAlani.Yakindaki(GogusNoktasi, MuslukMenzili);
            if (yakinMakara != null)
            {
                yakinMakara.Bas(tekBasis);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var yakinBalon = BalonAlani.Yakindaki(GogusNoktasi, MuslukMenzili);
            if (yakinBalon != null)
            {
                yakinBalon.Bas(tekBasis);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            if (DominoAlani.Yakindaki(GogusNoktasi, MuslukMenzili, out var yakinDomino, out var yakinSira))
            {
                yakinDomino.Tikla(yakinSira);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var yakinSapan = SapanAlani.Yakindaki(GogusNoktasi, MuslukMenzili);
            if (yakinSapan != null)
            {
                yakinSapan.Ger(tekBasis);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            if (RenkliKalemAlani.Yakindaki(GogusNoktasi, MuslukMenzili, out var yakinKalem, out var yakinTur))
            {
                yakinKalem.Sec(yakinTur);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var yakinTers = TersAlani.Yakindaki(GogusNoktasi, MuslukMenzili);
            if (yakinTers != null)
            {
                yakinTers.Tikla();
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var yakinMk = MuzikKutusuAlani.Yakindaki(GogusNoktasi, MuslukMenzili);
            if (yakinMk != null)
            {
                yakinMk.Basla(tekBasis);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var onundeVan = VantilatorAleti.Onundeki(GogusNoktasi, MuslukMenzili);
            var yakinVan = onundeVan != null ? onundeVan.Alan : VantilatorAlani.Yakindaki(GogusNoktasi, MuslukMenzili);
            if (yakinVan != null)
            {
                if (onundeVan != null) onundeVan.Bas(); else yakinVan.Tikla();
                SesYonetici.Herkese(Ses.Tik);
                return;
            }
            var onundeAlet = MutfakAleti.Onundeki(GogusNoktasi, BakisYonu, MuslukMenzili);
            if (onundeAlet != null)
            {
                onundeAlet.Alan.Tikla(onundeAlet.Cesit);
                SesYonetici.Herkese(Ses.Tik);
                return;
            }

            KutuNet k = null;
            // Önce bakılan yöne kalın ışın (affedici), olmazsa öndeki en yakın kutu — Thick forgiving ray first, else nearest box in front
            if (Physics.SphereCast(GogusNoktasi, 0.45f, BakisYonu, out RaycastHit hit, Ayar.TutmaMesafesi,
                    Katman.Maske3D, QueryTriggerInteraction.Ignore) && hit.rigidbody != null)
                k = hit.rigidbody.GetComponent<KutuNet>();
            if (k == null) k = YakindakiKutu();

            if (k != null && !k.Kilitli.Value)
            {
                tutulan = k;
                k.Tutuldu();
                KutuTutuluyor.Value = true;
                SesYonetici.Herkese(Ses.Tut);
                return;
            }

            // Kutu da yoksa: 3 m içindeki en uygun musluk/tıpa (kutu tutmayı engellemesin diye en sonda) — No box either: best tap/plug within 3 m (last, so it never blocks grabbing boxes)
            var uzak = SuMuslugu.Onundeki(GogusNoktasi, BakisYonu, MuslukMenzili, muslukDahil ? SuMuslugu.Tur.Hepsi : SuMuslugu.Tur.Tipa);
            if (uzak != null)
            {
                uzak.Alan.Tikla(uzak.Tipa);
                SesYonetici.Herkese(Ses.Tik);
            }
        }

        /// <summary>Musluk/tıpaya en fazla bu kadar uzaktan tıklanır — Max click distance for taps/plugs</summary>
        public const float MuslukMenzili = 3f;

        /// <summary>Tutulan kutuyu olduğu yere sabitler (F) — Pins the held box in place (F)</summary>
        [Rpc(SendTo.Server)]
        public void BedenSabitleRpc(RpcParams p = default)
        {
            if (!Gonderen(Rol.Beden, p) || tutulan == null) return;
            KutuNet k = tutulan;
            Birak();
            k.Sabitle();
            SesYonetici.Herkese(Ses.Plaka);
        }

        KutuNet YakindakiKutu()
        {
            KutuNet enIyi = null;
            float enYakin = 2.6f;
            Vector3 ileri = Cc.transform.forward;
            foreach (var k in FindObjectsByType<KutuNet>())
            {
                if (k.Kilitli.Value) continue;
                Vector3 fark = k.transform.position - Cc.transform.position;
                float d = fark.magnitude;
                if (d < enYakin && Vector3.Dot(ileri, fark.normalized) > 0.2f) { enYakin = d; enIyi = k; }
            }
            return enIyi;
        }

        [Rpc(SendTo.Server)]
        public void BedenFirlatRpc(float guc, RpcParams p = default)
        {
            if (!Gonderen(Rol.Beden, p) || tutulan == null) return;
            KutuNet k = tutulan;
            Birak();
            // E ne kadar uzun basılırsa o kadar güçlü (0.45 – 1.5 kat) — Longer E hold, stronger throw (0.45–1.5x)
            Vector3 yon = (BakisYonu + Vector3.up * 0.15f).normalized;
            k.Firlat(yon * Ayar.FirlatmaGucu * Mathf.Clamp(guc, 0.45f, 1.5f));
            SesYonetici.Herkese(Ses.Firlat);
            SessizBekci.Duyur(Ayar.GurultuFirlat);
        }

        [Rpc(SendTo.Server)]
        public void KutulariSifirlaRpc(RpcParams p = default)
        {
            if (!Aktif || OyunDurumu.I.RolOf(p.Receive.SenderClientId) == Rol.Yok) return;
            Birak();
            Bolum.Get(OyunDurumu.I.BolumNo.Value).KutulariSifirla();
        }

        /// <summary>Beden'in yerel kamera yönünü sıfırlamak için herkese gider — Sent to all to reset Beden's local camera direction</summary>
        [Rpc(SendTo.ClientsAndHost)]
        void BakisSifirlaRpc(float yaw)
        {
            YerelGirdi.BakisAyarla(yaw, 10f);
        }

        public void BolumeYerlestir(Bolum b)
        {
            if (!IsServer) return;
            Birak();
            CizgileriSilRpc();
            Murekkep.Value = MurekkepSiniri;
            kafaYatay = 0f;
            bedenGirdi = Vector2.zero;
            Bakis.Value = new Vector2(b.BaslangicYaw, 10f);
            BakisSifirlaRpc(b.BaslangicYaw);
            KafaDog(b);
            BedenDog(b);
            FizikAyarla();
        }

        void KafaDog(Bolum b) => Iki2DIsinla(b.Baslangic2D.position);

        void BedenDog(Bolum b)
        {
            Egik.Value = false;
            Cc.height = Ayar.NormalBoy;
            Cc.center = normalMerkez;
            dikeyHiz = 0f;
            Vector3 s = b.Baslangic3D != null ? b.Baslangic3D.position : new Vector3(b.Baslangic2D.position.x, 1.2f, b.Z3D);
            Uc3DIsinla(s, b.BaslangicYaw);
        }

        /// <summary>Roller yer değişince eski girdiler takılı kalmasın; yeni sahipler yeniden gönderir — Clears stale input after a role swap</summary>
        public void GirdiSifirla()
        {
            if (!IsServer) return;
            kafaYatay = 0f;
            bedenGirdi = Vector2.zero;
            bedenKosu = false;
        }

        public void Durdur()
        {
            if (!IsServer) return;
            Birak();
            kafaYatay = 0f;
            bedenGirdi = Vector2.zero;
            Rb2.linearVelocity = Vector2.zero;
            Rb2.simulated = false;
        }

        void Iki2DIsinla(Vector3 hedef)
        {
            Rb2.position = hedef;
            Rb2.linearVelocity = Vector2.zero;
            Rb2.transform.position = hedef;
            Nt2.Teleport(hedef, Quaternion.identity, Rb2.transform.localScale);
        }

        void Uc3DIsinla(Vector3 hedef, float yaw)
        {
            bool acik = Cc.enabled;
            Cc.enabled = false;
            Quaternion r = Quaternion.Euler(0f, yaw, 0f);
            Cc.transform.SetPositionAndRotation(hedef, r);
            Nt3.Teleport(hedef, r, Cc.transform.localScale);
            Cc.enabled = acik;
        }

        void Birak()
        {
            if (tutulan != null) tutulan.Birakildi();
            tutulan = null;
            if (IsServer) KutuTutuluyor.Value = false;
        }

        public void BirakEger(KutuNet k)
        {
            if (tutulan == k) Birak();
        }

        float gorselAci;
        YonCevir yonCevir;

        void Update()
        {
            if (!IsSpawned) return;

            if (!Gorsel2D.activeSelf) Gorsel2D.SetActive(true);
            if (!Gorsel3D.activeSelf) Gorsel3D.SetActive(true);
            if (model3D != null && !model3D.activeSelf) model3D.SetActive(true);
            // Ters yer çekiminde KAFA'nın görseli baş aşağı döner (herkes kendi hesaplar) — With gravity flipped KAFA's visual turns upside down (each peer computes it)
            gorselAci = Mathf.MoveTowards(gorselAci, TersAlani.TersMi(Rb2.position) ? 180f : 0f, 540f * Time.deltaTime);
            // YonCevir yürüme yönünü de döndürdüğü için dönüşü ona veriyoruz (üstüne yazmayalım) — YonCevir also turns toward the walking direction, so hand it the flip instead of overwriting
            if (yonCevir == null) yonCevir = Gorsel2D.GetComponent<YonCevir>();
            if (yonCevir != null) yonCevir.TersAci = gorselAci;
            else Gorsel2D.transform.localRotation = Quaternion.Euler(0f, 0f, gorselAci);

            if (!IsServer || !Aktif) return;

            Hareket3D();
            DusmeKontrol();

            float sinir = MurekkepSiniri;
            if (Murekkep.Value > sinir) Murekkep.Value = sinir; // zor mod bölüm ortasında açılmaz ama güvenli olsun — clamp for safety
            if (Time.time - sonCizim > 0.6f && Murekkep.Value < sinir)
                Murekkep.Value = Mathf.Min(sinir, Murekkep.Value + MurekkepDolum * Time.deltaTime);
        }

        void FixedUpdate()
        {
            if (!IsSpawned || !IsServer) return;
            if (Rb2.simulated != Aktif) FizikAyarla();
            if (!Aktif) return;

            Hareket2D();
            TutulanKutuyuTasi();
        }

        void Hareket3D()
        {
            if (!Cc.enabled) return;

            float hedefBoy = Egik.Value ? Ayar.EgikBoy : Ayar.NormalBoy;
            Cc.height = hedefBoy;
            Cc.center = Egik.Value
                ? new Vector3(normalMerkez.x, normalMerkez.y - (Ayar.NormalBoy - Ayar.EgikBoy) / 2f, normalMerkez.z)
                : normalMerkez;

            Quaternion kamYaw = Quaternion.Euler(0f, Bakis.Value.x, 0f);
            Vector3 yon = kamYaw * new Vector3(bedenGirdi.x, 0f, bedenGirdi.y);
            float hiz = (Egik.Value ? Ayar.EgikYurume3D : Ayar.Yurume3D) * Gunluk.HizCarpani;
            bool sessizBolum = SessizBekci.Etkin;
            // Sessiz bölüm: Shift koşturmaz, yavaş ve sessiz yürütür; normal yürümek gürültüdür (eğilerek yürümek de sessiz)
            // Quiet level: Shift doesn't run but sneaks; normal walking is noisy (crouch-walking is quiet too)
            if (sessizBolum)
            {
                if (bedenKosu) hiz *= Ayar.SessizYurume;
                else if (!Egik.Value && Cc.isGrounded && bedenGirdi.sqrMagnitude > 0.04f) SessizBekci.Duyur(Ayar.GurultuAdim * Time.deltaTime);
            }
            else if (bedenKosu && !Egik.Value && tutulan == null) hiz *= 1.5f;
            if (tutulan != null) hiz *= 0.75f;
            Vector3 hareket = yon * hiz;

            Vector3 bakilan = tutulan != null ? kamYaw * Vector3.forward : yon;
            if (bakilan.sqrMagnitude > 0.01f)
            {
                Quaternion hedef = Quaternion.LookRotation(bakilan, Vector3.up);
                Cc.transform.rotation = Quaternion.Slerp(Cc.transform.rotation, hedef, 12f * Time.deltaTime);
            }

            if (Cc.isGrounded && dikeyHiz < 0f) dikeyHiz = -2f;
            if (Time.time - bedenZiplaZamani < 0.15f && Cc.isGrounded && !Egik.Value)
            {
                dikeyHiz = Ayar.Zipla3D;
                bedenZiplaZamani = -10f;
                SesYonetici.Herkese(Ses.Zipla);
                ZiplamaGurultusu(ref sonBedenZiplama, Ayar.GurultuZiplaBeden);
            }

            dikeyHiz += Ayar.Yercekimi3D * Time.deltaTime;
            hareket.y = dikeyHiz;
            Cc.Move(hareket * Time.deltaTime);
        }

        void Hareket2D()
        {
            Vector2 v = Rb2.linearVelocity;
            v.x = kafaYatay * Ayar.Yurume2D * Gunluk.HizCarpani;

            // Ters yer çekimi: defter ters çevrilince KAFA tavana düşer — Reverse gravity: KAFA falls to the ceiling while the notebook is flipped
            float yon = TersAlani.TersMi(Rb2.position) ? -1f : 1f;
            if (tabanYercekimi <= 0f) tabanYercekimi = Mathf.Abs(Rb2.gravityScale);
            Rb2.gravityScale = tabanYercekimi * yon;

            // Hareketli gölgeye yapışık taşınır: kutu sarsılınca Kafa savrulmaz, gölgeyle iner-kalkar — Rides a moving shadow so Kafa isn't flung off
            Collider2D zemin = Zemin2D(yon);
            if (zemin != null && zemin.TryGetComponent(out GolgePlatform gp))
            {
                v.x += gp.Hiz.x;
                v.y = gp.Hiz.y;
                // Sunum modunda Beden oynanırken Kafa kendi kendine kayıp düşmesin — In presentation mode, idle Kafa must not slide off
                if (OyunDurumu.I != null && OyunDurumu.I.SunumModu.Value && YerelGirdi.AktifRol != Rol.Kafa)
                    v.x = gp.Hiz.x;
            }
            else if (OyunDurumu.I != null && OyunDurumu.I.SunumModu.Value && YerelGirdi.AktifRol != Rol.Kafa && zemin != null)
                v.x = 0f;

            // Renkli kalemler: sarı çizgi zıplatır, mavi çizgi kaydırır — Coloured pens: yellow line bounces, blue line slides
            var cizgi = zemin != null ? zemin.GetComponent<KalemCizgisi>() : null;
            var zt = cizgi != null ? cizgi.Tur : MurekkepTuru.Normal;
            if (zt == MurekkepTuru.Kaygan)
            {
                float y0 = kafaYatay != 0f ? Mathf.Sign(kafaYatay) : Mathf.Abs(kaymaHizi) > 0.1f ? Mathf.Sign(kaymaHizi) : 0f;
                kaymaHizi = Mathf.MoveTowards(kaymaHizi, y0 * KaymaHizi, 16f * Time.fixedDeltaTime);
                v.x = kaymaHizi;
            }
            else if (zemin != null) kaymaHizi = 0f;
            else
            {
                v.x = Mathf.Clamp(v.x + kaymaHizi, -KaymaHizi, KaymaHizi);   // Kayıp atlayan hızını korur — Momentum carries into the jump
                kaymaHizi = Mathf.MoveTowards(kaymaHizi, 0f, 2.5f * Time.fixedDeltaTime);
            }
            if (zt == MurekkepTuru.Ziplatan && yon * v.y <= 0.5f)
            {
                v.y = ZiplatanHiz * yon;
                kafaZiplaZamani = -10f;
                SesYonetici.Herkese(Ses.Zipla);
            }

            // Sapan: fırlatılan KAFA yere inene kadar yatay hızını korur (az bir hava kontrolüyle) — Slingshot: a launched KAFA keeps its horizontal speed until landing (with slight air control)
            if (firlatmaX != 0f)
            {
                if (zemin != null && Time.time - firlatmaZamani > 0.25f) firlatmaX = 0f;
                else v.x = firlatmaX + kafaYatay * 1.5f;
            }

            // Vantilatör: havadaki KAFA rüzgârla savrulur — Fan: airborne KAFA drifts with the wind
            if (zemin == null) v.x += VantilatorAlani.RuzgarItisi(Rb2.position);

            if (Time.time - kafaZiplaZamani < 0.15f && zemin != null)
            {
                v.y = Ayar.Zipla2D * yon;
                kafaZiplaZamani = -10f;
                SesYonetici.Herkese(Ses.Zipla);
                ZiplamaGurultusu(ref sonKafaZiplama, Ayar.GurultuZiplaKafa);
            }
            // Sessiz bölüm: KAFA normal hızda yürürse ses çıkar; Shift ile (yarım hız) sessiz — quiet level: KAFA walking at full speed is noisy; sneaking (half speed) is silent
            if (zemin != null && Mathf.Abs(kafaYatay) > 0.6f && SessizBekci.Etkin) SessizBekci.Duyur(Ayar.GurultuAdim * Time.fixedDeltaTime);
            // Mutfak: buhar sütunu KAFA'yı yukarı taşır — Kitchen: steam column lifts KAFA
            float buhar = MutfakAlani.BuharItisi(Rb2.position);
            if (buhar > 0f) v.y = Mathf.Max(v.y, buhar);
            Rb2.linearVelocity = v;
        }

        readonly Collider2D[] temas = new Collider2D[6];

        float tabanYercekimi;
        float kaymaHizi;
        float firlatmaX, firlatmaZamani;

        /// <summary>Sapan: KAFA'yı verilen hızla fırlat (sunucu) — Slingshot: launch KAFA with the given velocity (server)</summary>
        public void Firlat(Vector2 hiz)
        {
            if (!IsServer) return;
            firlatmaX = hiz.x;
            firlatmaZamani = Time.time;
            kafaZiplaZamani = -10f;
            kaymaHizi = 0f;
            Rb2.position += Vector2.up * 0.15f;     // Zeminden ayrılsın — Lift off the ground
            Rb2.linearVelocity = hiz;
        }
        const float KaymaHizi = 12f;     // Mavi çizgide ulaşılan hız — Speed reached on a blue line
        const float ZiplatanHiz = 18f;   // Sarı çizginin fırlatması (~6,5 m) — Yellow line bounce (~6.5 m)

        Collider2D Zemin2D(float yon = 1f)
        {
            Vector2 ayak = Rb2.position + Vector2.down * (1.0f * yon); // Ters yer çekiminde "ayak" tepededir — With gravity flipped the "feet" are on top
            var filtre = new ContactFilter2D { useLayerMask = true, layerMask = Katman.Maske2D, useTriggers = false };
            int n = Physics2D.OverlapBox(ayak, new Vector2(0.7f, 0.15f), 0f, filtre, temas);
            for (int i = 0; i < n; i++)
            {
                var c = temas[i];
                if (c.attachedRigidbody == Rb2) continue;
                // Gölge tek yönlü: ancak üstüne basınca zemin sayılır — Shadow is one-way: ground only when stepped on from above
                var gp = c.GetComponent<GolgePlatform>();
                if (gp != null && (yon * (Rb2.linearVelocity.y - gp.Hiz.y) > 0.5f || (yon > 0f ? ayak.y < c.bounds.max.y - 0.2f : ayak.y > c.bounds.min.y + 0.2f))) continue;
                return c;
            }
            return null;
        }

        void TutulanKutuyuTasi()
        {
            if (tutulan == null) return;
            // Kutu bakış yönünde göğüs önünde: yukarı bakınca yükselir (Kafa için asansör) — Box follows gaze; looking up lifts it (an elevator for Kafa)
            Vector3 hedef = GogusNoktasi + BakisYonu * 1.9f;
            hedef.y = Mathf.Max(hedef.y, Cc.transform.position.y - 0.4f);
            tutulan.HedefeCek(hedef, Cc.enabled ? Cc.velocity : Vector3.zero);   // BEDEN'in hızı: kutu geride kalmasın — BEDEN's velocity: the box keeps up
        }

        float sonTehlike = -10f;

        /// <summary>Kafa silgiye değdi (sunucu): düşmüş sayılır, başa döner — Kafa touched an eraser (server): counts as a fall, respawns</summary>
        /// <summary>Sessiz bölüm: tek zıplama sessiz, ArdArdaSure içindeki ikinci zıplama gürültü — quiet level: one jump is silent, a second one soon after is noise</summary>
        void ZiplamaGurultusu(ref float son, float miktar)
        {
            if (Time.time - son < Ayar.ArdArdaSure) SessizBekci.Duyur(miktar);
            son = Time.time;
        }

        /// <summary>Sunucu: bekçi uyandı — KAFA ve BEDEN başa döner, kutular yerine (düşme sayılır)
        /// Server: the guard woke — KAFA and BEDEN go back to the start, boxes reset (counts as a fall)</summary>
        public void BekciUyandi()
        {
            if (!IsServer || OyunDurumu.I == null || !OyunDurumu.I.OyunAktif) return;
            Bolum b = Bolum.Get(OyunDurumu.I.BolumNo.Value);
            if (b == null) return;
            KafaTehlikeyeDegdi();
            Birak();
            BedenDog(b);
            b.KutulariSifirla();
        }

        public void KafaTehlikeyeDegdi()
        {
            if (!IsServer || OyunDurumu.I == null || !OyunDurumu.I.OyunAktif || Time.time - sonTehlike < 1f) return;
            sonTehlike = Time.time;
            Bolum b = Bolum.Get(OyunDurumu.I.BolumNo.Value);
            if (b == null) return;
            OyunDurumu.I.Dustu();
            KafaDog(b);
        }

        void DusmeKontrol()
        {
            Bolum b = Bolum.Get(OyunDurumu.I.BolumNo.Value);
            if (Rb2.position.y < b.OlumY || Rb2.position.y > b.OlumUstY)
            {
                OyunDurumu.I.Dustu();
                KafaDog(b);
            }
            if (Cc.transform.position.y < b.OlumY)
            {
                OyunDurumu.I.Dustu();
                Birak();
                BedenDog(b);
            }
        }

        /// <summary>3D karakter bir şeye çarpınca çağrılır (sadece sunucu) — Called when the 3D character hits something (server only)</summary>
        public void Carpti(ControllerColliderHit hit)
        {
            if (!IsServer) return;
            CamParca cam = hit.collider.GetComponent<CamParca>();
            if (cam != null) cam.Basildi();
        }
    }
}
