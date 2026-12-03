// ============================================================================
// Kafa Nereye Biz Oraya · SlaytAlani.cs
// Mekanik: Slayt makinesi (#45, Çatı Katı 5. bölüm): çatı katında eski bir slayt makinesi perdeye
//          manzara yansıtır; KAFA'nın sayfası da o manzaraya döner.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Slayt makinesi (#45, Çatı Katı 5. bölüm): çatı katında eski bir slayt makinesi perdeye manzara yansıtır; KAFA'nın sayfası da o manzaraya döner.
// Her manzaranın kendi platformları vardır: yalnızca perdedeki slaydın platformları katıdır, ötekiler soluk birer hayalettir.
// Slaytlar yalnızca ileri gider (orman → deniz → şehir → orman). Geçişten sonra önceki slaydın platformları kısa süre yanıp söner ama katı kalır:
// KAFA bu arada yeni platforma zıplamalı. Doğru sıra: orman, deniz, şehir, orman, deniz.
// Slide projector (#45, Attic level 5): an old slide projector in the attic throws a landscape on the screen; KAFA's page turns into that landscape too.
// Each landscape has its own platforms: only the current slide's platforms are solid, the others are faint ghosts.
// Slides only go forward (forest → sea → city → forest). After a change the previous slide's platforms blink for a moment but stay solid:
// KAFA must jump to the new platform meanwhile. The right order: forest, sea, city, forest, sea.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class SlaytAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public GameObject[] Platformlar;           // Her platform: kökte BoxCollider2D, altında model — each platform: BoxCollider2D on the root, the model below
        public int[] PlatformSlayt;                // Platformun ait olduğu slayt (0, 1, 2) — the slide a platform belongs to
        public GameObject[] Manzaralar;            // Sayfanın arkasındaki slayt manzaraları — the slide landscapes behind the page
        public Material Hayalet;                   // Katı olmayan platformların soluk görünüşü — faint look of non-solid platforms
        [Header("Oda (3D)")]
        public GameObject[] Resimler;              // Perdedeki görüntüler — the pictures on the screen
        public Transform Tepsi, Kol;               // Döner slayt tepsisi ve ilerletme kolu — carousel tray and advance lever
        [Header("Ayar")]
        public float Lutuf = 1.2f, Bekleme = 0.5f;

        public static readonly string[] Adlar = { "Orman", "Deniz", "Şehir" };

        // Sunucu — server
        float sonIleri = -10f;
        // Görüntü — visuals
        int sonNo = -1, onceki = -1, sonSayac;
        float gecis = -10f, kolZaman = -10f;
        Renderer[][] rendler;
        Material[][][] asil;
        Collider2D[] carp;
        int[] durum;   // 0 bilinmiyor, 1 katı, 2 hayalet — 0 unknown, 1 solid, 2 ghost
        readonly Dictionary<Renderer, Material[]> orijinal = new Dictionary<Renderer, Material[]>();

        public static SlaytAlani Bul(Bolum b) => b != null && b.GetComponent<SlaytAlani>() is SlaytAlani a && a.enabled ? a : null;   // Atölyede kullanılmayan parça kapalı durur — unused workshop parts stay disabled

        int No => Bolum != null && Bolum.IsSpawned ? Mathf.Clamp(Bolum.SlaytNo.Value, 0, 2) : 0;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void Start() { Yenile(); }

        /// <summary>Platform listesi değişince (atölye) önbelleği yeniden kurar — Rebuilds the cache when the platform list changes (workshop)</summary>
        public void Yenile()
        {
            sonNo = -1;
            int n = Platformlar != null ? Platformlar.Length : 0;
            rendler = new Renderer[n][]; asil = new Material[n][][]; carp = new Collider2D[n]; durum = new int[n];
            for (int i = 0; i < n; i++)
            {
                if (!Platformlar[i]) continue;
                carp[i] = Platformlar[i].GetComponent<Collider2D>();
                rendler[i] = Platformlar[i].GetComponentsInChildren<Renderer>(true);
                asil[i] = new Material[rendler[i].Length][];
                for (int r = 0; r < rendler[i].Length; r++)
                {
                    var rn = rendler[i][r];
                    // Asıl malzemeyi bir kez sakla: yenilenirken hayalet malzeme asıl sanılmasın — keep the real material once so a ghost isn't mistaken for it
                    if (!orijinal.TryGetValue(rn, out var m)) { m = rn.sharedMaterials; orijinal[rn] = m; }
                    asil[i][r] = m;
                    rn.sharedMaterials = m; rn.enabled = true;
                }
            }
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN makineye tıkladı: sonraki slayt — BEDEN clicked the projector: next slide</summary>
        public void Ilerle()
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif) return;
            if (Time.time - sonIleri < Bekleme) return;   // Çift tıklama iki slayt atlamasın — a double click shouldn't skip two slides
            sonIleri = Time.time;
            Bolum.SlaytNo.Value = (Bolum.SlaytNo.Value + 1) % 3;
            Bolum.SlaytSayac.Value++;
            SesYonetici.Herkese(Ses.Tik);
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            if (Bolum == null || !Bolum.IsSpawned || carp == null) return;
            int no = No;
            if (no != sonNo)
            {
                onceki = sonNo; sonNo = no; gecis = Time.time;
                if (Manzaralar != null) for (int i = 0; i < Manzaralar.Length; i++) if (Manzaralar[i]) Manzaralar[i].SetActive(i == no);
                if (Resimler != null) for (int i = 0; i < Resimler.Length; i++) if (Resimler[i]) Resimler[i].SetActive(i == no);
            }
            int sayac = Bolum.SlaytSayac.Value;
            if (sayac != sonSayac) { sonSayac = sayac; kolZaman = Time.time; }

            bool lutufta = Time.time - gecis < Lutuf;
            bool yanik = Mathf.Repeat((Time.time - gecis) * 8f, 1f) < 0.55f;   // Yanıp sönme — blinking
            for (int i = 0; i < carp.Length; i++)
            {
                if (!Platformlar[i]) continue;
                int s = PlatformSlayt != null && i < PlatformSlayt.Length ? PlatformSlayt[i] : 0;
                bool aktif = s == no, eski = s == onceki && lutufta;
                if (carp[i] && carp[i].enabled != (aktif || eski)) carp[i].enabled = aktif || eski;
                bool hayalet = !aktif && !(eski && yanik);
                if (durum[i] == (hayalet ? 2 : 1)) continue;   // Değişmediyse dokunma — leave it alone if nothing changed
                durum[i] = hayalet ? 2 : 1;
                for (int r = 0; r < rendler[i].Length; r++)
                {
                    var rn = rendler[i][r];
                    if (!rn) continue;
                    if (Hayalet) rn.sharedMaterials = hayalet ? Tekli(asil[i][r].Length) : asil[i][r];
                    else rn.enabled = !hayalet;
                }
            }

            float dt = Time.deltaTime;
            if (Tepsi) Tepsi.localRotation = Quaternion.Slerp(Tepsi.localRotation, Quaternion.Euler(0f, sayac * 30f, 0f), 1f - Mathf.Exp(-8f * dt));
            if (Kol)
            {
                float a = 45f * Mathf.Exp(-(Time.time - kolZaman) * 6f);
                Kol.localRotation = Quaternion.Euler(0f, 0f, a);
            }
        }

        readonly Dictionary<int, Material[]> tekli = new Dictionary<int, Material[]>();
        Material[] Tekli(int n)
        {
            if (!tekli.TryGetValue(n, out var m))
            {
                m = new Material[Mathf.Max(1, n)];
                for (int i = 0; i < m.Length; i++) m[i] = Hayalet;
                tekli[n] = m;
            }
            return m;
        }

        public string DurumYazisi()
        {
            int no = No;
            return "Slayt: " + Adlar[no] + "  ·  sıradaki: " + Adlar[(no + 1) % 3] + "\nmakine: sol tık ileri";
        }

        public string KafaYazisi()
        {
            int no = No;
            return "Slayt: " + Adlar[no] + "  ·  sıradaki: " + Adlar[(no + 1) % 3];
        }
    }
}
