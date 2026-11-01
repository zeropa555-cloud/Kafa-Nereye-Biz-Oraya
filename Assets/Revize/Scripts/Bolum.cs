using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Bir bölüm: başlangıç noktası, 3D odanın derinliği, kilit (bulmaca çözülünce açılır)
    /// ve bölümün kutuları. Kilit açılınca 2D engeller kalkar, çıkış kapısı görünür.
    /// </summary>
    public class Bolum : NetworkBehaviour
    {
        public int No;
        public string Ad = "Bölüm";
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
        public float BaslangicYaw = 90f;
        public bool BaslangictaAcik;
        public GameObject[] AcilincaGizle;
        public GameObject[] AcilincaGoster;
        public KutuNet[] Kutular;

        public readonly NetworkVariable<bool> Acik = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<bool> Salter = new NetworkVariable<bool>(false);
        /// <summary>BEDEN açık kapıdan geçti: kapı artık hep açık.</summary>
        public readonly NetworkVariable<bool> KapiKilit = new NetworkVariable<bool>(false);
        /// <summary>Şalter basılı ya da kapı kalıcı açık.</summary>
        public bool KapiAcik => Salter.Value || KapiKilit.Value;
        /// <summary>Çıkışta bekleyenler: bit0 Kafa (2D kapı), bit1 Beden (3D çıkış).</summary>
        public readonly NetworkVariable<byte> Cikista = new NetworkVariable<byte>(0);

        float kafaCikisZamani = -10f, bedenCikisZamani = -10f, salterZamani = -10f;

        static List<Bolum> liste;

        public static int Sayi { get { Yenile(); return liste.Count; } }

        public static Bolum Get(int no)
        {
            Yenile();
            return liste[Mathf.Clamp(no, 0, liste.Count - 1)];
        }

        static void Yenile()
        {
            if (liste != null && liste.Count > 0 && liste[0] != null) return;
            liste = FindObjectsByType<Bolum>().OrderBy(b => b.No).ToList();
        }

        void OnDestroy() { liste = null; }

        public override void OnNetworkSpawn()
        {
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
            Uygula();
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

        // ---------- Sunucu ----------
        public void Ac()
        {
            if (!IsServer || Acik.Value) return;
            Acik.Value = true;
            SesYonetici.Herkese(Ses.KapiAcildi);
        }

        /// <summary>Sayfadaki şalterin üstünde durulurken her fizik adımında çağrılır.</summary>
        public void SalterBasili() { if (IsServer) salterZamani = Time.time; }

        /// <summary>İki oyuncunun çıkış bölgeleri her fizik adımında bildirir.</summary>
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
            // Beden açık kapıdan geçince kapı kalıcı açılır (Kafa artık şalterden inebilir)
            if (KapiGecisX != 0f && Salter.Value && !KapiKilit.Value && gk3 != null && gk3.Cc.transform.position.x > KapiGecisX)
                KapiKilit.Value = true;

            bool k = Time.time - kafaCikisZamani < 0.15f, b = Time.time - bedenCikisZamani < 0.15f;
            byte durum = (byte)((k ? 1 : 0) | (b ? 2 : 0));
            if (Cikista.Value != durum) Cikista.Value = durum;

            // İkisi de kendi çıkışındaysa (ve kilit açıksa) bölüm biter
            var od = OyunDurumu.I;
            if (k && b && Acik.Value && od != null && od.OyunAktif && od.BolumNo.Value == No)
                od.BolumBitti();
        }

        public void SunucuSifirla()
        {
            if (!IsServer) return;
            Acik.Value = BaslangictaAcik;
            Salter.Value = false;
            KapiKilit.Value = false;
            Cikista.Value = 0;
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
                // Plakaya oturmuş ya da hedefi vurmuş kutu yerinde kalır
                if (!Acik.Value || !k.Kilitli.Value) k.Sifirla();
            }
        }
    }
}
