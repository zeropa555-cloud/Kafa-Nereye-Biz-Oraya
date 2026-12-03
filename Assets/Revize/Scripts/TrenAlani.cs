// ============================================================================
// Kafa Nereye Biz Oraya · TrenAlani.cs
// Mekanik: Tren makası (#44, Çocuk Odası 5. bölüm): odada yerde ahşap oyuncak tren seti; sayfada
//          KAFA'yı taşıyan vagon aynı yolu izler.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Tren makası (#44, Çocuk Odası 5. bölüm): odada yerde ahşap oyuncak tren seti; sayfada KAFA'yı taşıyan vagon aynı yolu izler.
// Yol iki makasta ayrılır. Makas 1 serbest çevrilir; makas 2 yaylıdır, birkaç saniye sonra kendiliğinden düz konuma döner.
// Vagon makastan geçerken o anki konumu seçer; yolun sonunda bekleyip başa döner. Doğru yol: 1. makas düz, 2. makas yukarı (çıkış istasyonu).
// Train switch (#44, Kids' Room level 5): a wooden toy train set on the floor; on the page the wagon carrying KAFA follows the same track.
// The track splits at two switches. Switch 1 turns freely; switch 2 is spring-loaded and snaps back to straight after a few seconds.
// The wagon takes whichever way a switch points as it passes; it waits at the end of the line and comes back. The right way: switch 1 straight, switch 2 up (exit station).

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class TrenAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Yol (sayfa: vagon güvertesinin üstü)")]
        public Vector2[] Ortak;                    // Başlangıç → makas 1 — start → switch 1
        public Vector2[] Ust1, Duz1;               // Makas 1'den: yukarı (çıkmaz) / düz → makas 2 — from switch 1: up (dead end) / straight → switch 2
        public Vector2[] Ust2, Duz2;               // Makas 2'den: yukarı (çıkış) / düz (yıkık köprü) — from switch 2: up (exit) / straight (broken bridge)
        [Header("Sayfa (2D)")]
        public Rigidbody2D Vagon;
        public Transform[] Oklar;                  // Makas işaretlerinin okları — switch signal arrows
        [Header("Oda (3D)")]
        public Transform Tren3D;
        public Transform[] Kollar;                 // Makas kollarının sapı (x ekseninde yatar) — lever handles (tilt on x)
        public GameObject[] YukariLamba, DuzLamba; // Paneldeki yeşil (yukarı) ve sarı (düz) lambalar — the panel's green (up) and yellow (straight) lamps
        public float RayUst = 0.194f, OdaZ0 = 47f, OdaZOlcek = 1.6f;
        [Header("Ayar")]
        public float Hiz = 3f, Bekleme = 3f, YayliSure = 3f;

        // Sunucu — server
        float s, bekle, yay2;
        int yon, rota;
        // Görüntü — visuals
        float sYerel;
        Vector2 onceki;
        bool ilk = true;
        GolgePlatform gp;
        readonly List<Vector2> yol = new List<Vector2>();

        public static TrenAlani Bul(Bolum b) => b != null ? b.GetComponent<TrenAlani>() : null;

        int Makas => Bolum != null && Bolum.IsSpawned ? Bolum.TrenMakas.Value : 0;
        public bool Yukari(int i) => (Makas & (1 << i)) != 0;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void Start()
        {
            if (Vagon) gp = Vagon.GetComponent<GolgePlatform>();
        }

        // ---------------- Yol — Track ----------------

        // Rota: 0 makas 1'e varmadı, 1 yukarı (çıkmaz), 2 düz (makas 2'ye varmadı), 3 düz + yukarı (çıkış), 4 düz + düz (yıkık köprü)
        // Route: 0 before switch 1, 1 up (dead end), 2 straight (before switch 2), 3 straight + up (exit), 4 straight + straight (broken bridge)
        List<Vector2> Yol(int r)
        {
            yol.Clear();
            Ekle(Ortak);
            if (r == 1) Ekle(Ust1);
            else
            {
                Ekle(Duz1);
                if (r == 3) Ekle(Ust2);
                else if (r == 4) Ekle(Duz2);
            }
            return yol;
        }

        void Ekle(Vector2[] p)
        {
            if (p == null) return;
            foreach (var v in p) if (yol.Count == 0 || (yol[yol.Count - 1] - v).sqrMagnitude > 1e-4f) yol.Add(v);
        }

        static float Uzunluk(List<Vector2> y)
        {
            float l = 0f;
            for (int i = 1; i < y.Count; i++) l += Vector2.Distance(y[i - 1], y[i]);
            return l;
        }

        static Vector2 Nokta(List<Vector2> y, float d, out Vector2 yonV)
        {
            yonV = Vector2.right;
            if (y.Count == 0) return Vector2.zero;
            for (int i = 1; i < y.Count; i++)
            {
                float l = Vector2.Distance(y[i - 1], y[i]);
                yonV = (y[i] - y[i - 1]).normalized;
                if (d <= l || i == y.Count - 1) return y[i - 1] + yonV * Mathf.Clamp(d, 0f, l);
                d -= l;
            }
            return y[y.Count - 1];
        }

        float Mesafe(Vector2[] a) { yol.Clear(); Ekle(Ortak); Ekle(a); return Uzunluk(yol); }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN makas koluna tıkladı — BEDEN clicked a switch lever</summary>
        public void Makasla(int i)
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif) return;
            Bolum.TrenMakas.Value ^= 1 << i;
            if (i == 1 && Yukari(1)) yay2 = Time.time;
            SesYonetici.Herkese(Ses.Tik);
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned) return;
            float dt = Time.fixedDeltaTime;
            if (Bolum.IsServer) Sunucu(dt);
            Gorsel(dt);
        }

        void Sunucu(float dt)
        {
            if (!Aktif) { s = 0f; yon = 0; rota = 0; bekle = Time.time + Bekleme; Yaz(); return; }
            // Yaylı makas 2 kendiliğinden düze döner — spring-loaded switch 2 snaps back to straight
            if (Yukari(1) && Time.time - yay2 > YayliSure) { Bolum.TrenMakas.Value &= ~2; SesYonetici.Herkese(Ses.Tik); }
            if (yon == 0)
            {
                if (Time.time >= bekle) yon = s <= 0.01f ? 1 : -1;
            }
            else
            {
                s += yon * Hiz * dt;
                if (yon > 0)
                {
                    float j1 = Mesafe(null);
                    yol.Clear(); Ekle(Ortak); Ekle(Duz1); float j2 = Uzunluk(yol);
                    if (rota == 0 && s >= j1) rota = Yukari(0) ? 1 : 2;
                    if (rota == 2 && s >= j2) rota = Yukari(1) ? 3 : 4;
                    float son = rota == 0 ? j1 : rota == 2 ? j2 : Uzunluk(Yol(rota));
                    if (rota != 0 && rota != 2 && s >= son) { s = son; yon = 0; bekle = Time.time + Bekleme; }
                }
                else if (s <= 0f) { s = 0f; yon = 0; rota = 0; bekle = Time.time + Bekleme; }
            }
            Yaz();
        }

        void Yaz()
        {
            if (!Mathf.Approximately(Bolum.TrenS.Value, s)) Bolum.TrenS.Value = s;
            if (Bolum.TrenYon.Value != yon) Bolum.TrenYon.Value = yon;
            if (Bolum.TrenRota.Value != rota) Bolum.TrenRota.Value = rota;
        }

        // ---------------- Görüntü — Visuals ----------------

        void Gorsel(float dt)
        {
            int r = Bolum.TrenRota.Value;
            if (Bolum.IsServer) sYerel = s;
            else
            {
                // İstemci: kendi ilerletir, sunucuya yumuşakça yaklaşır — client: steps on its own, eases toward the server
                float hedef = Bolum.TrenS.Value;
                if (Bolum.TrenYon.Value != 0) sYerel += Bolum.TrenYon.Value * Hiz * dt;
                sYerel = Mathf.Abs(sYerel - hedef) > 1.5f ? hedef : Mathf.Lerp(sYerel, hedef, 0.15f);
            }
            var y = Yol(r);
            sYerel = Mathf.Clamp(sYerel, 0f, Uzunluk(y));
            Vector2 p = Nokta(y, sYerel, out Vector2 yonV);
            if (Vagon)
            {
                if (ilk) { Vagon.position = p; Vagon.transform.position = new Vector3(p.x, p.y, Vagon.transform.position.z); onceki = p; ilk = false; }
                Vagon.MovePosition(p);
                if (gp) gp.Hiz = (p - onceki) / Mathf.Max(dt, 1e-4f);   // Üstündeki KAFA'yı taşır — carries KAFA standing on it
                onceki = p;
            }
            if (Tren3D)
            {
                Vector3 o = new Vector3(p.x, RayUst, OdaZ0 + p.y * OdaZOlcek);
                Vector3 d = new Vector3(yonV.x, 0f, yonV.y * OdaZOlcek);
                Tren3D.position = o;
                if (d.sqrMagnitude > 1e-6f) Tren3D.rotation = Quaternion.Slerp(Tren3D.rotation, Quaternion.LookRotation(d.normalized, Vector3.up), 0.3f);
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < 2; i++)
            {
                bool u = Yukari(i);
                if (Kollar != null && i < Kollar.Length && Kollar[i])
                    Kollar[i].localRotation = Quaternion.Slerp(Kollar[i].localRotation, Quaternion.Euler(u ? -28f : 28f, 0f, 0f), 1f - Mathf.Exp(-12f * dt));
                if (YukariLamba != null && i < YukariLamba.Length && YukariLamba[i] && YukariLamba[i].activeSelf != u) YukariLamba[i].SetActive(u);
                if (DuzLamba != null && i < DuzLamba.Length && DuzLamba[i] && DuzLamba[i].activeSelf == u) DuzLamba[i].SetActive(!u);
                if (Oklar != null && i < Oklar.Length && Oklar[i])
                    Oklar[i].localRotation = Quaternion.Slerp(Oklar[i].localRotation, Quaternion.Euler(0f, 0f, u ? 38f : 0f) * Quaternion.Euler(0f, 180f, 0f), 1f - Mathf.Exp(-12f * dt));
            }
        }

        string MakasAdi(int i) => Yukari(i) ? "<color=#6AC8FF>yukarı</color>" : "<color=#FFD54A>düz yol</color>";

        string VagonAdi()
        {
            int y = Bolum != null && Bolum.IsSpawned ? Bolum.TrenYon.Value : 0;
            return y > 0 ? "gidiyor" : y < 0 ? "dönüyor" : "bekliyor";
        }

        public string DurumYazisi()
        {
            return "Makas 1: " + MakasAdi(0) + "  ·  makas 2: " + MakasAdi(1) + "\nkol: sol tık  ·  makas 2 yaylı";
        }

        public string KafaYazisi()
        {
            return "Makas 1: " + MakasAdi(0) + "  ·  makas 2: " + MakasAdi(1) + "  ·  vagon " + VagonAdi();
        }
    }
}
