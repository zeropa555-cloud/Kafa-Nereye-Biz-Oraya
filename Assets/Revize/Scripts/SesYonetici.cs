using UnityEngine;
using UnityEngine.InputSystem;

namespace KafaNereye
{
    /// <summary>Oyundaki ses efektleri. Sıra, Sesler klasöründeki dosya adlarıyla aynı.</summary>
    public enum Ses : byte
    {
        Zipla, Firlat, Tut, CamKirildi, Plaka, HedefVuruldu, KapiAcildi, Dustu, Boyut, Ping, BolumBitti, Tik
    }

    /// <summary>Müzik ve efektleri çalar. Sunucudaki olaylar OyunDurumu.SesRpc ile herkese duyurulur.</summary>
    public class SesYonetici : MonoBehaviour
    {
        public static SesYonetici I { get; private set; }

        public AudioClip[] Kliplar;   // Ses enum sırasıyla
        public AudioClip Muzik;
        [Range(0, 1)] public float MuzikSesi = 0.35f;
        [Range(0, 1)] public float EfektSesi = 0.85f;

        // Her efektin kendi ses seviyesi (Ses enum sırasıyla)
        static readonly float[] Seviye = { 0.7f, 0.8f, 0.8f, 1f, 0.9f, 0.9f, 0.9f, 0.8f, 0.5f, 0.8f, 0.9f, 0.45f };

        AudioSource muzikKaynak, bitisKaynak;
        AudioClip bitisMuzigi;
        bool bitisCaldi;
        AudioSource[] havuz;
        int sira;

        void Awake()
        {
            I = this;
            MuzikSesi = Ayarlar.Muzik;
            EfektSesi = Ayarlar.Efekt;
            muzikKaynak = gameObject.AddComponent<AudioSource>();
            muzikKaynak.loop = true;
            muzikKaynak.playOnAwake = false;
            muzikKaynak.volume = 0f; // açılışta sessiz başla, intro bitince yavaşça açılır

            // Bitiş şarkısı (Assets/Revize/Resources/Bitis_Muzik.wav): oyun sonu sinematiğinde çalar
            bitisKaynak = gameObject.AddComponent<AudioSource>();
            bitisKaynak.playOnAwake = false;
            bitisKaynak.loop = false;
            bitisMuzigi = Resources.Load<AudioClip>("Bitis_Muzik");

            havuz = new AudioSource[8];
            for (int i = 0; i < havuz.Length; i++)
            {
                havuz[i] = gameObject.AddComponent<AudioSource>();
                havuz[i].playOnAwake = false;
            }
        }

        void Start()
        {
            if (Muzik != null)
            {
                muzikKaynak.clip = Muzik;
                muzikKaynak.Play();
            }
        }

        void Update()
        {
            var kb = Keyboard.current;
            // M: müziği kapat/aç (mikrofon T tuşunda)
            if (kb != null && kb.mKey.wasPressedThisFrame) muzikKaynak.mute = !muzikKaynak.mute;

            // Bitiş şarkısı: sinematik başlayınca çalar, oyun sonu ekranında da bitene kadar sürer
            var od = OyunDurumu.I;
            bool oyunSonu = od != null && od.IsSpawned && od.Faz == Asama.OyunSonu;
            if (Bitis.Aktif && !bitisCaldi && bitisMuzigi != null)
            {
                bitisCaldi = true;
                bitisKaynak.clip = bitisMuzigi;
                bitisKaynak.time = Mathf.Clamp(Bitis.Gecen, 0f, bitisMuzigi.length - 0.1f); // geç girene de aynı yerden
                bitisKaynak.volume = Mathf.Min(1f, MuzikSesi * 1.8f);
                bitisKaynak.Play();
            }
            if (!oyunSonu)
            {
                bitisCaldi = false;
                if (bitisKaynak.isPlaying)
                {
                    bitisKaynak.volume = Mathf.MoveTowards(bitisKaynak.volume, 0f, Time.unscaledDeltaTime * 1.5f);
                    if (bitisKaynak.volume <= 0f) bitisKaynak.Stop();
                }
            }
            bitisKaynak.mute = muzikKaynak.mute;

            // Tanıtım ve bitiş şarkısı sırasında oyunun müziği susar, sonra yavaşça geri gelir
            bool sus = Intro.Aktif || bitisKaynak.isPlaying;
            float hedef = sus ? 0f : MuzikSesi;
            muzikKaynak.volume = Mathf.MoveTowards(muzikKaynak.volume, hedef, Time.unscaledDeltaTime * (sus ? 2f : 0.5f));
        }

        public static bool MuzikKapali => I != null && I.muzikKaynak.mute;

        /// <summary>Sadece bu bilgisayarda çal.</summary>
        public static void Cal(Ses s, float perde = 1f)
        {
            if (I == null || Intro.Aktif) return; // intro sırasında oyun sesleri çalmasın
            int i = (int)s;
            if (I.Kliplar == null || i >= I.Kliplar.Length || I.Kliplar[i] == null) return;
            var k = I.havuz[I.sira];
            I.sira = (I.sira + 1) % I.havuz.Length;
            k.pitch = perde * Random.Range(0.96f, 1.04f);
            k.PlayOneShot(I.Kliplar[i], I.EfektSesi * (i < Seviye.Length ? Seviye[i] : 1f));
        }

        /// <summary>Sunucudan çağrılır: iki oyuncu da duyar.</summary>
        public static void Herkese(Ses s)
        {
            var od = OyunDurumu.I;
            if (od != null && od.IsSpawned && od.IsServer) od.SesRpc((byte)s);
        }
    }
}
