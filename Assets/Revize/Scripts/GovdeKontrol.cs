using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// İki oyuncu, iki dünya. KAFA defter sayfasındaki 2D karakteri oynar (yürür, zıplar, kalemle çizer).
    /// BEDEN gerçek odadaki 3D karakteri oynar (yürür, kutuları taşır, fırlatır).
    /// İki dünya birbirine bağlı: odadaki kutuların gölgesi sayfada platform olur,
    /// sayfadaki şalter odadaki kapıyı açar. Bütün fiziği sunucu yürütür.
    /// </summary>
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

        // Herkesin gördüğü durum
        public readonly NetworkVariable<Vector2> Bakis = new NetworkVariable<Vector2>(new Vector2(90f, 10f)); // Beden'in kamera yönü (yaw, pitch)
        public readonly NetworkVariable<bool> Egik = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<bool> KutuTutuluyor = new NetworkVariable<bool>(false);
        /// <summary>Kafa'nın kalemle çizebileceği mürekkep (yavaşça dolar).</summary>
        public readonly NetworkVariable<float> Murekkep = new NetworkVariable<float>(MurekkepMax);
        public const float MurekkepMax = 9f;
        public const float MurekkepDolum = 1.1f;   // saniyede
        public const float CizgiMaxParca = 3f;

        // Sunucu tarafı girdi durumu
        float kafaYatay;
        float kafaZiplaZamani = -10f;
        Vector2 bedenGirdi;   // x: yana, y: ileri (kameraya göre)
        bool bedenKosu;
        float bedenZiplaZamani = -10f;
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
            Rb2.sleepMode = RigidbodySleepMode2D.NeverSleep; // dururken de şalter/çıkış algılansın
            FizikAyarla();
        }

        // ---------- Yardımcılar ----------
        /// <summary>Beden'in kameranın baktığı yön (nişan, tutma, fırlatma).</summary>
        public Vector3 BakisYonu
        {
            get
            {
                Vector2 b = Bakis.Value;
                return Quaternion.Euler(b.y, b.x, 0f) * Vector3.forward;
            }
        }

        /// <summary>Beden'in göğüs hizası.</summary>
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

        // ---------- KAFA (2D) girdileri ----------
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

        /// <summary>Kafa fareyle sürükleyerek defter sayfasına geçici bir çizgi çizer.</summary>
        [Rpc(SendTo.Server)]
        public void KafaCizRpc(Vector2 a, Vector2 b, RpcParams p = default)
        {
            if (!Gonderen(Rol.Kafa, p)) return;
            float boy = Vector2.Distance(a, b);
            if (boy < 0.15f || boy > CizgiMaxParca + 0.01f) return;
            if (Murekkep.Value < boy) return;
            if (KalemYasak.Icinde(a) || KalemYasak.Icinde(b) || KalemYasak.Icinde((a + b) * 0.5f)) return; // silgi izi
            // Karakterin içinden çizilemez (sıkışmasın)
            Vector2 g = Rb2.position;
            Vector2 yon = (b - a) / boy;
            Vector2 en = a + yon * Mathf.Clamp(Vector2.Dot(g - a, yon), 0f, boy);
            if (Vector2.Distance(g, en) < 1.15f) return;
            Murekkep.Value -= boy;
            sonCizim = Time.time;
            CizgiOlusturRpc(a, b);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void CizgiOlusturRpc(Vector2 a, Vector2 b)
        {
            KalemCizgisi.Olustur(a, b);
            SesYonetici.Cal(Ses.Tik, Random.Range(0.6f, 0.8f));
        }

        [Rpc(SendTo.ClientsAndHost)]
        void CizgileriSilRpc()
        {
            KalemCizgisi.HepsiniSil();
        }

        // ---------- BEDEN (3D) girdileri ----------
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
                // Üstünde tavan varsa kalkamaz
                Vector3 bas = Cc.transform.position + Vector3.up * 0.2f;
                if (Physics.SphereCast(bas, Cc.radius * 0.9f, Vector3.up, out _, 1.2f, Katman.Maske3D, QueryTriggerInteraction.Ignore))
                    return;
                Egik.Value = false;
                Cc.enabled = false;
                Cc.transform.position += Vector3.up * 0.55f;
                Cc.enabled = true;
            }
        }

        [Rpc(SendTo.Server)]
        public void BedenTutRpc(RpcParams p = default)
        {
            if (!Gonderen(Rol.Beden, p)) return;
            if (tutulan != null) { Birak(); SesYonetici.Herkese(Ses.Tut); return; }

            KutuNet k = null;
            // Önce baktığı yöne (affedici, kalın ışın), olmazsa önündeki en yakın kutu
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
            }
        }

        /// <summary>Tutulan kutuyu olduğu yere sabitler (F).</summary>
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
            // E ne kadar uzun basılı tutulduysa o kadar güçlü (0.45 – 1.5 kat)
            Vector3 yon = (BakisYonu + Vector3.up * 0.15f).normalized;
            k.Firlat(yon * Ayar.FirlatmaGucu * Mathf.Clamp(guc, 0.45f, 1.5f));
            SesYonetici.Herkese(Ses.Firlat);
        }

        // ---------- Ortak ----------
        [Rpc(SendTo.Server)]
        public void KutulariSifirlaRpc(RpcParams p = default)
        {
            if (!Aktif || OyunDurumu.I.RolOf(p.Receive.SenderClientId) == Rol.Yok) return;
            Birak();
            Bolum.Get(OyunDurumu.I.BolumNo.Value).KutulariSifirla();
        }

        /// <summary>Beden'in yerel kamera yönünü sıfırlamak için herkese gönderilir.</summary>
        [Rpc(SendTo.ClientsAndHost)]
        void BakisSifirlaRpc(float yaw)
        {
            YerelGirdi.BakisAyarla(yaw, 10f);
        }

        // ---------- Sunucu: bölüm yerleşimi ----------
        public void BolumeYerlestir(Bolum b)
        {
            if (!IsServer) return;
            Birak();
            CizgileriSilRpc();
            Murekkep.Value = MurekkepMax;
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

        // ---------- Sunucu: simülasyon ----------
        void Update()
        {
            if (!IsSpawned) return;

            // İki karakter de her zaman görünür (her biri kendi dünyasında)
            if (!Gorsel2D.activeSelf) Gorsel2D.SetActive(true);
            if (!Gorsel3D.activeSelf) Gorsel3D.SetActive(true);
            if (model3D != null && !model3D.activeSelf) model3D.SetActive(true);

            if (!IsServer || !Aktif) return;

            Hareket3D();
            DusmeKontrol();

            if (Time.time - sonCizim > 0.6f && Murekkep.Value < MurekkepMax)
                Murekkep.Value = Mathf.Min(MurekkepMax, Murekkep.Value + MurekkepDolum * Time.deltaTime);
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

            // Hareket kameraya göre: W kameranın baktığı yöne
            Quaternion kamYaw = Quaternion.Euler(0f, Bakis.Value.x, 0f);
            Vector3 yon = kamYaw * new Vector3(bedenGirdi.x, 0f, bedenGirdi.y);
            float hiz = Egik.Value ? Ayar.EgikYurume3D : Ayar.Yurume3D;
            if (bedenKosu && !Egik.Value && tutulan == null) hiz *= 1.5f;
            if (tutulan != null) hiz *= 0.75f; // kutu taşırken yavaş
            Vector3 hareket = yon * hiz;

            // Karakter yürüdüğü yöne döner; kutu tutarken kameranın yönüne bakar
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
            }

            dikeyHiz += Ayar.Yercekimi3D * Time.deltaTime;
            hareket.y = dikeyHiz;
            Cc.Move(hareket * Time.deltaTime);
        }

        void Hareket2D()
        {
            Vector2 v = Rb2.linearVelocity;
            v.x = kafaYatay * Ayar.Yurume2D;

            // Hareket eden bir gölgenin üstündeyse ona yapışık taşınır: Beden zıplayıp kutuyu
            // sarsınca Kafa havaya fırlayıp öbür tarafa savrulmaz, gölgeyle birlikte iner-kalkar.
            Collider2D zemin = Zemin2D();
            if (zemin != null && zemin.TryGetComponent(out GolgePlatform gp))
            {
                v.x += gp.Hiz.x;
                v.y = gp.Hiz.y;
                // Sunum modunda o an Beden oynanıyorsa Kafa kendi kendine kayıp düşmesin
                if (OyunDurumu.I != null && OyunDurumu.I.SunumModu.Value && YerelGirdi.AktifRol != Rol.Kafa)
                    v.x = gp.Hiz.x;
            }
            else if (OyunDurumu.I != null && OyunDurumu.I.SunumModu.Value && YerelGirdi.AktifRol != Rol.Kafa && zemin != null)
                v.x = 0f; // oynanmayan Kafa olduğu yerde dursun

            if (Time.time - kafaZiplaZamani < 0.15f && zemin != null)
            {
                v.y = Ayar.Zipla2D;
                kafaZiplaZamani = -10f;
                SesYonetici.Herkese(Ses.Zipla);
            }
            Rb2.linearVelocity = v;
        }

        readonly Collider2D[] temas = new Collider2D[6];

        Collider2D Zemin2D()
        {
            Vector2 ayak = Rb2.position + Vector2.down * 1.0f;
            var filtre = new ContactFilter2D { useLayerMask = true, layerMask = Katman.Maske2D, useTriggers = false };
            int n = Physics2D.OverlapBox(ayak, new Vector2(0.7f, 0.15f), 0f, filtre, temas);
            for (int i = 0; i < n; i++)
            {
                var c = temas[i];
                if (c.attachedRigidbody == Rb2) continue;
                // Gölge tek yönlü: içinden geçerken değil, ancak üstüne basınca zemin sayılır
                var gp = c.GetComponent<GolgePlatform>();
                if (gp != null && (Rb2.linearVelocity.y - gp.Hiz.y > 0.5f || ayak.y < c.bounds.max.y - 0.2f)) continue;
                return c;
            }
            return null;
        }

        void TutulanKutuyuTasi()
        {
            if (tutulan == null) return;
            // Kutu kameranın baktığı yönde, göğsün önünde: yukarı bakınca kutu yükselir (Kafa için asansör!)
            Vector3 hedef = GogusNoktasi + BakisYonu * 1.9f;
            hedef.y = Mathf.Max(hedef.y, Cc.transform.position.y - 0.4f);
            tutulan.HedefeCek(hedef);
        }

        void DusmeKontrol()
        {
            Bolum b = Bolum.Get(OyunDurumu.I.BolumNo.Value);
            if (Rb2.position.y < b.OlumY)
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

        /// <summary>3D karakter bir şeye çarptığında (sadece sunucuda) çağrılır.</summary>
        public void Carpti(ControllerColliderHit hit)
        {
            if (!IsServer) return;
            CamParca cam = hit.collider.GetComponent<CamParca>();
            if (cam != null) cam.Basildi();
        }
    }
}
