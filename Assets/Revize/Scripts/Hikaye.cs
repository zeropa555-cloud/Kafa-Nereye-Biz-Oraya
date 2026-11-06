// Hikâye modundaki KAFA ile BEDEN konuşmalarını, anlatıcı satırlarını ve bunların ses dosyalarını (önce ekip kaydı, yoksa geçici ses) tutar.
// Holds the story-mode dialogue between KAFA and BEDEN, narrator lines and their audio (team recording first, else placeholder).

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public enum Kim { Anlatici, Kafa, Beden, Ikisi }

    /// <summary>Seslendirilmiş satır: konuşan, ses adı, Türkçe altyazı, İngilizce metin — Voiced line: speaker, clip id, TR subtitle, EN text</summary>
    public readonly struct Replik
    {
        public readonly Kim Kim;
        public readonly string Id, Tr, En;
        public Replik(Kim kim, string id, string tr, string en) { Kim = kim; Id = id; Tr = tr; En = en; }
    }

    public readonly struct Sahne
    {
        public readonly string Dunya;
        public readonly Replik[] Replikler;
        public Sahne(string dunya, Replik[] r) { Dunya = dunya; Replikler = r; }
    }

    /// <summary>Kendi kaydınızı Resources/Hikaye/Kayit/ içine AYNI ADLA koyun; yoksa Gecici çalar (liste: Hikaye_Kayit_Metni.txt) — Same-name override</summary>
    public static class Hikaye
    {
        public static readonly Dictionary<int, Sahne> Sahneler = new Dictionary<int, Sahne>
        {
            [0] = new Sahne("ÇALIŞMA MASASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_01_1", "Hey! Orada kimse var mı? Sayfanın dışından ışık geliyor!", "Hey! Is anyone out there? There's light coming from outside the page!"),
                new Replik(Kim.Beden, "hikaye_01_2", "Buradayım. Ben Beden. Masanın üstündeyim, sen de defterin içindesin.", "I'm here. I'm Beden. I'm standing on the desk, and you're inside the notebook."),
                new Replik(Kim.Kafa, "hikaye_01_3", "Ben de Kafa! Hep bu sayfadan kaçmak istedim ama çizgiler beni bırakmıyor.", "And I'm Kafa! I've always wanted to escape this page, but the lines won't let me go."),
                new Replik(Kim.Beden, "hikaye_01_4", "Lamba yanıyor. Işığa bir kutu koyarsam gölgesi senin sayfana düşer mi?", "The lamp is on. If I put a box in the light, will its shadow fall onto your page?"),
                new Replik(Kim.Kafa, "hikaye_01_5", "Düşer! Senin gölgelerin benim yolum olur. Sen kur, ben yürürüm.", "It will! Your shadows become my roads. You build, I walk."),
                new Replik(Kim.Beden, "hikaye_01_6", "Anlaştık. Kafa nereye...", "Deal. Where Kafa goes..."),
                new Replik(Kim.Ikisi, "hikaye_01_7", "...biz oraya!", "...we follow!"),
            }),
            [4] = new Sahne("MUTFAK", new[]
            {
                new Replik(Kim.Kafa, "hikaye_05_1", "Ne oluyor? Her şey sallanıyor!", "Whoa, what's happening? Everything is shaking!"),
                new Replik(Kim.Beden, "hikaye_05_2", "Biri defteri mutfağa taşıdı. Şimdi tezgâhın üstündeyiz.", "Someone carried the notebook into the kitchen. We're on the counter now."),
                new Replik(Kim.Kafa, "hikaye_05_3", "Sayfama tarçın kokusu sinmiş. Her yer un içinde!", "My page smells like cinnamon. There's flour everywhere!"),
                new Replik(Kim.Beden, "hikaye_05_4", "Burada her şey kocaman: tabaklar, bardaklar, kaşıklar. Adımına dikkat et.", "Everything here is huge. Plates, glasses, spoons. Watch your step."),
                new Replik(Kim.Kafa, "hikaye_05_5", "Parlak bir şey ışığı yansıtıyor. Belki onu bana doğru çevirebilirsin.", "Something shiny is reflecting the light. Maybe you can turn it toward me."),
                new Replik(Kim.Beden, "hikaye_05_6", "Işığı ben hallederim. Sen bana yolu söyle, yeter.", "I'll handle the light. You just tell me the way."),
            }),
            [7] = new Sahne("ÇOCUK ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_08_1", "Aaa! Biri sayfamı boyamış! Her yer kare kare, rengârenk!", "Hey! Someone colored my page! It's all squares and colors!"),
                new Replik(Kim.Beden, "hikaye_08_2", "Küçük kardeş defteri bulmuş. Artık çocuk odasındayız.", "The little one found the notebook. We're in the kids' room now."),
                new Replik(Kim.Kafa, "hikaye_08_3", "Boyalar bazı yolları gizledi. Senin camlarını ben görüyorum, benim platformlarımı da sen.", "The crayons hid some paths. I can see your glass, and you can see my platforms."),
                new Replik(Kim.Beden, "hikaye_08_4", "O zaman ikimiz de kör yürüyeceğiz. Sırayla konuşalım.", "Then we both walk blind. Let's take turns talking."),
                new Replik(Kim.Kafa, "hikaye_08_5", "Bu odada bir saat tıkırdıyor. Her tıkta sayfam titriyor.", "There's a clock ticking in this room. Every tick makes my page tremble."),
                new Replik(Kim.Beden, "hikaye_08_6", "Saati de çözeriz. Yeter ki birbirimizi dinleyelim.", "We'll figure out the clock too. As long as we listen to each other."),
            }),
            [10] = new Sahne("BAHÇE", new[]
            {
                new Replik(Kim.Kafa, "hikaye_11_1", "Brr! Hava soğudu. Defteri bahçede unutmuşlar!", "Brr! It's getting cold. They left the notebook in the garden!"),
                new Replik(Kim.Beden, "hikaye_11_2", "Güneş batıyor. Birazdan senin sayfan da kararacak.", "The sun is setting. Soon your page will go dark."),
                new Replik(Kim.Kafa, "hikaye_11_3", "Karanlıktan korkmam... Galiba. Ama sayfamın köşesinde biri uyuyor.", "I'm not afraid of the dark... I think. But someone is sleeping in the corner of my page."),
                new Replik(Kim.Beden, "hikaye_11_4", "O, eski bir karalama. Çocuk onu silmeyi unutmuş.", "That's an old scribble. The kid forgot to erase it."),
                new Replik(Kim.Kafa, "hikaye_11_5", "Uyanırsa beni yakalar. Bundan sonra fısıldaşalım, tamam mı?", "If it wakes up, it'll catch me. Let's whisper from now on, okay?"),
                new Replik(Kim.Beden, "hikaye_11_6", "Tamam. Feneri ben tutarım. Sen bana yakın dur.", "Okay. I'll hold the flashlight. You stay close."),
            }),
            [13] = new Sahne("BANYO", new[]
            {
                new Replik(Kim.Kafa, "hikaye_banyo_1", "Bu ne? Sayfam ıslandı! Kenarlarım dalgalanıyor!", "What's this? My page got wet! My edges are all wavy!"),
                new Replik(Kim.Beden, "hikaye_banyo_2", "Defteri banyoya bırakmışlar. Küvetin kenarındayız.", "They left the notebook in the bathroom. We're on the edge of the tub."),
                new Replik(Kim.Kafa, "hikaye_banyo_3", "Su mürekkebi eritiyor. Bazı duvarlarım akıp gidiyor!", "Water melts the ink. Some of my walls are running away!"),
                new Replik(Kim.Beden, "hikaye_banyo_4", "Burada bir musluk var. Açarsam senin sayfanda su yükselir.", "There's a faucet here. If I turn it on, the water rises on your page."),
                new Replik(Kim.Kafa, "hikaye_banyo_5", "Ama dikkat et: ben mürekkebim, suya düşersem dağılırım. \"Dur\" dediğimde dur!", "But careful: I'm made of ink, if I fall in I'll wash away. Stop when I say stop!"),
                new Replik(Kim.Beden, "hikaye_banyo_6", "Söz. Sen bana söyle, ben musluğu ayarlarım.", "Promise. You tell me, I'll handle the faucet."),
            }),
            [Ayar.SonSayfa] = new Sahne("SON SAYFA", new[]
            {
                new Replik(Kim.Kafa, "hikaye_14_1", "Masaya geri döndük! İşte son sayfa, benim sayfam.", "We're back on the desk! This is the last page. My page."),
                new Replik(Kim.Beden, "hikaye_14_2", "Buradan bir çıkış var mı? Ben hiç görmedim.", "Is there a way out of here? I've never seen one."),
                new Replik(Kim.Kafa, "hikaye_14_3", "Yol hep buradaydı. Sadece tek başıma göremiyordum.", "The way was always here. I just couldn't see it alone."),
                new Replik(Kim.Beden, "hikaye_14_4", "Öğrendiğimiz her şey burada: gölgeler, camlar, şalterler.", "Everything we've learned is here. Shadows, glass, switches."),
                new Replik(Kim.Kafa, "hikaye_14_5", "Bu kez sayfadan çıkacağım. Gerçek dünyaya, senin yanına.", "This time I'm leaving the page. Into the real world, right next to you."),
                new Replik(Kim.Beden, "hikaye_14_6", "O zaman hadi. Kafa nereye...", "Then let's go. Where Kafa goes..."),
                new Replik(Kim.Ikisi, "hikaye_14_7", "...biz oraya!", "...we follow!"),
            }),
        };

        /// <summary>Son sinematiğinin anlatıcı satırları (Bitis.cs sırayla kullanır) — Narrator lines for the ending (Bitis.cs)</summary>
        public static readonly Replik[] Son =
        {
            new Replik(Kim.Anlatici, "son_1", "Son sayfa da bitti. Ama hikâye burada bitmiyor...", "The last page is done. But the story doesn't end here..."),
            new Replik(Kim.Anlatici, "son_2", "Kafa sayfadan çıkıp gerçek dünyaya adım atıyor!", "Kafa steps into the real world!"),
            new Replik(Kim.Anlatici, "son_3", "Ve sonunda Beden'le buluşuyor.", "And finally, meets Beden."),
            new Replik(Kim.Anlatici, "son_4", "Kafa nereye, biz oraya. Hep birlikte!", "Where Kafa goes, we follow. Together!"),
            new Replik(Kim.Anlatici, "son_5", "Birlikte başardınız!", "You did it, together!"),
            new Replik(Kim.Anlatici, "son_6", "Peki ya bir daha hiç ayrılmasalar?", "But what if they never had to part again?"),
            new Replik(Kim.Anlatici, "son_7", "Artık tek vücut oldular!", "Now they are one!"),
            new Replik(Kim.Anlatici, "son_8", "Mükemmel! Bütün yıldızlar sizin.", "Perfect! Every star is yours."),
            new Replik(Kim.Anlatici, "son_9", "Bütün sonları gördün. Tebrikler!", "You've seen every ending. Well done!"),
        };

        public static bool Var(int bolumNo) => Sahneler.ContainsKey(bolumNo);

        public static string Ad(Kim k) => k == Kim.Kafa ? "KAFA" : k == Kim.Beden ? "BEDEN" : k == Kim.Ikisi ? "KAFA ve BEDEN" : "";

        public static string Renk(Kim k) => k == Kim.Kafa ? "#FF8A3D" : k == Kim.Beden ? "#6AA2FF" : "#FFD54A";

        /// <summary>Bölüm ara sahnesi anlatıcı satırının ses adı — Clip id for a level cutscene line</summary>
        public static string DersId(int bolumNo, int cekim) => $"ders_{KayitNo(bolumNo) + 1:00}_{cekim + 1}";

        /// <summary>Banyo (13-17) sonradan eklendi: Son Sayfa kayıtları hâlâ ders_14_*, Banyo ders_15..19_* — Legacy recording numbers</summary>
        public static int KayitNo(int bolumNo) =>
            bolumNo == Ayar.SonSayfa ? 13 : bolumNo >= 13 && bolumNo < Ayar.SonSayfa ? bolumNo + 1 : bolumNo;

        static readonly Dictionary<string, AudioClip> onbellek = new Dictionary<string, AudioClip>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() => onbellek.Clear();

        /// <summary>Önce ekip kaydı (Kayit), yoksa geçici (Gecici), o da yoksa null — Team recording, else placeholder, else null</summary>
        public static AudioClip Klip(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (onbellek.TryGetValue(id, out var k)) return k;
            k = Resources.Load<AudioClip>("Hikaye/Kayit/" + id);
            if (k == null) k = Resources.Load<AudioClip>("Hikaye/Gecici/" + id);
            onbellek[id] = k;
            return k;
        }

        /// <summary>Ekranda kalma süresi: ses uzunluğu + nefes, ses yoksa okuma süresi — On-screen time: clip length or reading time</summary>
        public static float Sure(string id, string metin, float enAz)
        {
            var k = Klip(id);
            float s = k != null ? k.length + 0.45f : 1.2f + (metin?.Length ?? 0) * 0.055f;
            return Mathf.Max(enAz, s);
        }
    }
}
