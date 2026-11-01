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

        AudioSource muzikKaynak;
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
            if (kb != null && kb.mKey.wasPressedThisFrame) muzikKaynak.mute = !muzikKaynak.mute;
            // Tanıtım (intro) oynarken oyunun müziği susar, bitince yavaşça geri gelir
            float hedef = Intro.Aktif ? 0f : MuzikSesi;
            muzikKaynak.volume = Mathf.MoveTowards(muzikKaynak.volume, hedef, Time.unscaledDeltaTime * (Intro.Aktif ? 4f : 0.5f));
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
