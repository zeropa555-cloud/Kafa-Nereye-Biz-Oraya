// ============================================================================
// Kafa Nereye Biz Oraya · SesYonetici.cs
// Mekanik: Oyunun müziğini, bitiş şarkısını ve ses efektlerini çalar; sunucudaki olayları iki
//          oyuncuya da duyurur.
// Neden:   Müziği oyunun gerilimine göre katman katman değiştirmek ve sesleri iki oyuncuya senkron
//          duyurmak için.
// ============================================================================

// Oyunun müziğini, bitiş şarkısını ve ses efektlerini çalar; sunucudaki olayları iki oyuncuya da duyurur.
// Dinamik müzik (#49): bölüm oynanırken dört katman aynı anda döner ve iki oyuncunun ilerleyişine göre açılıp kısılır:
// taban hep çalar, ritim KAFA sayfada ilerledikçe, melodi BEDEN odada ilerledikçe gelir; düşünce ya da süre aşılınca gerilim katmanı girer.
// Plays the game's music, ending song and sound effects, and broadcasts server events to both players.
// Dynamic music (#49): during a level four layers loop together and fade with both players' progress:
// the base always plays, the rhythm comes in as KAFA advances on the page, the melody as BEDEN advances in the room; a fall or running over time brings in the tension layer.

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

        // Dinamik müzik (#49) — Dynamic music (#49)
        static readonly string[] KatmanAdlari = { "Dinamik_Taban", "Dinamik_Ritim", "Dinamik_Melodi", "Dinamik_Gerilim" };
        /// <summary>Oynarken (tuşlara basılırken) müzik bu oranda çalar; boşta tam açılır — While actively playing the music plays at this share; full when idle</summary>
        [Range(0, 1)] public float OynarkenOran = 0.55f;
        public float GerilimSuresi = 10f;           // Düştükten sonra gerilim bu kadar sürer — tension lasts this long after a fall
        AudioSource[] katmanlar;
        readonly float[] katmanSes = new float[4];
        int sonDusme = -1, sonBolum = -1;
        float gerilimZamani = -100f;
        Transform kafaBas, kafaSon, bedenBas, bedenSon;

        /// <summary>Katmanların o anki hedef seviyeleri (0-1; arayüz ya da hata ayıklama için) — Current layer levels</summary>
        public static float Katman(int i) => I != null && i >= 0 && i < 4 ? I.katmanSes[i] : 0f;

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
            // Dört katman aynı anda başlar: hepsi 20 sn, aynı tempoda, birlikte döner — four layers start together: all 20 s, same tempo, loop in sync
            katmanlar = new AudioSource[KatmanAdlari.Length];
            double bas = AudioSettings.dspTime + 0.3;
            for (int i = 0; i < katmanlar.Length; i++)
            {
                var k = gameObject.AddComponent<AudioSource>();
                k.clip = Resources.Load<AudioClip>(KatmanAdlari[i]);
                k.loop = true; k.playOnAwake = false; k.volume = 0f;
                if (k.clip != null) k.PlayScheduled(bas);
                katmanlar[i] = k;
            }
        }

        bool DinamikHazir => katmanlar != null && katmanlar[0] != null && katmanlar[0].clip != null;

        /// <summary>Bölüm değişince başlangıç ve çıkış noktalarını bulur — Finds the start and exit points when the level changes</summary>
        void BolumNoktalari(int no)
        {
            sonBolum = no;
            kafaBas = kafaSon = bedenBas = bedenSon = null;
            var b = Bolum.Get(no);
            if (b == null) return;
            kafaBas = b.Baslangic2D; bedenBas = b.Baslangic3D; bedenSon = b.Cikis3D;
            var c = b.GetComponentInChildren<BolumCikisi>(true);
            if (c != null) kafaSon = c.transform;
        }

        static float Ilerleme(Transform bas, Transform son, float x)
        {
            if (bas == null || son == null || Mathf.Abs(son.position.x - bas.position.x) < 1f) return 0f;
            return Mathf.InverseLerp(bas.position.x, son.position.x, x);
        }

        /// <summary>Katmanların hedef seviyeleri — Target levels of the layers</summary>
        void DinamikHedef(OyunDurumu od, float[] h)
        {
            int no = od.BolumNo.Value;
            if (no != sonBolum) { BolumNoktalari(no); sonDusme = od.Dusme.Value; gerilimZamani = -100f; }
            if (od.Dusme.Value > sonDusme) gerilimZamani = Time.unscaledTime;   // Düştünüz: gerilim — you fell: tension
            sonDusme = od.Dusme.Value;

            var gk = GovdeKontrol.I;
            float pK = gk != null && gk.Rb2 != null ? Ilerleme(kafaBas, kafaSon, gk.Rb2.position.x) : 0f;
            float pB = gk != null && gk.Cc != null ? Ilerleme(bedenBas, bedenSon, gk.Cc.transform.position.x) : 0f;
            var b = Bolum.Get(no);
            byte cikista = b != null && b.IsSpawned ? b.Cikista.Value : (byte)0;

            float gerilim = Time.unscaledTime - gerilimZamani < GerilimSuresi ? 1f : 0f;
            if (od.GecenSure > Ayar.Hedef(no)) gerilim = Mathf.Max(gerilim, 0.6f);   // Hedef süre geçti — past the target time

            h[0] = 1f;                                                               // Taban — base
            h[1] = Mathf.Lerp(0.3f, 1f, Mathf.SmoothStep(0f, 1f, pK / 0.6f));        // Ritim: KAFA ilerledikçe — rhythm: as KAFA advances
            h[2] = Mathf.SmoothStep(0f, 1f, (pB - 0.1f) / 0.5f);                     // Melodi: BEDEN ilerledikçe — melody: as BEDEN advances
            if (cikista != 0) { h[1] = 1f; h[2] = Mathf.Max(h[2], cikista == 3 ? 1f : 0.7f); gerilim = 0f; }   // Çıkışa varan: tam koro — at the exit: the full band
            h[2] *= 1f - 0.5f * gerilim;                                             // Gerilimde melodi geri çekilir — the melody steps back under tension
            h[3] = gerilim;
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
            // Bölüm oynanırken dinamik katmanlar çalar (eski şarkı susar); menü, lobi ve ara sahnede eski şarkı — dynamic layers in play (old song rests); old song in menus, lobby and cutscenes
            bool dinamik = oynuyor && !sus && DinamikHazir;
            float hedef = sus || dinlen || dinamik ? 0f : AraSahne.Konusuyor ? MuzikSesi * 0.4f : MuzikSesi;
            float hiz = sus ? 2f : dinlen ? 0.6f : oynuyor ? 0.12f : 0.5f; // Boştayken ~3 sn'de yavaşça gelir — Gentle ~3 s fade-in when idle
            muzikKaynak.volume = Mathf.MoveTowards(muzikKaynak.volume, hedef, Time.unscaledDeltaTime * hiz);

            if (katmanlar == null) return;
            if (dinamik) DinamikHedef(od, katmanSes);
            else for (int i = 0; i < katmanSes.Length; i++) katmanSes[i] = 0f;
            // Oynarken kısık (adım ve su sesleri duyulsun), boştayken tam — quieter while active (footsteps, water), full when idle
            float ana = MuzikSesi * (bosta ? 1f : OynarkenOran);
            for (int i = 0; i < katmanlar.Length; i++)
            {
                var k = katmanlar[i];
                if (k == null) continue;
                k.mute = muzikKaynak.mute;
                float katHiz = i == 3 ? 0.8f : 0.35f;                                  // Gerilim hızlı girer, ötekiler yavaşça — tension enters fast, the others slowly
                k.volume = Mathf.MoveTowards(k.volume, ana * katmanSes[i], Time.unscaledDeltaTime * katHiz);
            }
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
