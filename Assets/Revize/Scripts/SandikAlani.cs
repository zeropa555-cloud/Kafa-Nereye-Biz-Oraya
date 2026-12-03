// ============================================================================
// Kafa Nereye Biz Oraya · SandikAlani.cs
// Mekanik: Eski sandık (#47, Çatı Katı 2. bölüm): BEDEN odadaki sandığın kapağını açar, içinden bir
//          eşya seçip sayfaya atar.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Eski sandık (#47, Çatı Katı 2. bölüm): BEDEN odadaki sandığın kapağını açar, içinden bir eşya seçip sayfaya atar.
// Sandıkta üç eşya var: karton kutu (basamak), bavul (boşluğa köprü), kitap yığını (yüksek basamak). Sayfada aynı anda tek eşya durur:
// yenisi atılınca eskisi sandığa geri döner. KAFA hangisine sıra geldiğini söyler; erken atılan eşya ayağının altından çekilir.
// Old chest (#47, Attic level 2): BEDEN opens the room chest's lid and throws one item from it onto the page.
// The chest holds three items: a cardboard box (step), a suitcase (bridge over the gap), a pile of books (tall step). Only one item stays on the page:
// throwing a new one sends the old one back into the chest. KAFA says which one is next; thrown too early, it vanishes from under KAFA's feet.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class SandikAlani : MonoBehaviour
    {
        public const int Yok = -1;
        public static readonly string[] EsyaAdlari = { "Kutu", "Bavul", "Kitaplar" };

        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public Rigidbody2D[] SayfaEsyalari;        // Kinematik; sırası EsyaAdlari ile aynı — Kinematic; same order as EsyaAdlari
        public Vector2[] Yerler;                   // Her eşyanın sayfada durduğu yer — Where each item rests on the page
        public float DusmeYuksekligi = 6f;         // Eşya bu kadar yukarıdan düşer — Items fall from this high
        public float DusmeSuresi = 0.55f;
        [Header("Oda (3D)")]
        public Transform Kapak;                    // Menteşesinden açılan kapak — Lid turning on its hinge
        public float KapakAciAcik = 105f;
        public Transform[] OdaEsyalari;            // Sandığın içindeki eşyalar (sayfadayken gizlenir) — Items inside the chest (hidden while on the page)
        public Transform Merkez;
        public float Menzil = 3.5f;

        static readonly List<SandikAlani> hepsi = new List<SandikAlani>();
        float kapakGorunen;
        float[] dusmeBasi;                          // Eşyanın düşmeye başladığı an (-1: sandıkta) — When each item started falling (-1: in the chest)
        int oncekiEsya = int.MinValue;
        Quaternion kapakTaban;
        Vector3[] odaTaban;

        public static SandikAlani Bul(Bolum b) => b != null ? b.GetComponent<SandikAlani>() : null;

        public bool Acik => Bolum != null && Bolum.IsSpawned && Bolum.SandikAcik.Value;
        public int Esya => Bolum != null && Bolum.IsSpawned ? Bolum.SandikEsya.Value : Yok;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            if (Kapak) kapakTaban = Kapak.localRotation;
            int n = SayfaEsyalari != null ? SayfaEsyalari.Length : 0;
            dusmeBasi = new float[n];
            for (int i = 0; i < n; i++) { dusmeBasi[i] = -1f; Goster(i, false); }
            odaTaban = new Vector3[OdaEsyalari != null ? OdaEsyalari.Length : 0];
            for (int i = 0; i < odaTaban.Length; i++) if (OdaEsyalari[i]) odaTaban[i] = OdaEsyalari[i].localPosition;
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN tıkladı: tur Yok ise kapak, değilse o eşya — BEDEN clicked: the lid if tur is Yok, else that item</summary>
        public void Tikla(int tur)
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif) return;
            if (tur == Yok || !Bolum.SandikAcik.Value)
            {
                bool ac = !Bolum.SandikAcik.Value;
                Bolum.SandikAcik.Value = ac;
                if (!ac) Bolum.SandikEsya.Value = Yok;      // Kapak kapanınca sayfadaki eşya da döner — Closing the lid brings the item back too
                return;
            }
            // Aynı eşyaya yeniden tıklamak onu geri çağırır — Clicking the same item again calls it back
            Bolum.SandikEsya.Value = Bolum.SandikEsya.Value == tur ? Yok : tur;
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakınsa sandık; kapalıysa kapak, açıksa bakılan eşya — Fallback: chest near the chest point</summary>
        public static SandikAlani Yakindaki(Vector3 goz, Vector3 bakis, float menzil, out int tur)
        {
            tur = Yok;
            SandikAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var s in hepsi)
            {
                if (s == null || s.Merkez == null || !s.isActiveAndEnabled) continue;
                Vector3 f = s.Merkez.position - goz; f.y = 0f;
                float d = f.magnitude - 0.9f;
                if (d <= menzil && d < enYakin) { enYakin = d; en = s; }
            }
            if (en == null || !en.Acik || en.OdaEsyalari == null) return en;
            // Açıksa bakışa en yakın eşya — If open, the item closest to the look direction
            float enIyi = 0.9f;
            for (int i = 0; i < en.OdaEsyalari.Length; i++)
            {
                if (en.OdaEsyalari[i] == null || en.Esya == i) continue;
                Vector3 y = (en.OdaEsyalari[i].position - goz).normalized;
                float c = Vector3.Dot(y, bakis.normalized);
                if (c > enIyi) { enIyi = c; tur = i; }
            }
            return en;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned || SayfaEsyalari == null) return;
            // Eşyalar herkeste aynı zamanlamayla düşer; KAFA'yı sunucu yürütür — Items fall with the same timing everywhere; the server runs KAFA
            int e = Esya;
            if (e != oncekiEsya)
            {
                for (int i = 0; i < SayfaEsyalari.Length; i++)
                {
                    bool simdi = i == e;
                    if (simdi && dusmeBasi[i] < 0f) dusmeBasi[i] = Time.time;
                    if (!simdi) dusmeBasi[i] = -1f;
                    Goster(i, simdi);
                }
                if (oncekiEsya != int.MinValue && Aktif && e != Yok) SesYonetici.Cal(Ses.Firlat, 0.8f);
                oncekiEsya = e;
            }
            for (int i = 0; i < SayfaEsyalari.Length; i++)
            {
                var rb = SayfaEsyalari[i];
                if (rb == null || dusmeBasi[i] < 0f) continue;
                float t = Mathf.Clamp01((Time.time - dusmeBasi[i]) / DusmeSuresi);
                float y = Yerler[i].y + DusmeYuksekligi * (1f - t * t);    // Hızlanarak düşer — Falls accelerating
                var gp = rb.GetComponent<GolgePlatform>();
                if (gp) gp.Hiz = t < 1f ? new Vector2(0f, (y - rb.position.y) / Time.fixedDeltaTime) : Vector2.zero;
                rb.MovePosition(new Vector2(Yerler[i].x, y));
            }
        }

        void Goster(int i, bool goster)
        {
            var rb = SayfaEsyalari[i];
            if (rb == null) return;
            foreach (var c in rb.GetComponentsInChildren<Collider2D>(true)) c.enabled = goster;
            foreach (var r in rb.GetComponentsInChildren<Renderer>(true)) r.enabled = goster;
            if (!goster) rb.position = new Vector2(Yerler[i].x, Yerler[i].y + DusmeYuksekligi);
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            float dt = Time.deltaTime;
            kapakGorunen = Mathf.MoveTowards(kapakGorunen, Acik ? 1f : 0f, dt * 2.5f);
            float k = 1f - (1f - kapakGorunen) * (1f - kapakGorunen);
            if (Kapak) Kapak.localRotation = kapakTaban * Quaternion.Euler(-KapakAciAcik * k, 0f, 0f);
            // Sayfadaki eşya sandıkta görünmez; kapak kapalıyken hepsi içeride — The item on the page isn't in the chest
            if (OdaEsyalari != null)
                for (int i = 0; i < OdaEsyalari.Length; i++)
                {
                    var o = OdaEsyalari[i];
                    if (o == null) continue;
                    bool disarida = Esya == i;
                    if (o.gameObject.activeSelf == disarida) o.gameObject.SetActive(!disarida);
                    // Kapak açıkken eşyalar biraz yükselir (seçilebilsin) — With the lid open, items rise a little (to be picked)
                    o.localPosition = odaTaban[i] + Vector3.up * (0.25f * k);
                }
        }

        public string DurumYazisi()
        {
            if (!Acik) return "Sandık kapalı  ·  sol tık: kapağı aç";
            string s = Esya == Yok ? "Sayfada eşya yok" : "Sayfada: <color=#FFD54A>" + EsyaAdlari[Esya] + "</color>";
            return s + "  ·  eşyaya sol tık: sayfaya at  ·  kapağa sol tık: kapat";
        }

        public string KafaYazisi()
        {
            return Esya == Yok ? "Sayfada eşya yok  ·  BEDEN'e hangisini istediğini söyle" : "Sayfada: <color=#FFD54A>" + EsyaAdlari[Esya] + "</color>  ·  yenisi gelince bu kaybolur";
        }
    }
}
