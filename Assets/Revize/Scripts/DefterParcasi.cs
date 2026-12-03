// ============================================================================
// Kafa Nereye Biz Oraya · DefterParcasi.cs
// Mekanik: Gizli defter parçaları (#39): her bölümde bir yırtık sayfa saklı. Tek numaralı
//          bölümlerde KAFA sayfada, çift numaralılarda BEDEN odada bulur.
// Neden:   Her iki rolü de keşfe katmak (tek numaralı bölümde KAFA, çift numaralıda BEDEN bulur).
// ============================================================================

// Gizli defter parçaları (#39): her bölümde bir yırtık sayfa saklı. Tek numaralı bölümlerde KAFA sayfada, çift numaralılarda BEDEN odada bulur.
// Hepsi bulununca bitişten sonra gizli son (birleşen sayfa) açılır. Bulunanlar bu bilgisayarda bölüm adıyla saklanır (sıra değişse de kaybolmaz).
// Hidden notebook pieces (#39): a torn page hides in every level. KAFA finds it on the page in odd levels, BEDEN in the room in even ones.
// When all are found, the secret ending (the page put back together) plays after the ending. Found pieces are saved on this machine by level name (safe if order changes).

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class DefterParcasi : MonoBehaviour
    {
        public Bolum Bolum;
        public bool Sayfada;                        // true: KAFA (2D), false: BEDEN (3D)
        public Transform Gorsel;
        public float Menzil = 1.3f;

        static readonly List<DefterParcasi> hepsi = new List<DefterParcasi>();
        Vector3 taban;
        bool bulundu;

        static string Anahtar(string bolumAdi) => "kn_parca_" + bolumAdi;
        public static bool Bulundu(string bolumAdi) => !string.IsNullOrEmpty(bolumAdi) && PlayerPrefs.GetInt(Anahtar(bolumAdi), 0) == 1;
        public static int Toplam => Bolum.Sayi;
        public static int Bulunan
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Bolum.Sayi; i++) if (Bulundu(Bolum.Get(i).Ad)) n++;
                return n;
            }
        }
        public static bool HepsiBulundu => Toplam > 0 && Bulunan >= Toplam;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            if (Gorsel) taban = Gorsel.localPosition;
            bulundu = Bolum != null && Bulundu(Bolum.Ad);
            if (Gorsel) Gorsel.gameObject.SetActive(!bulundu);
        }

        void Update()
        {
            if (Bolum == null || Gorsel == null) return;
            // Kayıt başka yerde değişirse (sıfırlama) görünürlüğü güncelle — Refresh if the save changed elsewhere (reset)
            bool kayit = Bulundu(Bolum.Ad);
            if (kayit != bulundu) { bulundu = kayit; Gorsel.gameObject.SetActive(!bulundu); }
            if (bulundu) return;

            // Hafifçe süzülür ve döner, göze çarpsın ama bağırmasın — Floats and turns gently: noticeable but quiet
            float t = Time.time + Bolum.No;
            Gorsel.localPosition = taban + Vector3.up * Mathf.Sin(t * 2f) * 0.12f;
            Gorsel.localRotation = Sayfada ? Quaternion.Euler(0f, 180f, Mathf.Sin(t * 1.4f) * 12f) : Quaternion.Euler(0f, t * 70f, Mathf.Sin(t * 1.4f) * 10f);

            var od = OyunDurumu.I;
            var gk = GovdeKontrol.I;
            if (od == null || gk == null || !Bolum.IsSpawned || !Bolum.BuBolumde || !od.OyunAktif || od.AraSahnede) return;
            Vector3 p = Sayfada ? (gk.Rb2 != null ? (Vector3)gk.Rb2.position : Vector3.one * 1e6f)
                                : (gk.Cc != null ? gk.Cc.transform.position + Vector3.up * 0.9f : Vector3.one * 1e6f);
            Vector3 hedef = Gorsel.position;
            if (Sayfada) { p.z = 0f; hedef.z = 0f; }
            if ((p - hedef).sqrMagnitude > Menzil * Menzil) return;

            // Bulundu: bu bilgisayarda kaydet (iki oyuncu da aynı anı görür) — Found: save on this machine (both players see the same moment)
            PlayerPrefs.SetInt(Anahtar(Bolum.Ad), 1);
            PlayerPrefs.Save();
            bulundu = true;
            Gorsel.gameObject.SetActive(false);
            SesYonetici.Cal(Ses.Boyut, 1.25f);
            int b = Bulunan, n = Toplam;
            // Başarım bildirimi kutusunu kullanır (herkes görür) — Reuses the achievement pop-up (everyone sees it)
            Basarim.Yeniler.Enqueue(new Basarim.Tanim("parca", "Gizli sayfa parçası", b + " / " + n));
            SesIsareti.Goster("Gizli sayfa parçası: " + b + " / " + n, new Color32(250, 230, 170, 255));
            if (b >= n) Basarim.Ac("defter_tamam");
        }
    }
}
