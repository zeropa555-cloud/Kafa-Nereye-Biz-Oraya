// ============================================================================
// Kafa Nereye Biz Oraya · DaktiloAlani.cs
// Mekanik: Daktilo (#42, Çatı Katı 4. bölüm): BEDEN odadaki eski daktilonun tuşlarına basar; her
//          harf KAFA'nın sayfasına bir blok olarak basılır.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Daktilo (#42, Çatı Katı 4. bölüm): BEDEN odadaki eski daktilonun tuşlarına basar; her harf KAFA'nın sayfasına bir blok olarak basılır.
// Tuşlar harf basar (imleç bir sütun sağa), boşluk çubuğu boş geçer, masanın yanındaki büyük kol bir satır yukarı çıkar, sağ düğme imleci başa alır.
// Her sütunda tek harf durur: aynı sütuna yeni harf basılınca eskisi silinir, satır sonunda yazı baştan başlar. KAFA "harf! harf! satır!" diye tempo tutar, harflerin üstünden yürüyüp yükselir.
// Typewriter (#42, Attic level 4): BEDEN presses the keys of the old typewriter in the room; each letter is stamped onto KAFA's page as a block.
// The keys stamp a letter (the cursor moves one column right), the space bar skips, the big lever beside the desk moves up a line, the right knob returns the cursor.
// Each column holds one letter: a new letter in the same column erases the old one, and the writing starts over at the end of the line. KAFA calls the rhythm ("letter! letter! line!") and climbs over the letters.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class DaktiloAlani : MonoBehaviour
    {
        public enum Tus { Harf = 0, Bosluk = 1, Satir = 2, Basa = 3 }

        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public Transform[] Yuvalar;                // Sütun başına bir harf bloğu (çarpıştırıcılı) — one letter block per column (with collider)
        public float X0, Adim = 1.48f;             // İlk sütunun x'i, sütun aralığı — first column x, column pitch
        public float Y0 = 0f, SatirAdim = 1.2f;    // İlk satırın üst yüzü, satır aralığı — top of the first line, line pitch
        public int SatirSayisi = 6;
        public Transform Imlec;                    // Sıradaki harfin yerini gösteren ok — arrow marking where the next letter goes
        [Header("Oda (3D)")]
        public Transform Saryo;                    // Harf bastıkça kayan şaryo — carriage that slides as letters are typed
        public float SaryoAdim = 0.06f;
        public Transform Kol;                      // Büyük satır kolunun sapı (x ekseninde döner) — handle of the big line lever (turns on x)
        public float KolIlkAci = 45f, KolSonAci = -45f;   // 1. satır ve son satır açısı — angle at the first and the last line
        public Transform Merkez;
        [Header("Ayar")]
        public float Omur = 0f;                    // Harf kaç saniyede silinir (0: hiç silinmez) — seconds until a letter fades (0: never)
        public float Menzil = 3f;

        static readonly List<DaktiloAlani> hepsi = new List<DaktiloAlani>();
        float[] basildi;                           // Sunucu: harfin basıldığı an — server: when each letter was stamped
        float[] goruldu;                           // İstemci: harfin göründüğü an (yanıp sönme için) — client: when each letter appeared (for blinking)
        int[] satirlar;
        ulong oncekiHarfler = ulong.MaxValue;
        Vector3 saryo0;

        public static DaktiloAlani Bul(Bolum b) => b != null ? b.GetComponent<DaktiloAlani>() : null;
        public int YuvaSayisi => Yuvalar != null ? Yuvalar.Length : 0;
        int Imlecim => Bolum != null && Bolum.IsSpawned ? Bolum.DaktiloImlec.Value : 0;
        // İmleç sayısı: sütun + satır·32 + son basılan sütun·256 + basma sayacı·8192 (aynı yere tekrar basılan harf de fark edilsin)
        // Cursor value: column + line·32 + last stamped column·256 + stamp counter·8192 (so a letter stamped again in the same spot is noticed too)
        public int Sutun => Imlecim % 32;
        public int SatirNo => (Imlecim / 32) % 8;
        int SonBasilan => (Imlecim / 256) % 32;
        int Sayac => Imlecim / 8192;
        int oncekiSayac = -1;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            basildi = new float[YuvaSayisi];
            goruldu = new float[YuvaSayisi];
            satirlar = new int[YuvaSayisi];
            if (Saryo) saryo0 = Saryo.localPosition;
        }

        // 3 bit / sütun: 0 boş, 1..6 satır+1 — 3 bits per column: 0 empty, 1..6 line+1
        static int Oku(ulong v, int s) => (int)((v >> (s * 3)) & 7UL);
        static ulong Yaz(ulong v, int s, int d) => (v & ~(7UL << (s * 3))) | ((ulong)(d & 7) << (s * 3));

        // ---------------- Sunucu — Server ----------------

        public void Bas(Tus tus)
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif) return;
            int s = Sutun, r = SatirNo, son = SonBasilan, sayac = Sayac;
            switch (tus)
            {
                case Tus.Harf:
                    // Satır sonu: zil çalar, imleç kendiliğinden başa döner ve harf oraya basılır (tuş boşa gitmez)
                    // End of line: the bell rings, the cursor returns to the start by itself and the letter goes there (no dead key presses)
                    if (s >= YuvaSayisi) { s = 0; r = 0; SesYonetici.Herkese(Ses.Ping); }
                    Bolum.DaktiloHarfler.Value = Yaz(Bolum.DaktiloHarfler.Value, s, r + 1);
                    basildi[s] = Time.time;
                    son = s; sayac = (sayac + 1) % 100000;
                    s++;
                    break;
                case Tus.Bosluk:
                    if (s >= YuvaSayisi) { s = 0; r = 0; SesYonetici.Herkese(Ses.Ping); break; }
                    s++;
                    break;
                case Tus.Satir:
                    r = Mathf.Min(r + 1, SatirSayisi - 1);
                    SesYonetici.Herkese(Ses.Ping);
                    break;
                case Tus.Basa:
                    s = 0; r = 0;
                    break;
            }
            Bolum.DaktiloImlec.Value = s + r * 32 + son * 256 + sayac * 8192;
            SesYonetici.Herkese(Ses.Tik);
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın daktilo (tuşlara basar) — Fallback: typewriter near the chest point (presses a key)</summary>
        public static DaktiloAlani Yakindaki(Vector3 goz, float menzil)
        {
            DaktiloAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var d in hepsi)
            {
                if (d == null || d.Merkez == null || !d.isActiveAndEnabled) continue;
                Vector3 f = d.Merkez.position - goz; f.y = 0f;
                float m = f.magnitude - 1.3f;
                if (m <= menzil && m < enYakin) { enYakin = m; en = d; }
            }
            return en;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned || !Sunucu.Mi || basildi == null || Omur <= 0f) return;
            ulong v = Bolum.DaktiloHarfler.Value, yeni = v;
            for (int s = 0; s < YuvaSayisi; s++)
                if (Oku(v, s) != 0 && Time.time - basildi[s] > Omur) yeni = Yaz(yeni, s, 0);   // Mürekkep kurudu — the ink dried
            if (yeni != v) Bolum.DaktiloHarfler.Value = yeni;
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            if (Bolum == null || !Bolum.IsSpawned || goruldu == null) return;
            ulong v = Bolum.DaktiloHarfler.Value;
            // Yeni basma: o sütunun ömrü baştan başlar (harf zaten oradaysa da) — a new stamp restarts that column's timer (even if a letter was already there)
            if (Sayac != oncekiSayac)
            {
                if (oncekiSayac >= 0 && SonBasilan < YuvaSayisi) goruldu[SonBasilan] = Time.time;
                oncekiSayac = Sayac;
            }
            for (int s = 0; s < YuvaSayisi; s++)
            {
                var y = Yuvalar[s];
                if (y == null) continue;
                int d = Oku(v, s);
                if (d != Oku(oncekiHarfler, s) || oncekiHarfler == ulong.MaxValue)
                {
                    if (d != 0) goruldu[s] = Time.time;
                    satirlar[s] = d;
                    y.gameObject.SetActive(d != 0);
                    if (d != 0) y.position = new Vector3(X0 + s * Adim, Y0 + (d - 1) * SatirAdim - 0.5f, y.position.z);
                }
                // Son 2 saniye yanıp söner: KAFA'yı uyarır — blinks in the last 2 seconds to warn KAFA
                if (d != 0 && Omur > 0f)
                {
                    float kalan = Omur - (Time.time - goruldu[s]);
                    bool gorunsun = kalan > 2f || Mathf.Repeat(Time.time * 6f, 1f) < 0.6f;
                    foreach (var r in y.GetComponentsInChildren<Renderer>()) r.enabled = gorunsun;
                }
            }
            oncekiHarfler = v;
            if (Imlec) Imlec.position = new Vector3(X0 + Mathf.Min(Sutun, YuvaSayisi) * Adim, Y0 + SatirNo * SatirAdim + 0.35f, Imlec.position.z);
            if (Kol)
            {
                float hedef = Mathf.Lerp(KolIlkAci, KolSonAci, SatirNo / (float)Mathf.Max(1, SatirSayisi - 1));
                Kol.localRotation = Quaternion.Slerp(Kol.localRotation, Quaternion.Euler(hedef, 0f, 0f), 10f * Time.deltaTime);
            }
            if (Saryo) Saryo.localPosition = Vector3.Lerp(Saryo.localPosition, saryo0 + Vector3.right * SaryoAdim * Sutun, 12f * Time.deltaTime);
        }

        public string DurumYazisi()
        {
            return "Daktilo: sütun <color=#FFD54A>" + Mathf.Min(Sutun + 1, YuvaSayisi) + "/" + YuvaSayisi + "</color>  ·  satır <color=#FFD54A>" + (SatirNo + 1) + "/" + SatirSayisi + "</color>  ·  satır için büyük kolu çek";
        }

        public string KafaYazisi()
        {
            if (Omur <= 0f) return "Harfler kalır  ·  aynı sütuna yeni harf eskisini siler  ·  satır " + (SatirNo + 1) + "/" + SatirSayisi;
            return "Harfler <color=#FFD54A>" + Mathf.RoundToInt(Omur) + " sn</color> sonra silinir  ·  satır " + (SatirNo + 1) + "/" + SatirSayisi;
        }
    }
}
