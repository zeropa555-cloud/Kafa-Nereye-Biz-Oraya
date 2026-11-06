// Oyunun müziğini, bitiş şarkısını ve ses efektlerini çalar; sunucudaki olayları iki oyuncuya da duyurur.
// Plays the game's music, ending song and sound effects, and broadcasts server events to both players.

using UnityEngine;
using UnityEngine.InputSystem;

namespace KafaNereye
{
    /// <summary>Oyundaki ses efektleri; sıra Sesler klasöründeki dosya adlarıyla aynı — Order matches the file names in Sesler</summary>
    public enum Ses : byte
    {
        Zipla, Firlat, Tut, CamKirildi, Plaka, HedefVuruldu, KapiAcildi, Dustu, Boyut, Ping, BolumBitti, Tik
    }

    public class SesYonetici : MonoBehaviour
    {
        public static SesYonetici I { get; private set; }

        public AudioClip[] Kliplar;
        public AudioClip Muzik;
        [Range(0, 1)] public float MuzikSesi = 0.35f;
        [Range(0, 1)] public float EfektSesi = 0.85f;

        // Efekt başına ses seviyesi, Ses enum sırasıyla — Per-effect volume, in Ses enum order
        static readonly float[] Seviye = { 0.7f, 0.8f, 0.8f, 1f, 0.9f, 0.9f, 0.9f, 0.8f, 0.5f, 0.8f, 0.9f, 0.45f };

        AudioSource muzikKaynak, bitisKaynak;
        AudioClip bitisMuzigi;
        bool bitisCaldi;
        AudioSource[] havuz;
        int sira;
        /// <summary>Oyunda bu kadar saniye hiçbir şeye basılmazsa müzik açılır — In play, music fades in after this many idle seconds</summary>
        public float BostaSure = 7f;
        float sonGirdi = -100f;

        void Awake()
        {
            I = this;
            MuzikSesi = Ayarlar.Muzik;
            EfektSesi = Ayarlar.Efekt;
            muzikKaynak = gameObject.AddComponent<AudioSource>();
            muzikKaynak.loop = true;
            muzikKaynak.playOnAwake = false;
            muzikKaynak.volume = 0f; // Sessiz başla, intro bitince yavaşça açılır — Start muted, fade in after the intro

            // Bitiş şarkısı (Resources/Bitis_Muzik.wav): oyun sonu sinematiğinde çalar — Ending song for the finale cinematic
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
            // M: müziği aç/kapat (mikrofon T tuşunda) — M toggles music (mic is on T)
            if (kb != null && kb.mKey.wasPressedThisFrame) muzikKaynak.mute = !muzikKaynak.mute;

            var od = OyunDurumu.I;
            bool oyunSonu = od != null && od.IsSpawned && od.Faz == Asama.OyunSonu;
            if (Bitis.Aktif && !bitisCaldi && bitisMuzigi != null)
            {
                bitisCaldi = true;
                bitisKaynak.clip = bitisMuzigi;
                bitisKaynak.time = Mathf.Clamp(Bitis.Gecen, 0f, bitisMuzigi.length - 0.1f); // Geç girene de aynı yerden çalar — Late joiners hear it from the same point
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

            // Intro ve bitiş şarkısında oyun müziği susar, ara sahnede konuşurken kısılır — Music mutes for intro/ending, ducks in cutscene dialogue
            bool sus = Intro.Aktif || bitisKaynak.isPlaying;
            // Oynarken oyun sesleri (adım, su...) duyulsun: müzik susar, bir süre hiçbir şeye basılmazsa yavaşça açılır.
            // Menü, lobi ve ara sahnede eskisi gibi çalar. — While playing, game sounds lead: music rests and fades in after idling; menus/lobby/cutscenes unchanged.
            if (GirdiVar()) sonGirdi = Time.unscaledTime;
            bool oynuyor = od != null && od.IsSpawned && od.Faz == Asama.Oyun && !AraSahne.Aktif && !od.AraSahnede;
            bool bosta = Time.unscaledTime - sonGirdi > BostaSure;
            bool dinlen = oynuyor && !bosta && !sus;
            float hedef = sus || dinlen ? 0f : AraSahne.Konusuyor ? MuzikSesi * 0.4f : MuzikSesi;
            float hiz = sus ? 2f : dinlen ? 0.6f : oynuyor ? 0.12f : 0.5f; // Boştayken ~3 sn'de yavaşça gelir — Gentle ~3 s fade-in when idle
            muzikKaynak.volume = Mathf.MoveTowards(muzikKaynak.volume, hedef, Time.unscaledDeltaTime * hiz);
        }

        public static bool MuzikKapali => I != null && I.muzikKaynak.mute;

        /// <summary>Bu karede oyuncu bir şeye bastı ya da fareyi oynattı mı? — Did the player press anything or move the mouse this frame?</summary>
        static bool GirdiVar()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.anyKey.isPressed) return true;
            var m = Mouse.current;
            if (m != null && (m.leftButton.isPressed || m.rightButton.isPressed || m.delta.ReadValue().sqrMagnitude > 4f)) return true;
            var gp = Gamepad.current;
            if (gp != null && (gp.leftStick.ReadValue().sqrMagnitude > 0.04f || gp.rightStick.ReadValue().sqrMagnitude > 0.04f
                || gp.buttonSouth.isPressed || gp.buttonEast.isPressed || gp.buttonWest.isPressed || gp.buttonNorth.isPressed
                || gp.leftTrigger.isPressed || gp.rightTrigger.isPressed || gp.leftShoulder.isPressed || gp.rightShoulder.isPressed)) return true;
            return false;
        }

        /// <summary>Sadece bu bilgisayarda çalar — Plays on this machine only</summary>
        public static void Cal(Ses s, float perde = 1f)
        {
            if (I == null || Intro.Aktif) return;
            int i = (int)s;
            if (I.Kliplar == null || i >= I.Kliplar.Length || I.Kliplar[i] == null) return;
            var k = I.havuz[I.sira];
            I.sira = (I.sira + 1) % I.havuz.Length;
            k.pitch = perde * Random.Range(0.96f, 1.04f);
            k.PlayOneShot(I.Kliplar[i], I.EfektSesi * (i < Seviye.Length ? Seviye[i] : 1f));
            SesIsareti.SesCaldi(s); // Erişim+: duymayan için yazı — Access+: caption for players who can't hear
        }

        /// <summary>Sunucudan çağrılır: iki oyuncu da duyar — Call on the server; both players hear it</summary>
        public static void Herkese(Ses s)
        {
            var od = OyunDurumu.I;
            if (od != null && od.IsSpawned && od.IsServer) od.SesRpc((byte)s);
        }
    }
}
