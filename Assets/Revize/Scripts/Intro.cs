// ============================================================================
// Kafa Nereye Biz Oraya · Intro.cs
// Mekanik: Açılışta ekip logosu videosunu, kısa tanıtım filmini ve oyunun adını oynatır; herhangi
//          bir tuşla geçilir.
// Neden:   Takımın kimliğini ve oyunun tonunu ilk saniyede vermek için.
// ============================================================================

// Açılışta ekip logosu videosunu, kısa tanıtım filmini ve oyunun adını oynatır; herhangi bir tuşla geçilir.
// Yeni tanıtım filmi (~57 sn): yedi dünya; anlatım ve altyazı oyunun diline göre Türkçe ya da İngilizce.
// Plays the team logo video, a short intro film and the game title at startup; any key skips.
// New intro film (~57 s): seven worlds; narration and subtitles follow the game language, Turkish or English.

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace KafaNereye
{
    /// <summary>Oturum başına bir kez oynar (menüye dönünce tekrar oynamaz) — Plays once per session (not again on return to menu)</summary>
    public class Intro : MonoBehaviour
    {
        public static bool Aktif { get; private set; }
        static bool gosterildi;

        // Editörde "Domain Reload" kapalıysa statikler kalır: her Play'de sıfırla — Reset statics each Play when Domain Reload is off
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { gosterildi = false; Aktif = false; }

        [Header("Sahne kurucu atar")]
        public VideoClip LogoVideosu;
        public VideoClip TanitimVideosu;
        [Tooltip("Tanıtım filminin sesi ayrı dosya olarak (videonun kendi sesi Unity'de cızırdayabiliyor)")]
        public AudioClip FilmSesi;
        [Tooltip("Filmin İngilizce anlatımlı sesi; boşsa hep Türkçe çalar — the film's English-narrated audio; Turkish when empty")]
        public AudioClip FilmSesiEN;
        public AudioClip[] Anlatim = new AudioClip[6];
        public Font BaslikFont, MetinFont;
        public Sprite LogoSprite;

        static readonly string[] Altyazi =
        {
            "Her defterde, oradan kaçmayı hayal eden bir çizim vardır.",
            "Kafa, defterin son sayfasına çizilmiş küçük bir karakter. Dümdüz ve sayfaya sıkışmış.",
            "Beden ise gerçek dünyada, dev eşyalarla dolu bir odada yaşıyor.",
            "Ama lamba yanınca gölgeler sayfaya düşer. Beden'in ışığa koyduğu her şey Kafa için bir yol olur.",
            "Birinin gördüğünü diğeri göremez. Konuşun, birlikte kurun ve birlikte kaçın.",
            "Kafa nereye, biz oraya.",
        };

        // Yeni filmin altyazıları, cümle cümle (anlatım filmin sesinde): başlangıç, bitiş, metin — new film subtitles, sentence by sentence
        struct Satir
        {
            public float Bas, Bitis; public string Metin;
            public Satir(float bas, float bitis, string metin) { Bas = bas; Bitis = bitis; Metin = metin; }
        }
        static readonly Satir[] AltyaziTr =
        {
            new Satir(1.00f, 4.96f, "Her defterde, oradan kaçmayı hayal eden bir çizim vardır."),
            new Satir(5.61f, 8.96f, "Kafa, defterin sayfasına sıkışmış küçük bir karakter."),
            new Satir(9.57f, 13.15f, "Beden ise dev eşyalarla dolu gerçek dünyada yaşıyor."),
            new Satir(13.80f, 16.03f, "Lamba yanınca gölgeler sayfaya düşer."),
            new Satir(16.60f, 20.34f, "Beden'in odada yaptığı her şey, Kafa'nın sayfasını değiştirir."),
            new Satir(21.70f, 24.77f, "Ama bu sefer defter, bir masadan çok daha büyük."),
            new Satir(25.50f, 28.96f, "Mutfakta ocak yanar, çocuk odasında trenin makası döner,"),
            new Satir(29.22f, 30.74f, "bahçede bir kedi dolaşır."),
            new Satir(33.81f, 36.83f, "Banyoda su yükselir, oyun odasında balon şişer,"),
            new Satir(37.04f, 40.56f, "çatı katında eski bir slayt makinesi yeni dünyalar yansıtır."),
            new Satir(43.17f, 45.23f, "Yedi dünya, otuz dokuz bölüm."),
            new Satir(46.20f, 48.08f, "Birinin gördüğünü diğeri göremez."),
            new Satir(48.46f, 51.34f, "Konuşun, birlikte kurun ve birlikte kaçın."),
            new Satir(51.99f, 53.91f, "Kafa nereye, biz oraya."),
        };
        static readonly Satir[] AltyaziEn =
        {
            new Satir(1.00f, 4.72f, "In every notebook, there is a drawing that dreams of escaping."),
            new Satir(5.61f, 8.33f, "Kafa is a tiny character stuck on the page."),
            new Satir(9.13f, 12.41f, "Beden lives in the real world, among giant things."),
            new Satir(13.80f, 16.77f, "When the lamp is on, shadows fall onto the page."),
            new Satir(17.54f, 21.05f, "Everything Beden does in the room changes Kafa's page."),
            new Satir(21.70f, 24.85f, "But this time, the notebook is much bigger than one desk."),
            new Satir(25.50f, 30.25f, "In the kitchen the stove lights up, in the kids' room the train switch turns,"),
            new Satir(30.66f, 33.16f, "and in the garden a cat wanders by."),
            new Satir(33.81f, 38.39f, "In the bathroom the water rises, in the playroom a balloon swells,"),
            new Satir(38.95f, 42.52f, "and in the attic an old slide projector shows new worlds."),
            new Satir(43.17f, 45.55f, "Seven worlds, thirty-nine levels."),
            new Satir(46.20f, 47.92f, "One sees what the other can't."),
            new Satir(48.48f, 51.16f, "Talk, build together, and escape together."),
            new Satir(51.99f, 54.30f, "Wherever Kafa goes, we go."),
        };
        /// <summary>Film kendi anlatımını taşıyorsa (yeni film) başlıkta eski ses çalmaz — with a self-narrated film the title doesn't replay the old line</summary>
        bool AnlatimliFilm => FilmSesi != null && TanitimVideosu != null && TanitimVideosu.length > 40;

        Camera kam, ikinci;
        Image karartma, baslik;
        RawImage videoEkrani;
        Text altyazi, gecIpucu;
        GameObject altyaziKutu;
        AudioSource ses;
        GameObject arayuzTuval;
        bool gec;

        Transform kutu;
        Vector3 kutuKonum;
        Quaternion kutuDonus;

        void Start()
        {
            if (gosterildi) { Destroy(gameObject); return; }
            gosterildi = true;
            Aktif = true;
            StartCoroutine(Oynat());
        }

        void Update()
        {
            var kb = Keyboard.current;
            var fare = Mouse.current;
            if ((kb != null && kb.anyKey.wasPressedThisFrame) || (fare != null && fare.leftButton.wasPressedThisFrame) || Kumanda.GecBasildi())
                gec = true;
        }

        IEnumerator Oynat()
        {
            yield return null;
            kam = KameraRig.Kamera;
            TuvalKur();
            var a = Arayuz.I != null ? Arayuz.I.transform.Find("Arayuz_Canvas") : null;
            if (a != null) { arayuzTuval = a.gameObject; arayuzTuval.SetActive(false); }

            // Videoları baştan hazırla: logo oynarken film yüklensin, siyah ekran olmasın — Preload videos to avoid a black gap
            VideoPlayer vpLogo = LogoVideosu != null ? Oynatici(LogoVideosu) : null;
            VideoPlayer vpFilm = TanitimVideosu != null ? Oynatici(TanitimVideosu) : null;

            if (vpLogo != null)
            {
                yield return Oynat(vpLogo, true);
                if (gec) { yield return Bitir(); yield break; }
            }

            // 2) Tanıtım filmi (altyazı ve anlatım videonun içinde) — 2) Intro film (subtitles and narration baked in)
            if (vpFilm != null)
            {
                yield return Oynat(vpFilm, vpLogo == null);
                if (gec) { yield return Bitir(); yield break; }
            }

            yield return Baslik();
            yield return Bitir();
        }

        VideoPlayer Oynatici(VideoClip klip)
        {
            var go = new GameObject("Video_" + klip.name);
            go.transform.SetParent(transform, false);
            var vp = go.AddComponent<VideoPlayer>();
            vp.playOnAwake = false;
            vp.waitForFirstFrame = true;
            vp.skipOnDrop = true;
            vp.clip = klip;
            vp.isLooping = false;
            vp.renderMode = VideoRenderMode.RenderTexture;
            vp.targetTexture = new RenderTexture((int)Mathf.Max(16, klip.width), (int)Mathf.Max(16, klip.height), 0);
            if (klip == TanitimVideosu && FilmSesi != null)
                vp.audioOutputMode = VideoAudioOutputMode.None; // Ses ayrı dosyadan çalınır — Audio plays from a separate file
            else if (klip.audioTrackCount > 0)
            {
                var kaynak = go.AddComponent<AudioSource>();
                kaynak.playOnAwake = false;
                kaynak.spatialBlend = 0f;
                vp.audioOutputMode = VideoAudioOutputMode.AudioSource;
                vp.EnableAudioTrack(0, true);
                vp.SetTargetAudioSource(0, kaynak);
            }
            else vp.audioOutputMode = VideoAudioOutputMode.None;
            vp.Prepare();
            return vp;
        }

        IEnumerator Oynat(VideoPlayer vp, bool karadanAc)
        {
            float bekle = Time.unscaledTime + 6f;
            while (!vp.isPrepared && Time.unscaledTime < bekle && !gec) yield return null;
            if (!vp.isPrepared || gec) yield break;

            vp.Play();
            // İlk kare gelene kadar önceki görüntü kalsın (siyah boşluk olmasın) — Keep previous image until first frame (no black gap)
            float ilk = Time.unscaledTime + 1f;
            while (vp.frame < 1 && Time.unscaledTime < ilk && !gec) yield return null;
            videoEkrani.texture = vp.targetTexture;
            videoEkrani.gameObject.SetActive(true);
            bool film = vp.clip == TanitimVideosu && FilmSesi != null;
            if (film)
            {
                ses.clip = Dil.Ingilizce && FilmSesiEN != null ? FilmSesiEN : FilmSesi;   // Oyunun diline göre anlatım — narration in the game language
                ses.time = Mathf.Clamp((float)vp.time, 0f, ses.clip.length - 0.01f);
                ses.Play();
            }

            float bas = Time.unscaledTime;
            double sure = vp.clip.length;
            while (!gec)
            {
                float g = Time.unscaledTime - bas;
                karartma.color = new Color(0, 0, 0, karadanAc ? Mathf.Clamp01(1f - g / 0.4f) : 0f);
                // Oynatıcı durduysa ya da süre dolduysa bitir (zaman damgası kaysa bile takılmasın) — End on stop or timeout, robust to timestamp drift
                if ((!vp.isPlaying && g > 0.5f) || g > sure + 0.5f || vp.time >= sure - 0.05) break;
                if (film && AnlatimliFilm) FilmAltyazisi((float)vp.time);
                yield return null;
            }
            vp.Stop();
            if (film) altyaziKutu.SetActive(false);
        }

        /// <summary>Filmin o anki altyazısı (dile göre) — the film's current subtitle (by language)</summary>
        void FilmAltyazisi(float t)
        {
            string s = null;
            foreach (var x in Dil.Ingilizce ? AltyaziEn : AltyaziTr)
                if (t >= x.Bas && t < x.Bitis) { s = x.Metin; break; }
            if (s == null) { if (altyaziKutu.activeSelf) altyaziKutu.SetActive(false); return; }
            if (!altyaziKutu.activeSelf) altyaziKutu.SetActive(true);
            if (altyazi.text != s) altyazi.text = s;
        }

        IEnumerator Baslik()
        {
            if (gec) yield break;
            altyaziKutu.SetActive(true);
            altyazi.text = AnlatimliFilm && Dil.Ingilizce ? "Wherever Kafa goes, we go." : Altyazi[5];
            // Yeni film son cümleyi zaten söyledi: başlıkta tekrar çalma — the new film already said the last line
            if (!AnlatimliFilm && Anlatim != null && Anlatim.Length > 5 && Anlatim[5] != null) ses.PlayOneShot(Anlatim[5]);
            baslik.gameObject.SetActive(LogoSprite != null);
            float bas = Time.unscaledTime;
            while (!gec && Time.unscaledTime - bas < 3.2f)
            {
                float g = Time.unscaledTime - bas;
                karartma.color = new Color(0, 0, 0, 0.92f);
                float s = g < 0.4f ? Mathf.Lerp(0.6f, 1.06f, g / 0.4f) : Mathf.Lerp(1.06f, 1f, Mathf.Clamp01((g - 0.4f) / 0.3f));
                baslik.rectTransform.localScale = Vector3.one * s;
                baslik.color = new Color(1, 1, 1, Mathf.Clamp01(g / 0.25f));
                yield return null;
            }
        }

        IEnumerator Bitir()
        {
            // Karart, her şeyi geri koy, menüyü aç, aydınlat — Fade out, restore, open menu, fade in
            float bas = Time.unscaledTime;
            float ilk = karartma.color.a;
            while (Time.unscaledTime - bas < 0.3f)
            {
                karartma.color = new Color(0, 0, 0, Mathf.Lerp(ilk, 1f, (Time.unscaledTime - bas) / 0.3f));
                yield return null;
            }
            karartma.color = Color.black;
            if (videoEkrani != null) videoEkrani.gameObject.SetActive(false);
            ses.Stop();
            altyaziKutu.SetActive(false);
            baslik.gameObject.SetActive(false);
            gecIpucu.gameObject.SetActive(false);
            if (kam != null) kam.rect = new Rect(0f, 0f, 1f, 1f);
            if (ikinci != null) Destroy(ikinci.gameObject);

            if (kutu != null)
            {
                kutu.SetPositionAndRotation(kutuKonum, kutuDonus);
                var rb = kutu.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = false;
            }
            var gk = GovdeKontrol.I;
            if (gk != null && gk.Rb2 != null)
            {
                gk.Rb2.transform.position = new Vector3(2f, 1.2f, 0f);
                gk.Rb2.position = new Vector2(2f, 1.2f);
                gk.Rb2.simulated = true;
            }
            if (arayuzTuval != null) arayuzTuval.SetActive(true);
            Aktif = false;

            yield return null;
            bas = Time.unscaledTime;
            while (Time.unscaledTime - bas < 0.6f)
            {
                karartma.color = new Color(0, 0, 0, 1f - (Time.unscaledTime - bas) / 0.6f);
                yield return null;
            }
            Destroy(gameObject);
        }

        void TuvalKur()
        {
            var tg = new GameObject("Intro_Canvas");
            tg.transform.SetParent(transform, false);
            var c = tg.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 100;
            var olcek = tg.AddComponent<CanvasScaler>();
            olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            olcek.referenceResolution = new Vector2(1920, 1080);
            olcek.matchWidthOrHeight = 0.5f;

            videoEkrani = Ogeler<RawImage>(tg.transform, "Video");
            Tam(videoEkrani.rectTransform);
            videoEkrani.color = Color.white;
            videoEkrani.gameObject.SetActive(false);

            karartma = Ogeler<Image>(tg.transform, "Karartma");
            Tam(karartma.rectTransform);
            karartma.color = Color.black;
            karartma.raycastTarget = true;

            baslik = Ogeler<Image>(tg.transform, "Baslik");
            baslik.sprite = LogoSprite;
            baslik.preserveAspect = true;
            Yer(baslik.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(1100, 420));
            baslik.gameObject.SetActive(false);

            var kutuIm = Ogeler<Image>(tg.transform, "AltyaziKutu");
            kutuIm.color = new Color32(18, 19, 24, 220);
            Yer(kutuIm.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 110), new Vector2(1500, 130));   // İki satır sığar — fits two lines
            altyaziKutu = kutuIm.gameObject;
            altyazi = Ogeler<Text>(kutuIm.transform, "Altyazi");
            altyazi.font = MetinFont != null ? MetinFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            altyazi.fontSize = 36;
            altyazi.alignment = TextAnchor.MiddleCenter;
            altyazi.color = Color.white;
            Yer(altyazi.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1440, 120));
            altyazi.horizontalOverflow = HorizontalWrapMode.Wrap; altyazi.verticalOverflow = VerticalWrapMode.Overflow;   // Uzun cümle kesilmesin — long lines never get cut
            altyaziKutu.SetActive(false);

            gecIpucu = Ogeler<Text>(tg.transform, "Gec");
            gecIpucu.font = BaslikFont != null ? BaslikFont : altyazi.font;
            gecIpucu.fontSize = 24;
            gecIpucu.alignment = TextAnchor.MiddleRight;
            gecIpucu.color = new Color(1, 1, 1, 0.6f);
            gecIpucu.text = "Geçmek için bir tuşa bas";
            Yer(gecIpucu.rectTransform, new Vector2(1f, 1f), new Vector2(-250, -40), new Vector2(460, 40));

            ses = gameObject.AddComponent<AudioSource>();
            ses.playOnAwake = false;
            ses.spatialBlend = 0f;
            ses.volume = 1f;
        }

        static T Ogeler<T>(Transform ebeveyn, string ad) where T : Graphic
        {
            var go = new GameObject(ad, typeof(RectTransform), typeof(T));
            go.transform.SetParent(ebeveyn, false);
            var g = go.GetComponent<T>();
            g.raycastTarget = false;
            return g;
        }

        static void Tam(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        static void Yer(RectTransform rt, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            rt.anchorMin = rt.anchorMax = capa;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = konum;
            rt.sizeDelta = boyut;
        }
    }
}
