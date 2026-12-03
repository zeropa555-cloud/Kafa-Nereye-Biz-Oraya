// ============================================================================
// Kafa Nereye Biz Oraya · DominoAlani.cs
// Mekanik: Domino (#38): BEDEN odadaki domino dizisini iter; devrilen her taş KAFA'nın sayfasında
//          bir köprü parçası açar. Az sonra taşlar baştan kalkmaya başlar ve köprü arkadan
//          kaybolur: KAFA doğru anda geçmeli.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Domino (#38): BEDEN odadaki domino dizisini iter; devrilen her taş KAFA'nın sayfasında bir köprü parçası açar. Az sonra taşlar baştan kalkmaya başlar ve köprü arkadan kaybolur: KAFA doğru anda geçmeli.
// Dizideki bir taş yere düşmüş: BEDEN önce onu yerine dikmezse zincir orada durur.
// Domino (#38): BEDEN pushes the room's domino row; each falling tile opens a bridge piece on KAFA's page. Soon the tiles stand back up from the start and the bridge vanishes behind: KAFA must cross in time.
// One tile has fallen off the row: unless BEDEN stands it back first, the chain stops there.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class DominoAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Oda (3D)")]
        public Transform[] Taslar = new Transform[0];     // Sırayla dizideki taşlar — Tiles in row order
        public int EksikSira = 5;                          // Yere düşmüş taşın sırası — Index of the fallen-off tile
        public Vector3 EksikYerdeKonum;                    // Düşmüş taşın yerdeki yerel konumu — Its local position on the floor
        public Vector3 EksikYerdeAci = new Vector3(90f, 0f, 20f);
        public float DevrilmeAcisi = -72f;                 // Z ekseninde (+X yönüne devrilir) — Around Z (falls toward +X)
        public Transform Merkez;
        [Header("Sayfa (2D)")]
        public Collider2D[] Parcalar = new Collider2D[0];  // Köprü parçaları (taş sırasıyla) — Bridge pieces (same order as tiles)
        public Transform[] ParcaGorselleri = new Transform[0];
        [Header("Zaman")]
        public float Aralik = 0.45f;                       // İki taşın devrilmesi arası — Delay between tiles
        public float Bekleme = 4.5f;                       // Hepsi devrildikten sonra kalkmaya başlama — Wait before standing back up

        static readonly List<DominoAlani> hepsi = new List<DominoAlani>();
        Vector3[] tabanKonum;
        Quaternion[] tabanAci;
        float[] aci;
        float[] parcaBoy;
        float zamanlayici;
        int oncekiDevrik = -1;
        bool oncekiDizili;

        public static DominoAlani Bul(Bolum b) => b != null ? b.GetComponent<DominoAlani>() : null;

        int Devrik => Bolum != null && Bolum.IsSpawned ? Bolum.DominoDevrik.Value : 0;
        int Kalkan => Bolum != null && Bolum.IsSpawned ? Bolum.DominoKalkan.Value : 0;
        public bool Dizili => Bolum != null && Bolum.IsSpawned && Bolum.DominoDizili.Value;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            int n = Taslar.Length;
            tabanKonum = new Vector3[n]; tabanAci = new Quaternion[n]; aci = new float[n];
            for (int i = 0; i < n; i++) if (Taslar[i]) { tabanKonum[i] = Taslar[i].localPosition; tabanAci[i] = Taslar[i].localRotation; }
            parcaBoy = new float[ParcaGorselleri.Length];
            for (int i = 0; i < ParcaGorselleri.Length; i++) parcaBoy[i] = 0f;
            Uygula(true);
        }

        /// <summary>Taş i şu an devrik mi (köprü parçası açık mı) — Is tile i down (bridge piece open)</summary>
        bool Acik(int i) => i < Devrik && i >= Kalkan;

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN bir taşa tıkladı: düşmüş taşsa yerine diker, değilse zinciri başlatır — BEDEN clicked a tile: stand the fallen one up, else start the chain</summary>
        public void Tikla(int sira)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            if (sira == EksikSira && !Bolum.DominoDizili.Value) { Bolum.DominoDizili.Value = true; return; }
            if (Bolum.DominoDevrik.Value > 0) return;             // Zincir sürüyor — Chain still running
            Bolum.DominoKalkan.Value = 0;
            Bolum.DominoDevrik.Value = 1;
            zamanlayici = 0f;
        }

        /// <summary>Yedek: göğüs noktasına en yakın taş — Fallback: tile nearest the chest point</summary>
        public static bool Yakindaki(Vector3 goz, float menzil, out DominoAlani alan, out int sira)
        {
            alan = null; sira = 0;
            float enYakin = menzil;
            foreach (var d in hepsi)
            {
                if (d == null || !d.isActiveAndEnabled) continue;
                for (int i = 0; i < d.Taslar.Length; i++)
                {
                    if (d.Taslar[i] == null) continue;
                    Vector3 f = d.Taslar[i].position - goz; f.y = 0f;
                    float m = f.magnitude - 0.6f;
                    if (m < enYakin) { enYakin = m; alan = d; sira = i; }
                }
            }
            return alan != null;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned || !Sunucu.Mi) return;
            int dev = Bolum.DominoDevrik.Value, kalk = Bolum.DominoKalkan.Value, n = Taslar.Length;
            if (dev == 0) return;
            if (!Aktif) { Bolum.DominoDevrik.Value = 0; Bolum.DominoKalkan.Value = 0; return; }
            zamanlayici += Time.fixedDeltaTime;
            // Zincir eksik taşta durur (dikilmemişse) — The chain stops at the missing tile (unless it was stood up)
            int sinir = Bolum.DominoDizili.Value ? n : Mathf.Min(n, EksikSira);
            if (kalk == 0 && dev < sinir)
            {
                if (zamanlayici >= Aralik) { zamanlayici = 0f; Bolum.DominoDevrik.Value = dev + 1; }
            }
            else if (kalk == 0)
            {
                if (zamanlayici >= Bekleme) { zamanlayici = 0f; Bolum.DominoKalkan.Value = 1; }
            }
            else if (kalk < dev)
            {
                if (zamanlayici >= Aralik) { zamanlayici = 0f; Bolum.DominoKalkan.Value = kalk + 1; }
            }
            else { Bolum.DominoDevrik.Value = 0; Bolum.DominoKalkan.Value = 0; } // Hepsi kalktı: başa dön — All up: back to start
        }

        // ---------------- Görüntü ve köprü (herkes) — Visuals and bridge (everyone) ----------------

        void Update() { Uygula(false); }

        void Uygula(bool hemen)
        {
            if (tabanKonum == null) return;
            float dt = hemen ? 10f : Time.deltaTime;
            bool dizili = Dizili;
            for (int i = 0; i < Taslar.Length; i++)
            {
                var t = Taslar[i];
                if (t == null) continue;
                bool yerde = i == EksikSira && !dizili;
                float hedef = Acik(i) ? DevrilmeAcisi : 0f;
                // Devrilirken hızlanır, kalkarken yavaş — Speeds up while falling, rises slowly
                aci[i] = Mathf.MoveTowards(aci[i], hedef, (hedef < aci[i] ? 260f : 140f) * dt);
                if (yerde)
                {
                    t.localPosition = Vector3.Lerp(t.localPosition, EksikYerdeKonum, hemen ? 1f : 8f * dt);
                    t.localRotation = Quaternion.Slerp(t.localRotation, Quaternion.Euler(EksikYerdeAci), hemen ? 1f : 8f * dt);
                }
                else
                {
                    t.localPosition = Vector3.Lerp(t.localPosition, tabanKonum[i], hemen ? 1f : 6f * dt);
                    t.localRotation = Quaternion.Slerp(t.localRotation, tabanAci[i] * Quaternion.Euler(0f, 0f, aci[i]), hemen ? 1f : 12f * dt);
                }
            }
            // Köprü parçaları: açıkken katı, görseli büyüyerek gelir — Bridge pieces: solid when open, visual grows in
            for (int i = 0; i < Parcalar.Length; i++)
            {
                bool acik = Acik(i);
                if (Parcalar[i] && Parcalar[i].enabled != acik) Parcalar[i].enabled = acik;
                if (i < ParcaGorselleri.Length && ParcaGorselleri[i])
                {
                    parcaBoy[i] = Mathf.MoveTowards(parcaBoy[i], acik ? 1f : 0f, (hemen ? 100f : 6f) * Time.deltaTime);
                    var g = ParcaGorselleri[i];
                    g.localScale = new Vector3(1f, Mathf.Max(0.001f, parcaBoy[i]), 1f);
                    bool gorunur = parcaBoy[i] > 0.01f;
                    if (g.gameObject.activeSelf != gorunur) g.gameObject.SetActive(gorunur);
                }
            }

            int dev = Devrik;
            if (Aktif && oncekiDevrik >= 0)
            {
                if (dev > oncekiDevrik) { SesYonetici.Cal(Ses.Tik, 0.7f + 0.05f * dev); if (dev == 1) SesIsareti.Goster("Dominolar devriliyor", new Color32(240, 236, 220, 255)); }
                if (dizili && !oncekiDizili) SesIsareti.Goster("Düşen taş yerine dikildi", new Color32(240, 236, 220, 255));
                if (Kalkan == 1 && dev > 0 && zamanAnons) { SesIsareti.Goster("Dominolar kalkıyor: köprü kayboluyor!", new Color32(240, 120, 90, 255)); zamanAnons = false; }
                if (dev == 0) zamanAnons = true;
            }
            oncekiDevrik = dev;
            oncekiDizili = dizili;
        }

        bool zamanAnons = true;

        public string DurumYazisi()
        {
            if (!Dizili) return "Bir taş yere düşmüş  ·  sol tık: yerine dik";
            if (Devrik == 0) return "Dominolar hazır  ·  sol tık: ilk taşı it";
            return Kalkan > 0 ? "<color=#F0785A>Taşlar kalkıyor: köprü kayboluyor</color>" : "<color=#F0ECDC>Dominolar devriliyor</color>";
        }

        public string KafaYazisi()
        {
            if (Devrik == 0) return Dizili ? "Köprü kapalı: BEDEN dominoyu itsin" : "Köprü kapalı: odada bir taş eksik";
            return Kalkan > 0 ? "Köprü arkandan kayboluyor: koş!" : "Köprü açılıyor: taşların arkasından koş";
        }
    }
}
