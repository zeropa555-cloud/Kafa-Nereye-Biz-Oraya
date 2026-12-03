// ============================================================================
// Kafa Nereye Biz Oraya · MuzikKutusuAlani.cs
// Mekanik: Müzik kutusu (#34): BEDEN odadaki müzik kutusunun kolunu çevirdikçe (sol tık basılı)
//          melodi çalar ve KAFA'nın sayfasındaki nota platformları ritimle iner kalkar; bırakınca
//          hepsi olduğu yerde durur.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Müzik kutusu (#34): BEDEN odadaki müzik kutusunun kolunu çevirdikçe (sol tık basılı) melodi çalar ve KAFA'nın sayfasındaki nota platformları ritimle iner kalkar; bırakınca hepsi olduğu yerde durur.
// Music box (#34): while BEDEN turns the room music box's crank (hold left click) a tune plays and the note platforms on KAFA's page rise and fall in rhythm; let go and everything freezes in place.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class MuzikKutusuAlani : MonoBehaviour
    {
        [System.Serializable]
        public class Nota
        {
            public Rigidbody2D Rb;                 // Kinematik nota platformu (üstü yürünür) — Kinematic note platform (walkable top)
            public float TabanY;                   // En alçak üst yüzey — Lowest top surface
            public float Genlik;                   // İnip kalkma yüksekliği — Rise and fall height
            public float Faz0;                     // Başlangıç evresi (radyan) — Starting phase (radians)
            [System.NonSerialized] public GolgePlatform Gp;
            [System.NonSerialized] public float Y;
        }

        public Bolum Bolum;
        public Nota[] Notalar = new Nota[0];
        public float Tur = 4f;                     // Bir tam melodi (saniye) — One full tune (seconds)
        public float Menzil = 3.5f;                // BEDEN bundan uzaklaşırsa kol bırakılır — Crank is released past this distance
        [Header("Oda (3D)")]
        public Transform Silindir;                 // Pimli silindir — Pinned cylinder
        public Transform Kol;                      // Çevirme kolu — Crank handle
        public Transform Merkez;                   // Kutunun ortası (uzaklık için) — Box center (for distance)

        static readonly List<MuzikKutusuAlani> hepsi = new List<MuzikKutusuAlani>();
        static AudioClip melodi;
        float faz;                                 // Görünen evre — Displayed phase
        bool oncekiCaliyor, hazir;
        AudioSource ses;

        public static MuzikKutusuAlani Bul(Bolum b) => b != null && b.GetComponent<MuzikKutusuAlani>() is MuzikKutusuAlani a && a.enabled ? a : null;   // Atölyede kullanılmayan parça kapalı durur — unused workshop parts stay disabled

        public bool Caliyor => Bolum != null && Bolum.IsSpawned && Bolum.MuzikCevriliyor.Value;
        float AgFaz => Bolum != null && Bolum.IsSpawned ? Bolum.MuzikFaz.Value : 0f;
        float Omega => 2f * Mathf.PI / Mathf.Max(0.5f, Tur);
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            foreach (var n in Notalar)
            {
                if (n == null || n.Rb == null) continue;
                n.Gp = n.Rb.GetComponent<GolgePlatform>();
                n.Y = n.Rb.position.y;
            }
            ses = gameObject.AddComponent<AudioSource>();
            ses.clip = Melodi(Tur); ses.loop = true; ses.playOnAwake = false; ses.volume = 0f;
            hazir = true;
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN kola bastı (sunucu). Tek basış modunda ikinci basış durdurur — BEDEN pressed the crank (server); in one-press mode a second press stops it</summary>
        public void Basla(bool tekBasis)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            if (tekBasis && Bolum.MuzikCevriliyor.Value) { Bolum.MuzikCevriliyor.Value = false; return; }
            Bolum.MuzikCevriliyor.Value = true;
        }

        public void Birak()
        {
            if (Bolum != null && Bolum.IsServer && Bolum.MuzikCevriliyor.Value) Bolum.MuzikCevriliyor.Value = false;
        }

        /// <summary>BEDEN sol tuşu bıraktı: çevrilen bütün kutular durur — BEDEN released the button: every cranked box stops</summary>
        public static void HepsiniBirak()
        {
            foreach (var m in hepsi) if (m != null) m.Birak();
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın kutu (bileşen bulunamasa da çalışır) — Fallback: box horizontally near the chest point</summary>
        public static MuzikKutusuAlani Yakindaki(Vector3 goz, float menzil)
        {
            MuzikKutusuAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var m in hepsi)
            {
                if (m == null || m.Merkez == null || !m.isActiveAndEnabled) continue;
                Vector3 f = m.Merkez.position - goz; f.y = 0f;
                float d = f.magnitude - 1.6f;                    // Kutunun yarı genişliği kadar pay — Allow for half the box width
                if (d <= menzil && d < enYakin) { enYakin = d; en = m; }
            }
            return en;
        }

        void FixedUpdate()
        {
            if (!hazir || Bolum == null || !Bolum.IsSpawned) return;
            float dt = Time.fixedDeltaTime;

            if (Sunucu.Mi)
            {
                bool c = Bolum.MuzikCevriliyor.Value;
                // BEDEN uzaklaşınca ya da bölüm dışında kol bırakılır — Crank is released when BEDEN walks away or outside play
                if (c && (!Aktif || BedenUzak())) { Bolum.MuzikCevriliyor.Value = false; c = false; }
                if (c) Bolum.MuzikFaz.Value += Omega * dt;
                faz = Bolum.MuzikFaz.Value;                      // Sunucu tam değeri kullanır — Server uses the exact value
            }
            else
            {
                float h = AgFaz;
                faz = Mathf.Abs(h - faz) > Mathf.PI ? h : Mathf.Lerp(faz, h, 1f - Mathf.Exp(-15f * dt));
            }

            // Notalar evreye göre iner kalkar; hız GolgePlatform'a yazılır ki üstündeki KAFA taşınsın — Notes follow the phase; speed goes to GolgePlatform so KAFA rides along
            foreach (var n in Notalar)
            {
                if (n == null || n.Rb == null) continue;
                float y = Yukseklik(n, faz);
                bool sicrama = Mathf.Abs(y - n.Y) > 1.5f;        // Bölüm baştan alındı — Level restarted
                if (n.Gp != null) n.Gp.Hiz = sicrama ? Vector2.zero : new Vector2(0f, (y - n.Y) / dt);
                n.Y = y;
                var p = new Vector2(n.Rb.position.x, y);
                if (sicrama) { n.Rb.position = p; n.Rb.transform.position = p; }
                else n.Rb.MovePosition(p);
            }
        }

        static float Yukseklik(Nota n, float f) => n.TabanY + n.Genlik * (0.5f - 0.5f * Mathf.Cos(f + n.Faz0));

        bool BedenUzak()
        {
            var gk = GovdeKontrol.I;
            if (gk == null || gk.Cc == null || Merkez == null) return false;
            Vector3 f = Merkez.position - gk.Cc.transform.position; f.y = 0f;
            return f.magnitude - 1.6f > Menzil;
        }

        // ---------------- Görüntü ve ses — Visuals and sound ----------------

        void Update()
        {
            if (!hazir) return;
            bool c = Caliyor && Aktif;
            // Silindir ve kol evreyle döner (silindir yavaş, kol bir turda bir kez) — Cylinder and crank turn with the phase
            if (Silindir) Silindir.localRotation = Quaternion.Euler(-faz * Mathf.Rad2Deg * 0.25f, 0f, 0f);
            if (Kol) Kol.localRotation = Quaternion.Euler(-faz * Mathf.Rad2Deg, 0f, 0f);

            if (ses)
            {
                float hedef = c && !Intro.Aktif ? 0.55f * (SesYonetici.I != null ? SesYonetici.I.EfektSesi : 0.8f) : 0f;
                if (c)
                {
                    if (!ses.isPlaying) { ses.time = Mathf.Repeat(faz / Omega, ses.clip.length - 0.01f); ses.Play(); }
                    ses.volume = hedef;
                }
                else if (ses.isPlaying) ses.Pause(); // Melodi notanın ortasında durur — The tune stops mid-note
            }

            if (c != oncekiCaliyor && Aktif)
                SesIsareti.Goster(c ? "Müzik kutusu çalıyor" : "Müzik durdu", new Color32(232, 180, 90, 255));
            oncekiCaliyor = c;
        }

        /// <summary>Kendi bestemiz: pentatonik, kutu tınısında bir melodi (bir tur = Tur saniye) — Our own tune: pentatonic, music-box timbre</summary>
        static AudioClip Melodi(float sure)
        {
            if (melodi != null) return melodi;
            const int hz = 44100;
            // Yarım ton olarak C5'e göre — Semitones from C5
            int[] notalar = { 4, 7, 9, 7, 4, 2, 0, 2, 4, 7, 12, 9, 7, 4, 2, 7 };
            int n = Mathf.RoundToInt(sure * hz);
            var veri = new float[n];
            float adim = sure / notalar.Length;
            for (int i = 0; i < notalar.Length; i++)
            {
                float f = 523.25f * Mathf.Pow(2f, notalar[i] / 12f);
                int bas = Mathf.RoundToInt(i * adim * hz);
                int uzun = Mathf.Min(n - bas, Mathf.RoundToInt(adim * 2.2f * hz)); // Nota biraz taşar, çınlar — Note rings over a bit
                for (int k = 0; k < uzun; k++)
                {
                    float t = k / (float)hz;
                    float zarf = Mathf.Exp(-t * 6f) * Mathf.Min(1f, t * 400f);
                    float s = Mathf.Sin(2f * Mathf.PI * f * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * f * 2f * t) * Mathf.Exp(-t * 10f)
                              + 0.12f * Mathf.Sin(2f * Mathf.PI * f * 4.2f * t) * Mathf.Exp(-t * 18f);
                    veri[(bas + k) % n] += s * zarf * 0.22f;
                }
            }
            melodi = AudioClip.Create("MuzikKutusu_Melodi", n, 1, hz, false);
            melodi.SetData(veri, 0);
            return melodi;
        }

        public string DurumYazisi()
        {
            if (Caliyor) return "<color=#E8B45A>Kol dönüyor: notalar iniyor kalkıyor</color>  ·  bırak: durur";
            return Erisim.TekBasisFirlat ? "Müzik kutusu  ·  sol tık: çevirmeye başla" : "Müzik kutusu  ·  sol tık basılı tut: kolu çevir";
        }

        public string KafaYazisi()
        {
            return Caliyor ? "Müzik çalıyor: notalar hareket ediyor" : "Müzik durdu: notalar yerinde duruyor";
        }
    }
}
