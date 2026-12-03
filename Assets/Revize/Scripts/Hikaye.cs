// ============================================================================
// Kafa Nereye Biz Oraya · Hikaye.cs
// Mekanik: Hikâye modundaki KAFA ile BEDEN konuşmalarını (her dünyanın girişi ve yeni bölümlerin
//          hepsi), anlatıcı satırlarını ve bunların ses dosyalarını (önce ekip kaydı, yoksa geçici
//          ses) tutar.
// Neden:   Oyunun hikâyesini (KAFA ve BEDEN'in ilişkisi) bölümler arasında sesli diyalogla taşımak
//          için.
// ============================================================================

// Hikâye modundaki KAFA ile BEDEN konuşmalarını (her dünyanın girişi ve yeni bölümlerin hepsi), anlatıcı satırlarını ve bunların ses dosyalarını (önce ekip kaydı, yoksa geçici ses) tutar.
// Holds the story-mode dialogue between KAFA and BEDEN (every world opening and all new levels), narrator lines and their audio (team recording first, else placeholder).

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
            // Yeni bölümlerin konuşmaları (14-37); 21 Oyun Odası ve 29 Çatı Katı dünya girişleri — New level dialogues (14-37); 21 Playroom and 29 Attic are world openings
            [14] = new Sahne("BANYO", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n14_1", "Duvarlarım damlıyor! Su mürekkebi yiyip bitiriyor.", "My walls are dripping! The water is eating the ink."),
                new Replik(Kim.Beden, "hikaye_n14_2", "İyi ya. Eriyen duvar, açılan yol demek.", "Good. A melted wall is an open road."),
                new Replik(Kim.Kafa, "hikaye_n14_3", "Yeter ki su bana ulaşmasın. Ben de eririm!", "Just don't let the water reach me. I melt too!"),
                new Replik(Kim.Beden, "hikaye_n14_4", "Tıpa suyu boşaltıyor. Sen deyince çekerim.", "The plug drains it. I'll pull it the moment you say."),
            }),
            [15] = new Sahne("BANYO", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n15_1", "Gemiler, eriyen duvarlar, tıpa... hepsi birden mi?", "Ships, melting walls, a plug... everything at once?"),
                new Replik(Kim.Beden, "hikaye_n15_2", "Hepsini tek tek yaptık. Şimdi birlikte yapacağız.", "We've done each of them. Now we do them together."),
                new Replik(Kim.Kafa, "hikaye_n15_3", "O küçük ada, su yükselince batıyor.", "That little island sinks when the water rises."),
                new Replik(Kim.Beden, "hikaye_n15_4", "O zaman orada fazla oyalanma. Bir gözüm muslukta.", "Then don't stay there long. I'll keep one eye on the faucet."),
            }),
            [16] = new Sahne("BANYO", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n16_1", "Bu platformlar minicik! Ayağım bile sığmıyor.", "These platforms are tiny! I can't even fit my foot."),
                new Replik(Kim.Beden, "hikaye_n16_2", "Aynanın önünde bir büyüteç var. Bir şey deneyeyim.", "There's a magnifier by the mirror. Let me try something."),
                new Replik(Kim.Kafa, "hikaye_n16_3", "Vay! Sayfamda dev bir mercek. Altındaki her şey büyüdü!", "Whoa! A giant lens on my page. Everything under it grew!"),
                new Replik(Kim.Beden, "hikaye_n16_4", "Mercekle birlikte ilerle. Uzaklaştırırsam yine küçülürler.", "Move with the lens. If I pull it away, they shrink again."),
            }),
            [17] = new Sahne("BANYO", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n17_1", "İki kapı var. Biri sahte, eminim.", "Two doors. One of them is fake, I just know it."),
                new Replik(Kim.Beden, "hikaye_n17_2", "Altlarında bir şey yazıyor. Okunmayacak kadar küçük.", "Something is written under them. It's too small to read."),
                new Replik(Kim.Kafa, "hikaye_n17_3", "Büyüteci yaklaştır. Biraz yukarı... biraz daha!", "Bring the magnifier closer. Higher... a bit more!"),
                new Replik(Kim.Beden, "hikaye_n17_4", "Yüksek sesle oku. Kapıyı birlikte seçelim.", "Read it out loud. We pick the door together."),
            }),
            [18] = new Sahne("MUTFAK", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n18_1", "Mutfağa geri döndük! Burası sıcacık.", "We're back in the kitchen! It's warm in here."),
                new Replik(Kim.Beden, "hikaye_n18_2", "Ocak yüzünden. Yakınca senin sayfanda buhar yükselir.", "That's the stove. When I light it, steam rises on your page."),
                new Replik(Kim.Kafa, "hikaye_n18_3", "Buhar mı? Üstüne binebilir miyim? Bulut gibi?", "Steam? Can I ride it? Like a cloud?"),
                new Replik(Kim.Beden, "hikaye_n18_4", "Bulut gibi. Yalnız söndürmeden önce bana haber ver.", "Like a cloud. Just tell me before I turn it off."),
            }),
            [19] = new Sahne("MUTFAK", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n19_1", "Sayfamda su birikintileri var! Basarsam akarım.", "Puddles on my page! If I step in, I'll run."),
                new Replik(Kim.Beden, "hikaye_n19_2", "Buzdolabı hemen yanımda. Soğuk hava her şeyi dondurur.", "The fridge is right here. Cold air freezes everything."),
                new Replik(Kim.Kafa, "hikaye_n19_3", "Buz! Buzun üstünde yürüyebilirim. Ama ne kadar?", "Ice! I can walk on ice. But for how long?"),
                new Replik(Kim.Beden, "hikaye_n19_4", "Yedi saniye, sonra kapı kapanıyor. Ben açınca koş.", "Seven seconds, then the door shuts. Run when I open it."),
            }),
            [20] = new Sahne("MUTFAK", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n20_1", "Buzdolabı bir uçta, ocak öbür uçta...", "The fridge at one end, the stove at the other..."),
                new Replik(Kim.Beden, "hikaye_n20_2", "Ben de arada koşturuyorum. Mutfak telaşı!", "And me running between them. Kitchen rush!"),
                new Replik(Kim.Kafa, "hikaye_n20_3", "Önce suyu dondur, sonra buharı yak. Bu sırayla!", "First freeze the water, then light the steam. In that order!"),
                new Replik(Kim.Beden, "hikaye_n20_4", "Anladım. Sen geri say, ben koşarım.", "Got it. Count down for me, I'll sprint."),
            }),
            [21] = new Sahne("OYUN ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n21_1", "Balonlar, bloklar, bir müzik kutusu... Neredeyiz biz?", "Balloons, blocks, a music box... Where are we?"),
                new Replik(Kim.Beden, "hikaye_n21_2", "Oyun odasındayız. Biri defteri oyuncak rafına bırakmış.", "The playroom. Someone left the notebook on the toy shelf."),
                new Replik(Kim.Kafa, "hikaye_n21_3", "Buradaki her oyuncağın sayfamda bir ikizi var!", "Every toy in here has a twin on my page!"),
                new Replik(Kim.Beden, "hikaye_n21_4", "O zaman her oyuncak bir bulmaca. Bak, kocaman bir terazi.", "Then every toy is a puzzle. Look, a giant scale."),
                new Replik(Kim.Kafa, "hikaye_n21_5", "Ağır kefe iner, hafif kefe çıkar. Bunu biliyorum!", "Heavy side goes down, light side goes up. I know this one!"),
                new Replik(Kim.Beden, "hikaye_n21_6", "O zaman kutuları nereye koyacağımı sen söyle. Hadi oynayalım.", "Then you tell me where to put the boxes. Let's play."),
            }),
            [22] = new Sahne("OYUN ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n22_1", "Sayfamda yelkenli küçük arabalar var.", "There are little sailboat carts on my page."),
                new Replik(Kim.Beden, "hikaye_n22_2", "Burada da kocaman bir vantilatör. Sağa sola çevirebiliyorum.", "And a huge fan over here. I can turn it left and right."),
                new Replik(Kim.Kafa, "hikaye_n22_3", "Yani rüzgâr nereye eserse arabam oraya mı gider?", "So wherever the wind blows, my cart goes?"),
                new Replik(Kim.Beden, "hikaye_n22_4", "Aynen öyle. Sıkı tutun, açıyorum.", "Exactly. Hold on tight, I'm switching it on."),
            }),
            [23] = new Sahne("OYUN ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n23_1", "Duyuyor musun? Minik bir melodi.", "Do you hear that? A tiny melody."),
                new Replik(Kim.Beden, "hikaye_n23_2", "Eski bir müzik kutusu. Kolunu çevirince çalıyor.", "It's an old music box. The handle turns the tune."),
                new Replik(Kim.Kafa, "hikaye_n23_3", "Sayfamdaki notalar da onunla inip kalkıyor!", "The notes on my page jump up and down with it!"),
                new Replik(Kim.Beden, "hikaye_n23_4", "O zaman doğru notada dururuz. Sen 'şimdi' de.", "Then we stop on the right note. Say when."),
            }),
            [24] = new Sahne("OYUN ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n24_1", "Sayfam neden şövalede? Sallanıyor!", "Why is my page on an easel? It's wobbling!"),
                new Replik(Kim.Beden, "hikaye_n24_2", "Şövaleyi çevirirsem bütün dünyan tepetaklak olur.", "If I flip the easel, your whole world turns upside down."),
                new Replik(Kim.Kafa, "hikaye_n24_3", "Tepetaklak mı? Yani tavanda mı yürüyeceğim?", "Upside down? So I walk on the ceiling?"),
                new Replik(Kim.Beden, "hikaye_n24_4", "Zemin, tavan, yine zemin. Her atlayıştan önce haber ver.", "Floor, ceiling, floor again. Warn me before each jump."),
            }),
            [25] = new Sahne("OYUN ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n25_1", "Kalemim burada çizmiyor. Sayfa çok kaygan.", "My pencil won't draw here. The page is too slippery."),
                new Replik(Kim.Beden, "hikaye_n25_2", "Kalemlikte üç dev kalem var. Sarı, mavi ve kahverengi.", "There are three giant pens in the cup. Yellow, blue and brown."),
                new Replik(Kim.Kafa, "hikaye_n25_3", "Sarı zıplatır, mavi kaydırır, kahverengi büyür. Rengi ben seçerim.", "Yellow bounces, blue slides, brown grows. I'll pick the color."),
                new Replik(Kim.Beden, "hikaye_n25_4", "Sen seç, ben uzatayım. Takım işi.", "You pick, I hand it over. Teamwork."),
            }),
            [26] = new Sahne("OYUN ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n26_1", "O bir sapan mı? Kocaman bir sapan mı?", "Is that a slingshot? A giant slingshot?"),
                new Replik(Kim.Beden, "hikaye_n26_2", "Evet. Ne kadar çekersem o kadar uzağa uçarsın.", "It is. The further I pull, the further you fly."),
                new Replik(Kim.Kafa, "hikaye_n26_3", "İlk seferde yavaş ol lütfen. Ben kâğıttanım!", "Gently at first, please. I'm made of paper!"),
                new Replik(Kim.Beden, "hikaye_n26_4", "Önce yavaş, sonra tam güç. Hazır mısın?", "Gently first, then full power. Ready?"),
            }),
            [27] = new Sahne("OYUN ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n27_1", "Dev dominolar! Biri de yere düşmüş.", "Giant dominoes! And one of them is lying on the floor."),
                new Replik(Kim.Beden, "hikaye_n27_2", "Onu dikip itersem hepsi sırayla devrilir.", "If I set it up and push, they all fall in a row."),
                new Replik(Kim.Kafa, "hikaye_n27_3", "Her biri sayfamda bir köprü parçası açıyor. Ama sadece bir anlığına!", "Each one opens a piece of bridge on my page. But only for a moment!"),
                new Replik(Kim.Beden, "hikaye_n27_4", "O zaman ilk tıkı duyduğun an koş.", "Then run the moment you hear the first click."),
            }),
            [28] = new Sahne("OYUN ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n28_1", "Sayfamda balonlu bir sepet var.", "There's a basket with a balloon on my page."),
                new Replik(Kim.Beden, "hikaye_n28_2", "Burada da bir pompa var. Her basışta balon biraz şişiyor.", "And a pump over here. Every push fills the balloon a bit."),
                new Replik(Kim.Kafa, "hikaye_n28_3", "Ama tavanda bir iğne var. Fazla abartma!", "But there's a needle on the ceiling. Don't overdo it!"),
                new Replik(Kim.Beden, "hikaye_n28_4", "O zaman bana 'biraz daha' ya da 'dur' de. Seni dinliyorum.", "Then tell me 'more' or 'stop'. I'm listening."),
            }),
            [29] = new Sahne("ÇATI KATI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n29_1", "Hapşu! Burada her şey toz içinde.", "Achoo! Everything here is covered in dust."),
                new Replik(Kim.Beden, "hikaye_n29_2", "Çatı katı. Defteri eski eşyalarla bir kutuya koymuşlar.", "The attic. The notebook was put in a box with old things."),
                new Replik(Kim.Kafa, "hikaye_n29_3", "Karanlık. Sayfam zar zor görünüyor.", "It's dark. My page is barely visible."),
                new Replik(Kim.Beden, "hikaye_n29_4", "Yukarıda bir çatı penceresi var. Kolunu çevirirsem ışık girer.", "There's a skylight up there. If I turn the handle, light comes in."),
                new Replik(Kim.Kafa, "hikaye_n29_5", "Sayfamdaki tahtalar sadece ışıkta sağlam. Yavaş yavaş lütfen.", "The boards on my page only hold in the light. Slowly, please."),
                new Replik(Kim.Beden, "hikaye_n29_6", "Adım adım. Şimdiye kadar yaptığımız her şey gibi.", "Step by step. Like everything we've done so far."),
            }),
            [30] = new Sahne("ÇATI KATI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n30_1", "Eski bir sandık! İçinde ne var?", "An old chest! What's inside?"),
                new Replik(Kim.Beden, "hikaye_n30_2", "Bir kutu, bir bavul ve birkaç kitap.", "A box, a suitcase and some books."),
                new Replik(Kim.Kafa, "hikaye_n30_3", "Sayfamda aynı anda sadece biri durabiliyor.", "Only one of them can be on my page at a time."),
                new Replik(Kim.Beden, "hikaye_n30_4", "O zaman sıradakinin hangisi olduğunu söyle. Ben değiştiririm.", "Then tell me which one comes next. I'll swap them."),
            }),
            [31] = new Sahne("ÇATI KATI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n31_1", "Sayfamda iki asansör var, aynı ipe bağlı.", "Two lifts on my page, tied to the same rope."),
                new Replik(Kim.Beden, "hikaye_n31_2", "Makara duvarda. Biri çıkınca öbürü iniyor.", "The reel is on the wall. When one goes up, the other comes down."),
                new Replik(Kim.Kafa, "hikaye_n31_3", "Yani hem sarmak hem bırakmak işe yarıyor. Akıllıca!", "So winding and unwinding both help. Clever!"),
                new Replik(Kim.Beden, "hikaye_n31_4", "Hangi asansörde olduğunu söyle. Gerisini ben hallederim.", "Tell me which lift you're on. I'll do the rest."),
            }),
            [32] = new Sahne("ÇOCUK ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n32_1", "Bu sayfa tuhaf. Yarısı öbür yarısına yetişmiyor.", "This page is weird. Half of it doesn't reach the other half."),
                new Replik(Kim.Beden, "hikaye_n32_2", "Yerde dev bir masal kitabı var. Sayfası katlanıyor.", "There's a giant storybook on the floor. Its page folds."),
                new Replik(Kim.Kafa, "hikaye_n32_3", "Sen kendininkini katlarsan... benimki de mi katlanır?", "If you fold yours... mine folds too?"),
                new Replik(Kim.Beden, "hikaye_n32_4", "Görelim bakalım. Kıpırdama, katlıyorum!", "Let's find out. Hold still, here comes the fold!"),
            }),
            [33] = new Sahne("ÇATI KATI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n33_1", "Tak, tak, çın! Bu ses ne?", "Clack, clack, ding! What's that sound?"),
                new Replik(Kim.Beden, "hikaye_n33_2", "Eski bir daktilo. Her tuş sayfana bir harf basıyor.", "An old typewriter. Every key prints a letter on your page."),
                new Replik(Kim.Kafa, "hikaye_n33_3", "Yani yolumu harf harf sen mi yazıyorsun?", "So you're writing my road, letter by letter?"),
                new Replik(Kim.Beden, "hikaye_n33_4", "Her sütuna tek harf. Benimle birlikte heceleyelim.", "One letter per column. Spell it with me."),
            }),
            [34] = new Sahne("BAHÇE", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n34_1", "Miyav mı? Bahçede bir kedi var!", "Meow? There's a cat in the garden!"),
                new Replik(Kim.Beden, "hikaye_n34_2", "Bir de saksıları devirmeye bayılıyor.", "And it loves knocking over flowerpots."),
                new Replik(Kim.Kafa, "hikaye_n34_3", "Asma saksılarım o saksılara bağlı. Onlar düşerse ben de düşerim!", "My hanging pots are tied to those pots. If they fall, I fall!"),
                new Replik(Kim.Beden, "hikaye_n34_4", "Bende bir yün yumağı var. Onu oyalayalım.", "I've got a ball of yarn. Let's keep it busy."),
            }),
            [35] = new Sahne("ÇALIŞMA MASASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n35_1", "Kar! Sayfama kar yağıyor!", "Snow! It's snowing on my page!"),
                new Replik(Kim.Beden, "hikaye_n35_2", "Kar küresi yüzünden. Her salladığımda daha çok kar yağıyor.", "That's the snow globe. Every time I shake it, more snow falls."),
                new Replik(Kim.Kafa, "hikaye_n35_3", "Kar yığınlarının üstünde yürüyebiliyorum. Ama lambanın altındakiler eriyor.", "I can walk on the snow piles. But under the lamp they melt."),
                new Replik(Kim.Beden, "hikaye_n35_4", "O zaman lazım olunca lambayı kapatırım. Sen seslen yeter.", "Then I'll switch the lamp off when you need it. Just shout."),
            }),
            [36] = new Sahne("ÇOCUK ODASI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n36_1", "Çuf çuf! Sayfamdan bir tren geçiyor!", "Choo choo! A train is crossing my page!"),
                new Replik(Kim.Beden, "hikaye_n36_2", "Oyuncak tren seti. Makasları ben yönetiyorum.", "It's the toy train set. I control the switches."),
                new Replik(Kim.Kafa, "hikaye_n36_3", "Yani sayfamdaki vagon senin raylarını mı izliyor?", "So the wagon on my page follows your tracks?"),
                new Replik(Kim.Beden, "hikaye_n36_4", "Doğru. Ama ikinci makas yaylı, geri dönüyor. Çabuk ol.", "Right. But the second switch springs back. Be quick."),
            }),
            [37] = new Sahne("ÇATI KATI", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n37_1", "Sayfam sürekli değişiyor! Bir orman, şimdi deniz...", "My page keeps changing! A forest, now the sea..."),
                new Replik(Kim.Beden, "hikaye_n37_2", "Burada bir slayt makinesi var. Ne gösterirse sayfan o olur.", "There's a slide projector here. Whatever it shows, your page becomes."),
                new Replik(Kim.Kafa, "hikaye_n37_3", "O zaman sadece o manzaranın platformları mı gerçek?", "Then only that landscape's platforms are real?"),
                new Replik(Kim.Beden, "hikaye_n37_4", "Evet. Hangi slayt lazımsa söyle, ben tıklarım.", "Yes. Tell me which slide you need, I'll click."),
            }),
            [38] = new Sahne("BAHÇE", new[]
            {
                new Replik(Kim.Kafa, "hikaye_n38_1", "Sayfamın altında dört minik filiz var. Kuru kuru duruyorlar.", "There are four tiny sprouts at the bottom of my page. They look so dry."),
                new Replik(Kim.Beden, "hikaye_n38_2", "Burada da dört fasulye tarhı var. Bir de sulama kovası.", "There are four bean beds here too. And a watering can."),
                new Replik(Kim.Kafa, "hikaye_n38_3", "Sularsan sırıklar büyür, ben de yapraklardan yukarı tırmanırım!", "If you water them, the stalks grow and I climb up the leaves!"),
                new Replik(Kim.Beden, "hikaye_n38_4", "Kovada iki su var. Sıradakini sen söyle, ben dolduruyorum.", "The can holds two pours. You call the next one, I'll keep it filled."),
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
