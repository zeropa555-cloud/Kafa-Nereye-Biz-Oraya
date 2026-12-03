// ============================================================================
// Kafa Nereye Biz Oraya · TersAlani.cs
// Mekanik: Ters yer çekimi (#35): BEDEN odadaki şövaledeki defteri ters çevirince KAFA'nın
//          sayfasında yer çekimi tersine döner, KAFA tavanda yürür.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Ters yer çekimi (#35): BEDEN odadaki şövaledeki defteri ters çevirince KAFA'nın sayfasında yer çekimi tersine döner, KAFA tavanda yürür.
// Reverse gravity (#35): when BEDEN flips the notebook on the room easel, gravity on KAFA's page flips and KAFA walks on the ceiling.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class TersAlani : MonoBehaviour
    {
        public Bolum Bolum;
        public float X0, X1;                       // Ters yer çekiminin geçtiği sayfa aralığı — Page range the flip applies to
        [Header("Oda (3D)")]
        public Transform Defter;                   // Dönen defter (yerel Z ekseninde) — Notebook that spins on its local Z
        public Transform Merkez;                   // Şövalenin ortası (uzaklık için) — Easel center (for distance)
        [Header("Sayfa (2D)")]
        public Transform[] Oklar = new Transform[0]; // Yer çekimi yönünü gösteren oklar — Arrows showing gravity direction

        static readonly List<TersAlani> hepsi = new List<TersAlani>();
        float aci;
        bool oncekiTers, hazir;

        public static TersAlani Bul(Bolum b) => b != null && b.GetComponent<TersAlani>() is TersAlani a && a.enabled ? a : null;   // Atölyede kullanılmayan parça kapalı durur — unused workshop parts stay disabled

        public bool Ters => Bolum != null && Bolum.IsSpawned && Bolum.Ters.Value;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }
        void Start() { hazir = true; }

        /// <summary>BEDEN defteri çevirdi (sunucu) — BEDEN flipped the notebook (server)</summary>
        public void Tikla()
        {
            if (Bolum == null || !Bolum.IsServer) return;
            Bolum.Ters.Value = !Bolum.Ters.Value;
        }

        /// <summary>Bu noktada yer çekimi ters mi (herkes hesaplar) — Is gravity flipped at this point (computed by everyone)</summary>
        public static bool TersMi(Vector2 p)
        {
            foreach (var t in hepsi)
                if (t != null && t.Ters && t.Aktif && p.x > t.X0 && p.x < t.X1) return true;
            return false;
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın şövale — Fallback: easel horizontally near the chest point</summary>
        public static TersAlani Yakindaki(Vector3 goz, float menzil)
        {
            TersAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var t in hepsi)
            {
                if (t == null || t.Merkez == null || !t.isActiveAndEnabled) continue;
                Vector3 f = t.Merkez.position - goz; f.y = 0f;
                float d = f.magnitude - 1.2f;                    // Defterin yarı genişliği kadar pay — Allow for half the notebook width
                if (d <= menzil && d < enYakin) { enYakin = d; en = t; }
            }
            return en;
        }

        void Update()
        {
            if (!hazir) return;
            bool ters = Ters;
            // Defter ve oklar yarım tur döner — Notebook and arrows turn half a revolution
            aci = Mathf.MoveTowards(aci, ters ? 180f : 0f, 360f * Time.deltaTime);
            if (Defter) Defter.localRotation = Quaternion.Euler(0f, 0f, aci);
            foreach (var o in Oklar) if (o) o.localRotation = Quaternion.Euler(0f, 0f, aci);

            if (ters != oncekiTers && Aktif)
            {
                SesIsareti.Goster(ters ? "Yer çekimi ters döndü" : "Yer çekimi düzeldi", new Color32(230, 90, 70, 255));
                SesYonetici.Cal(Ses.Tik, 0.8f);
            }
            oncekiTers = ters;
        }

        public string DurumYazisi() => Ters ? "<color=#E65A46>Defter ters: KAFA tavanda</color>  ·  sol tık: düzelt"
                                           : "Defter düz  ·  sol tık: ters çevir";

        public string KafaYazisi() => Ters ? "Yer çekimi ters: tavanda yürüyorsun" : "Yer çekimi normal";
    }
}
