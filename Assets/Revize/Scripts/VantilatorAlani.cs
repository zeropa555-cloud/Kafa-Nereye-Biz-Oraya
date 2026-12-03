// ============================================================================
// Kafa Nereye Biz Oraya · VantilatorAlani.cs
// Mekanik: Vantilatör (#33): BEDEN odadaki vantilatörü açıp yönünü değiştirir; KAFA'nın
//          sayfasındaki yelkenli arabalar rüzgârla rayda gider, havadaki KAFA da rüzgârla savrulur.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Vantilatör (#33): BEDEN odadaki vantilatörü açıp yönünü değiştirir; KAFA'nın sayfasındaki yelkenli arabalar rüzgârla rayda gider, havadaki KAFA da rüzgârla savrulur.
// Fan (#33): BEDEN switches the room fan on and turns it; the sail carts on KAFA's page ride their rails with the wind, and airborne KAFA drifts with it too.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class VantilatorAlani : MonoBehaviour
    {
        [System.Serializable]
        public class Araba
        {
            public Rigidbody2D Rb;                 // Kinematik araba gövdesi (üstü yürünür) — Kinematic cart body (walkable top)
            public float XMin, XMax;               // Rayın iki ucu (araba merkezi) — Rail ends (cart center)
            public float Y;                        // Araba merkezinin y'si — Cart center y
            [System.NonSerialized] public GolgePlatform Gp;
            [System.NonSerialized] public float X;
        }

        public Bolum Bolum;
        public Araba[] Arabalar = new Araba[0];
        public float ArabaHizi = 3f;               // m/sn — cart speed
        [Header("Havadaki KAFA (2D)")]
        public float Itis = 4.5f;                  // Havadaki KAFA'ya yatay rüzgâr hızı — Horizontal wind speed on airborne KAFA
        public float BolgeX0, BolgeX1;             // Rüzgârın estiği sayfa aralığı — Page range the wind covers
        public Transform Cizgiler;                 // Rüzgâr çizgileri (çocuklar kayar) — Wind streaks (children slide)
        [Header("Oda (3D)")]
        public Transform Kafa;                     // Dönen vantilatör kafası — Turning fan head
        public Transform Pervane;                  // Dönen pervane — Spinning rotor
        public float KapaliYaw = 180f;             // Kapalıyken kameraya bakar — Faces the camera when off
        public float DonmeHizi = 140f;             // Kafa dönüşü (derece/sn) — Head turn speed
        public Transform[] Tuslar = new Transform[0];   // Ayaktaki tuşlar; seçili olan içeri basılı durur — base buttons; the selected one stays pressed in
        public int[] TusYonleri = new int[0];
        public float TusBasma = 0.07f;                   // Basılı tuşun inme payı (m) — press depth (m)
        Vector3[] tusTaban;

        static readonly List<VantilatorAlani> hepsi = new List<VantilatorAlani>();
        float pervaneHiz, kafaYaw;
        int oncekiYon;
        bool hazir;
        AudioSource ugultu;

        public static VantilatorAlani Bul(Bolum b) => b != null ? b.GetComponent<VantilatorAlani>() : null;

        public int Yon => Bolum != null && Bolum.IsSpawned ? Bolum.Ruzgar.Value : 0;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            foreach (var a in Arabalar)
            {
                if (a == null || a.Rb == null) continue;
                a.Gp = a.Rb.GetComponent<GolgePlatform>();
                a.X = a.Rb.position.x;
            }
            kafaYaw = KapaliYaw;
            tusTaban = new Vector3[Tuslar.Length];
            for (int i = 0; i < Tuslar.Length; i++) if (Tuslar[i] != null) tusTaban[i] = Tuslar[i].localPosition;
            ugultu = gameObject.AddComponent<AudioSource>();
            ugultu.clip = SuSesi.Gider; ugultu.loop = true; ugultu.playOnAwake = false; ugultu.volume = 0f; ugultu.pitch = 0.55f;
            hazir = true;
        }

        /// <summary>BEDEN vantilatöre tıkladı (sunucu): kapalı → sağa → sola → kapalı — BEDEN clicked the fan (server): off → right → left → off</summary>
        public void Tikla()
        {
            if (Bolum == null || !Bolum.IsServer) return;
            int r = Bolum.Ruzgar.Value;
            Bolum.Ruzgar.Value = r == 0 ? 1 : r == 1 ? -1 : 0;
        }

        /// <summary>Ayaktaki tuş (sunucu): -1 sola, 0 kapalı, 1 sağa — Base button (server): -1 left, 0 off, 1 right</summary>
        public void Sec(int yon)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            Bolum.Ruzgar.Value = Mathf.Clamp(yon, -1, 1);
        }

        float Hedef(int i) => i == 0 ? Bolum.Yelken.Value.x : Bolum.Yelken.Value.y;

        void FixedUpdate()
        {
            if (!hazir || Bolum == null || !Bolum.IsSpawned) return;
            float dt = Time.fixedDeltaTime;
            int yon = Yon;

            // Sunucu arabaları rüzgâr yönüne sürer — Server drives the carts downwind
            if (Sunucu.Mi && Aktif && yon != 0)
            {
                Vector2 y = Bolum.Yelken.Value;
                for (int i = 0; i < Arabalar.Length && i < 2; i++)
                {
                    var a = Arabalar[i];
                    if (a == null) continue;
                    float x = i == 0 ? y.x : y.y;
                    x = Mathf.MoveTowards(x, yon > 0 ? a.XMax : a.XMin, ArabaHizi * dt);
                    if (i == 0) y.x = x; else y.y = x;
                }
                if (y != Bolum.Yelken.Value) Bolum.Yelken.Value = y;
            }

            // Herkes arabayı ağ değerine taşır; hız GolgePlatform'a yazılır ki üstündeki KAFA taşınsın — Everyone moves the cart to the synced value; speed goes to GolgePlatform so KAFA rides along
            for (int i = 0; i < Arabalar.Length && i < 2; i++)
            {
                var a = Arabalar[i];
                if (a == null || a.Rb == null) continue;
                float hedef = Hedef(i);
                bool sicrama = Mathf.Abs(hedef - a.X) > 2.5f;          // Bölüm baştan alındı — Level restarted
                float yeni = sicrama ? hedef : Mathf.MoveTowards(a.X, hedef, ArabaHizi * 1.5f * dt);
                if (a.Gp != null) a.Gp.Hiz = sicrama ? Vector2.zero : new Vector2((yeni - a.X) / dt, 0f);
                a.X = yeni;
                var p = new Vector2(yeni, a.Y);
                if (sicrama) { a.Rb.position = p; a.Rb.transform.position = p; }
                else a.Rb.MovePosition(p);
            }
        }

        /// <summary>KAFA havadaysa ve rüzgâr bölgesindeyse yatay itiş (yoksa 0) — Horizontal push for airborne KAFA inside a wind zone (else 0)</summary>
        public static float RuzgarItisi(Vector2 p)
        {
            foreach (var v in hepsi)
            {
                if (v == null || !v.Aktif) continue;
                int y = v.Yon;
                if (y != 0 && p.x > v.BolgeX0 && p.x < v.BolgeX1) return y * v.Itis;
            }
            return 0f;
        }

        void Update()
        {
            if (!hazir) return;
            int yon = Aktif ? Yon : 0;
            float dt = Time.deltaTime;

            // Kafa rüzgâr yönüne döner, pervane hızlanır ya da yavaşlar — Head turns downwind, rotor spins up or down
            float hedefYaw = yon == 0 ? KapaliYaw : yon > 0 ? 90f : -90f;
            kafaYaw = Mathf.MoveTowardsAngle(kafaYaw, hedefYaw, DonmeHizi * dt);
            if (Kafa) Kafa.localRotation = Quaternion.Euler(0f, kafaYaw, 0f);
            pervaneHiz = Mathf.MoveTowards(pervaneHiz, yon != 0 ? 900f : 0f, 600f * dt);
            // Seçili tuş içeri iner, ötekiler kalkar — the selected button sinks, the others pop up
            for (int i = 0; i < Tuslar.Length && i < TusYonleri.Length; i++)
            {
                if (Tuslar[i] == null) continue;
                Vector3 h = tusTaban[i] + Vector3.down * (TusYonleri[i] == yon ? TusBasma : 0f);
                Tuslar[i].localPosition = Vector3.MoveTowards(Tuslar[i].localPosition, h, dt * 0.8f);
            }
            if (Pervane) Pervane.Rotate(0f, 0f, pervaneHiz * dt, Space.Self);
            if (ugultu)
            {
                float hedefSes = yon != 0 && !Intro.Aktif ? 0.2f * (SesYonetici.I != null ? SesYonetici.I.EfektSesi : 0.8f) : 0f;
                ugultu.volume = Mathf.MoveTowards(ugultu.volume, hedefSes, dt * 0.6f);
                if (ugultu.volume > 0.001f && !ugultu.isPlaying) ugultu.Play();
                else if (ugultu.volume <= 0.001f && ugultu.isPlaying) ugultu.Stop();
            }

            // Rüzgâr çizgileri sayfada esme yönünde kayar — Wind streaks slide downwind on the page
            if (Cizgiler)
            {
                bool gorunur = yon != 0;
                if (Cizgiler.gameObject.activeSelf != gorunur) Cizgiler.gameObject.SetActive(gorunur);
                if (gorunur)
                {
                    float gen = Mathf.Max(1f, BolgeX1 - BolgeX0);
                    for (int i = 0; i < Cizgiler.childCount; i++)
                    {
                        var c = Cizgiler.GetChild(i);
                        var p = c.position;
                        p.x += yon * (9f + (i % 3) * 2f) * dt;
                        if (p.x > BolgeX1) p.x -= gen; else if (p.x < BolgeX0) p.x += gen;
                        c.position = p;
                    }
                }
            }

            if (yon != oncekiYon && Aktif)
            {
                SesIsareti.Goster(yon == 0 ? "Rüzgâr durdu" : yon > 0 ? "Rüzgâr sağa esiyor" : "Rüzgâr sola esiyor", new Color32(110, 200, 180, 255));
                SesYonetici.Cal(Ses.Tik, 0.6f);
            }
            oncekiYon = yon;
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın vantilatör (bileşen bulunamasa da çalışır) — Fallback: fan horizontally near the chest point</summary>
        public static VantilatorAlani Yakindaki(Vector3 goz, float menzil)
        {
            VantilatorAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var v in hepsi)
            {
                if (v == null || v.Kafa == null || !v.isActiveAndEnabled) continue;
                Vector3 f = v.Kafa.position - goz; f.y = 0f;
                float d = f.magnitude - 1.3f;                    // Kafanın yarıçapı kadar pay — Allow for the head's radius
                if (d <= menzil && d < enYakin) { enYakin = d; en = v; }
            }
            return en;
        }

        public string DurumYazisi()
        {
            int y = Yon;
            if (y == 0) return "Vantilatör kapalı  ·  sol tık: aç";
            return (y > 0 ? "<color=#6EC8B4>Vantilatör sağa esiyor</color>" : "<color=#6EC8B4>Vantilatör sola esiyor</color>") + "  ·  sol tık: " + (y > 0 ? "sola çevir" : "kapat");
        }

        public string KafaYazisi()
        {
            int y = Yon;
            if (y == 0) return "Rüzgâr yok: arabalar duruyor";
            return y > 0 ? "Rüzgâr sağa: arabalar sağa gidiyor, havadayken sağa savrulursun"
                         : "Rüzgâr sola: arabalar sola gidiyor, havadayken sola savrulursun";
        }
    }
}
