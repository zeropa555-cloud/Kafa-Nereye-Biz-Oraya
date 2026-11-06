// Her bölümün başındaki kısa sinematik ara sahneyi oynatır: kamera önce BEDEN'in odasını, sonra KAFA'nın sayfasını gezer, altyazılar ne yapılacağını anlatır.
// Plays the short cinematic at the start of each level: the camera tours BEDEN's room then KAFA's page while subtitles explain the goal.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Bir tuş ikisi için de geçer; her bilgisayar kendi kamerasında oynatır — One key skips for both; each PC plays it on its own camera</summary>
    public class AraSahne : MonoBehaviour
    {
        public static bool Aktif { get; private set; }

        struct Cekim
        {
            public bool Uc;
            public Vector3 Konum, Bakis;
            public string Yazi;
            public Cekim(bool uc, Vector3 konum, Vector3 bakis, string yazi) { Uc = uc; Konum = konum; Bakis = bakis; Yazi = yazi; }
        }

        // 2D çekimlerde Bakis kullanılmaz (kamera sayfaya düz bakar) — Bakis unused in 2D shots (camera faces the page)
        static readonly Cekim[][] Bolumler =
        {
            new[]
            {
                new Cekim(true,  new Vector3(-4f, 12f, 37f),  new Vector3(20f, 0f, 53f),    "Burası BEDEN'in odası: dev bir masanın üstü."),
                new Cekim(true,  new Vector3(9f, 6.5f, 49f),  new Vector3(15.5f, 0.5f, 58f), "Lambanın ışığındaki kutular sayfaya gölge düşürür."),
                new Cekim(false, new Vector3(17f, 3.2f, -17f), Vector3.zero,               "Burası KAFA'nın sayfası. Kırmızı duvarı gölge basamaklarıyla aşın."),
                new Cekim(false, new Vector3(36f, 2.6f, -13f), Vector3.zero,               "Boşluğa kalemle köprü çizin. Şalter, odadaki kapıyı açar."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(195f, 8f, 39f),  new Vector3(220f, 0f, 50f),   "Cam köprü: sahte camlara basan aşağı düşer."),
                new Cekim(true,  new Vector3(214f, 4.5f, 43f), new Vector3(240f, 0f, 50f),  "Sahte camları yalnızca KAFA görür; yolu o tarif eder."),
                new Cekim(false, new Vector3(220f, 3.5f, -24f), Vector3.zero,              "Sayfada köprü yok. KAFA, kutunun gölgesine binerek karşıya geçer."),
                new Cekim(false, new Vector3(241f, 2.6f, -13f), Vector3.zero,              "İkiniz de kendi çıkışınıza ulaşın."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(399f, 6f, 41f),  new Vector3(421.7f, 3.5f, 50f), "Kutuyu karşıdaki hedefe fırlatın: sayfadaki duvar kalkar."),
                new Cekim(true,  new Vector3(413f, 4f, 45f),  new Vector3(421.7f, 3.5f, 50f), "E tuşunu ne kadar uzun basılı tutarsanız atış o kadar güçlü olur."),
                new Cekim(false, new Vector3(429f, 3.4f, -21f), Vector3.zero,               "Boşluktaki gizli platformları yalnızca BEDEN görür."),
                new Cekim(false, new Vector3(447f, 2.6f, -13f), Vector3.zero,               "İkiniz de kendi çıkışınıza ulaşın."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(596f, 9f, 38f),   new Vector3(612f, 1f, 57f),   "Kutular yalnızca yerde durmaz: F tuşuyla havada da sabitlenir."),
                new Cekim(true,  new Vector3(606f, 4f, 50f),   new Vector3(614f, 2f, 58f),   "Havadaki kutunun gölgesi de sayfada havada durur."),
                new Cekim(false, new Vector3(612f, 4.5f, -19f), Vector3.zero,               "Kayalığa zıplayarak çıkılmaz. Gölgelerle merdiven kurun."),
                new Cekim(false, new Vector3(630f, 6.5f, -13f), Vector3.zero,               "Çıkış kapısı en tepede."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(800f, 8f, 39f),   new Vector3(818f, 0f, 55f),   "Kapıyı KAFA açar, plakaya kutuyu BEDEN koyar."),
                new Cekim(true,  new Vector3(818f, 4f, 44f),   new Vector3(826f, 0f, 50f),   "Sarı plaka, sayfadaki kırmızı duvarı kaldırır."),
                new Cekim(false, new Vector3(809f, 3.5f, -17f), Vector3.zero,               "Önce sen onu geçir, sonra o seni geçirsin."),
                new Cekim(false, new Vector3(832f, 2.6f, -14f), Vector3.zero,               "Duvarın ardındaki boşluğa kalemle köprü çizin."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1003f, 4f, 41f),  new Vector3(1015f, 1.5f, 44f), "Fenerin ışığı aynaya çarpar, yansıyıp duvara düşer."),
                new Cekim(true,  new Vector3(1012f, 5f, 40f),  new Vector3(1016f, 1.5f, 58f), "BEDEN, aynanın sağına ya da soluna tıklayarak ışığı çevirir."),
                new Cekim(false, new Vector3(1016f, 4f, -22f), Vector3.zero,                "Sayfada kalem tutmaz: ışığın düştüğü yer KAFA'nın köprüsü olur."),
                new Cekim(false, new Vector3(1031f, 2.6f, -13f), Vector3.zero,              "Karşıdaki şaltere basın, BEDEN'in kapısı açılsın."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1200f, 9f, 38f),  new Vector3(1220f, 0f, 57f),  "Uzun bir oda, iki kutu ve boydan boya ışık."),
                new Cekim(false, new Vector3(1212f, 3f, -18f), Vector3.zero,                "Kenarlara kalemle köprü çizilebilir. Mürekkebi idareli kullanın."),
                new Cekim(false, new Vector3(1220f, 3f, -18f), Vector3.zero,                "Ortada kalem tutmaz. Gölgelerden atlayarak geçin."),
                new Cekim(false, new Vector3(1237f, 2.6f, -13f), Vector3.zero,              "Karşıya geçen kazanır, düşen baştan başlar."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1396f, 7f, 40f),  new Vector3(1418f, 0f, 50f),  "Yine cam köprü. Sahte camları KAFA görür."),
                new Cekim(false, new Vector3(1419f, 3f, -22f), Vector3.zero,                "Sayfada gizli platformlar var. Onları da BEDEN görür."),
                new Cekim(false, new Vector3(1412f, 2f, -14f), Vector3.zero,                "İkiniz de kör yürüyorsunuz. Sırayla yol tarif edin."),
                new Cekim(true,  new Vector3(1430f, 3f, 44f),  new Vector3(1440f, 0f, 50f),  "Acele etmeyin, birbirinizi bekleyin."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1598f, 7f, 40f),  new Vector3(1606f, 1.5f, 56f), "BEDEN'in kapısını yine KAFA açar."),
                new Cekim(true,  new Vector3(1614f, 4f, 46f),  new Vector3(1632.7f, 5.5f, 50f), "Hedef bu kez çok yüksekte. Yukarı nişan alın."),
                new Cekim(false, new Vector3(1606f, 3f, -15f), Vector3.zero,                "KAFA, BEDEN geçene kadar şalterden inmemeli."),
                new Cekim(false, new Vector3(1630f, 3f, -16f), Vector3.zero,                "Duvar kalkınca boşluğa kalemle köprü çizin."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(2004f, 4f, 42f),  new Vector3(2020f, 1.6f, 60f), "Odadaki saat, sayfadaki zamanı durdurur. Ama yalnızca 4 saniyeliğine."),
                new Cekim(false, new Vector3(2015f, 3f, -16f), Vector3.zero,                "Silgiler göz açıp kapayıncaya kadar gidip gelir. Silgiye değen başa döner."),
                new Cekim(false, new Vector3(2029f, 1f, -20f), Vector3.zero,                "Platformlar inip çıkar. Tepedeyken \"şimdi!\" deyin."),
                new Cekim(true,  new Vector3(2016f, 2f, 54f),  new Vector3(2020f, 1.8f, 60f), "Yelkovan sarı çizgideyken platformlar da tepededir."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(2200f, 5f, 41f),  new Vector3(2210f, 0.8f, 58f), "Kırmızı kutu bir mıknatıs. Onu duvardaki demir şeride yaklaştırın."),
                new Cekim(false, new Vector3(2212f, 2.5f, -18f), Vector3.zero,              "Sayfadaki demir platformlar mıknatısın peşinden kayar."),
                new Cekim(true,  new Vector3(2212f, 4f, 48f),  new Vector3(2218f, 1.5f, 58f), "Kitaplık yolu kesiyor: mıknatısı uzaklaştırınca platform yerinde kalır."),
                new Cekim(false, new Vector3(2226f, 2.6f, -16f), Vector3.zero,              "Birinci platformdan ikinciye, oradan da yüksek kayalığa zıplayın."),
            },
            new[]
            {
                new Cekim(false, new Vector3(2412f, 3f, -20f), Vector3.zero,               "Sayfanın ışığı söndü. KAFA artık hiçbir şey göremiyor."),
                new Cekim(true,  new Vector3(2404f, 4f, 42f),  new Vector3(2414f, 1.2f, 58f), "BEDEN'in feneri nereye bakarsa sayfanın orası aydınlanır."),
                new Cekim(true,  new Vector3(2424f, 3.5f, 48f), new Vector3(2430f, 1.4f, 56f), "Dolaplar ışığı keser. BEDEN yer değiştirmeli."),
                new Cekim(false, new Vector3(2433f, 2.6f, -14f), Vector3.zero,             "Silgiler karanlıkta saklanır. Işık olmadan atlamayın!"),
            },
            new[]
            {
                new Cekim(false, new Vector3(2621f, 6f, -16f), Vector3.zero,                "Şşşt! Sayfada bir bekçi uyuyor."),
                new Cekim(true,  new Vector3(2606f, 3f, 44f),  new Vector3(2610f, 2.2f, 59.9f), "Gürültü ölçeği dolarsa bekçi uyanır, KAFA başa döner."),
                new Cekim(true,  new Vector3(2614f, 4f, 42f),  new Vector3(2620f, 0.5f, 52f), "Duvarın üstünden zıplamak gürültü yapar. Etrafından dolaşın."),
                new Cekim(false, new Vector3(2630f, 2.6f, -14f), Vector3.zero,              "Fısıldaşın. Boşluğa kalemle köprü çizmek sessizdir."),
            },
            // 14-16: Banyo — Bathroom
            new[]
            {
                new Cekim(true,  new Vector3(2800f, 5f, 43f),  new Vector3(2808f, 1.2f, 58.5f), "Banyodayız. BEDEN, küvetin başındaki musluğu açıp kapatır."),
                new Cekim(false, new Vector3(2813f, 1.5f, -20f), Vector3.zero,              "Musluk açılınca sayfada su yükselir, kâğıt gemiler de onunla."),
                new Cekim(false, new Vector3(2826f, 5f, -16f), Vector3.zero,                "Raf gemi hizasına gelince atlayın. KAFA \"DUR!\" desin."),
                new Cekim(false, new Vector3(2810f, -1f, -15f), Vector3.zero,               "KAFA mürekkepten: suyun altında kalırsa başa döner."),
            },
            new[]
            {
                new Cekim(false, new Vector3(3020f, 0f, -21f), Vector3.zero,                "Bu duvarlar mürekkepten: su değince erirler."),
                new Cekim(true,  new Vector3(3003f, 5f, 43f),  new Vector3(3016f, 1f, 58.5f), "Musluk suyu yükseltir, küvetin öbür ucundaki tıpa boşaltır."),
                new Cekim(false, new Vector3(3000f, 3.5f, -14f), Vector3.zero,              "KAFA kulede beklesin. Su oraya çıkamaz."),
                new Cekim(false, new Vector3(3030f, -1f, -15f), Vector3.zero,               "Su inince şaltere basın: BEDEN'in kapısı açılır."),
            },
            new[]
            {
                new Cekim(false, new Vector3(3214f, 1f, -21f), Vector3.zero,                "Son banyo bölümü: gemiler, eriyen duvar ve tıpa bir arada."),
                new Cekim(true,  new Vector3(3214f, 5f, 43f),  new Vector3(3232f, 0f, 50f),   "Kutuyu sarı plakaya koyun: sayfadaki kırmızı duvar kalkar."),
                new Cekim(false, new Vector3(3224f, 4f, -16f), Vector3.zero,                "Ortadaki adacık su yükselince batar. KAFA'yı orada fazla bekletmeyin!"),
                new Cekim(false, new Vector3(3240f, 6f, -16f), Vector3.zero,                "Son gemiyle uçurumun hizasına çıkıp kapıya atlayın."),
            },
            // 17-18: Büyüteç (banyo) — Magnifier (bathroom)
            new[]
            {
                new Cekim(true,  new Vector3(3400f, 5f, 43f),  new Vector3(3412f, 1.5f, 59.5f), "Banyo aynasının önünde bir büyüteç var."),
                new Cekim(false, new Vector3(3418f, 1f, -18f), Vector3.zero,                "Minik platformların üstünde durulmaz. Büyüteç onları büyütür."),
                new Cekim(true,  new Vector3(3412f, 4f, 47f),  new Vector3(3418f, 1.5f, 59.9f), "Büyüteci aynaya yaklaştırın: mercek sayfada belirir."),
                new Cekim(false, new Vector3(3428f, 1f, -15f), Vector3.zero,                "Büyüteç uzaklaşınca platformlar küçülür. Yavaş olun!"),
            },
            new[]
            {
                new Cekim(false, new Vector3(3620f, -1f, -22f), Vector3.zero,               "İki yol var: biri sahte bir kapıya çıkıyor."),
                new Cekim(false, new Vector3(3608f, -1f, -12f), Vector3.zero,               "Doğru yolu minik yazı söylüyor; çıplak gözle okunmaz."),
                new Cekim(true,  new Vector3(3606f, 3f, 46f),  new Vector3(3612f, 2.6f, 59.9f), "Yukarı bakarak tutarsanız mercek de yukarı çıkar."),
                new Cekim(false, new Vector3(3640f, 1.5f, -15f), Vector3.zero,              "Doğru kapının önündeki şalter BEDEN'in kapısını açar."),
            },
            // 19-21: Mutfak (ocak ve buzdolabı) — Kitchen (stove and fridge)
            new[]
            {
                new Cekim(true,  new Vector3(4006f, 5f, 44f),  new Vector3(4014f, 1.2f, 58f),  "Mutfaktayız. BEDEN, ocağın önündeki düğmeyle ateşi yakar."),
                new Cekim(false, new Vector3(4012f, 3f, -18f), Vector3.zero,                "Ocak yanınca sayfadaki ızgaralardan buhar yükselir."),
                new Cekim(false, new Vector3(4022f, 7f, -20f), Vector3.zero,                "Buhar KAFA'yı yukarı taşır. Tepede süzülürken yana atlayın."),
                new Cekim(false, new Vector3(4034f, 11f, -16f), Vector3.zero,               "Ocak sönerse buhar da biter: KAFA rafa varmadan söndürmeyin!"),
            },
            new[]
            {
                new Cekim(false, new Vector3(4222f, 1f, -22f), Vector3.zero,                "Sayfada iki su birikintisi var. KAFA suya basarsa mürekkebi akar."),
                new Cekim(true,  new Vector3(4220f, 5f, 46f),  new Vector3(4228f, 2f, 58.4f),  "BEDEN buzdolabını açınca sayfadaki su donar."),
                new Cekim(true,  new Vector3(4226f, 3f, 52f),  new Vector3(4228f, 2.4f, 57.5f), "Buzdolabı 7 saniye sonra kendiliğinden kapanır."),
                new Cekim(false, new Vector3(4230f, 1f, -16f), Vector3.zero,                "Buz kapanınca biraz sonra erir. Acele edin!"),
            },
            new[]
            {
                new Cekim(true,  new Vector3(4418f, 7f, 40f),  new Vector3(4418f, 1f, 58f),    "Buzdolabı bir uçta, ocak öbür uçta."),
                new Cekim(false, new Vector3(4414f, 1f, -16f), Vector3.zero,                "Önce su donsun, KAFA ortadaki zemine geçsin."),
                new Cekim(true,  new Vector3(4426f, 4f, 46f),  new Vector3(4432f, 1.2f, 58f),  "Sonra BEDEN ocağa koşsun."),
                new Cekim(false, new Vector3(4430f, 7f, -20f), Vector3.zero,                "Buhar çıkınca KAFA rafa yükselir. İkiniz de çıkışa!"),
            },
            // 22: Oyun Odası, terazi — Playroom, scale
            new[]
            {
                new Cekim(true,  new Vector3(4608f, 6f, 42f),  new Vector3(4616f, 1.5f, 57f),  "Oyun odasındayız. Ortada kocaman bir terazi var."),
                new Cekim(false, new Vector3(4612f, 2f, -20f), Vector3.zero,                "Terazi sayfadaki iki platformu taşıyor."),
                new Cekim(true,  new Vector3(4612f, 4f, 48f),  new Vector3(4616f, 1f, 57f),    "Ağır kefe iner, hafif kefe çıkar."),
                new Cekim(false, new Vector3(4618f, 4f, -22f), Vector3.zero,                "Duvarı aşmak için platformu yükseltin, sonra kutuları öbür kefeye taşıyın."),
            },
            // 23: Oyun Odası, vantilatör — Playroom, fan
            new[]
            {
                new Cekim(true,  new Vector3(4810f, 5f, 44f),  new Vector3(4818f, 2.6f, 57f),  "Odada kocaman bir vantilatör var."),
                new Cekim(false, new Vector3(4814f, 2f, -20f), Vector3.zero,                "Sayfada yelkenli arabalar rayda bekliyor."),
                new Cekim(true,  new Vector3(4818f, 3f, 50f),  new Vector3(4818f, 3f, 57f),    "Vantilatör nereye eserse arabalar oraya gider."),
                new Cekim(false, new Vector3(4846f, 3f, -20f), Vector3.zero,                "Son boşluğu ancak arkadan esen rüzgârla atlarsın."),
            },
            // 24: Oyun Odası, müzik kutusu — Playroom, music box
            new[]
            {
                new Cekim(true,  new Vector3(5010f, 4f, 46f),  new Vector3(5018f, 1.2f, 57f),  "Odada eski bir müzik kutusu var."),
                new Cekim(true,  new Vector3(5020f, 2.5f, 52f), new Vector3(5017f, 1f, 57f),   "Kolu çevirdikçe melodi çalıyor."),
                new Cekim(false, new Vector3(5016f, 4f, -20f), Vector3.zero,                "Sayfadaki notalar melodiyle iner kalkar."),
                new Cekim(false, new Vector3(5030f, 6f, -20f), Vector3.zero,                "Doğru anda durun, notalardan rafa tırmanın."),
            },
            // 25: Oyun Odası, ters yer çekimi — Playroom, reverse gravity
            new[]
            {
                new Cekim(true,  new Vector3(5212f, 3.5f, 47f), new Vector3(5218f, 2.4f, 57f),  "Şövalede kocaman bir defter duruyor."),
                new Cekim(false, new Vector3(5214f, 4.5f, -20f), Vector3.zero,               "Sayfanın hem zemini hem tavanı var."),
                new Cekim(true,  new Vector3(5218f, 2.6f, 52f), new Vector3(5218f, 2.5f, 57f),  "Defter ters dönerse yer çekimi de döner."),
                new Cekim(false, new Vector3(5240f, 4.5f, -20f), Vector3.zero,               "Boşlukları tavandan ve zeminden sırayla geçin."),
            },
            // 26: Oyun Odası, renkli kalemler — Playroom, coloured pens
            new[]
            {
                new Cekim(true,  new Vector3(5414f, 3f, 48f),  new Vector3(5418f, 1.6f, 57f),  "Kalemlikte üç dev kalem duruyor."),
                new Cekim(true,  new Vector3(5420f, 2.2f, 53f), new Vector3(5418f, 2f, 57f),    "Sarı zıplatır, mavi kaydırır, kahverengi büyür."),
                new Cekim(false, new Vector3(5418f, 4f, -22f), Vector3.zero,                "Bu sayfada düz kalem çizmez."),
                new Cekim(false, new Vector3(5458f, 6f, -22f), Vector3.zero,                "Her engel için doğru rengi seçin."),
            },
            // 27: Oyun Odası, sapan — Playroom, slingshot
            new[]
            {
                new Cekim(true,  new Vector3(5612f, 3.5f, 47f), new Vector3(5618f, 2.2f, 57f),  "Odanın ortasında dev bir sapan var."),
                new Cekim(true,  new Vector3(5619f, 2.6f, 52f), new Vector3(5618f, 2.8f, 57f),  "Lastik ne kadar gerilirse o kadar uzağa atar."),
                new Cekim(false, new Vector3(5612f, 3f, -20f), Vector3.zero,                "KAFA sayfadaki sapanın önünde durursa fırlar."),
                new Cekim(false, new Vector3(5632f, 4f, -22f), Vector3.zero,                "Önce az, sonra çok gerin."),
            },
            // 28: Oyun Odası, domino — Playroom, domino
            new[]
            {
                new Cekim(true,  new Vector3(5806f, 4f, 48f),  new Vector3(5818f, 1.2f, 56f),  "Keçe minderde dev dominolar dizili."),
                new Cekim(true,  new Vector3(5818f, 2.2f, 50f), new Vector3(5821f, 0.4f, 53f),  "Bir taş yere düşmüş."),
                new Cekim(false, new Vector3(5822f, 3f, -22f), Vector3.zero,                "Devrilen her taş sayfada bir köprü parçası açar."),
                new Cekim(false, new Vector3(5830f, 3f, -22f), Vector3.zero,                "Ama köprü uzun sürmez: koşun!"),
            },
            // 29: Oyun Odası, balon — Playroom, balloon
            new[]
            {
                new Cekim(true,  new Vector3(6010f, 3f, 48f),  new Vector3(6016f, 1.2f, 56f),  "Odada bir pompa ve sönük bir balon var."),
                new Cekim(false, new Vector3(6010f, 4f, -20f), Vector3.zero,                "Sayfada balonlu bir sepet bekliyor."),
                new Cekim(false, new Vector3(6012f, 10f, -22f), Vector3.zero,               "Tavanda bir iğne var: fazla şişirmeyin."),
                new Cekim(true,  new Vector3(6017f, 2.5f, 51f), new Vector3(6018f, 2f, 56f),    "Birlikte konuşarak şişirin."),
            },
            // 30: Çatı Katı, çatı penceresi — Attic, skylight
            new[]
            {
                new Cekim(true,  new Vector3(6206f, 3.2f, 46f),  new Vector3(6218f, 4.7f, 57f), "Yeni dünya: tozlu bir çatı katı."),
                new Cekim(true,  new Vector3(6213f, 2.2f, 52f),  new Vector3(6218f, 2.6f, 57.6f), "Pencerenin kolu çevrildikçe içeri ışık girer."),
                new Cekim(false, new Vector3(6216f, 3f, -22f),   Vector3.zero,                  "Sayfadaki tahtalar sadece ışıkta sağlam."),
                new Cekim(false, new Vector3(6226f, 3f, -22f),   Vector3.zero,                  "Işığı adım adım ilerletin."),
            },
            // 31: Çatı Katı, eski sandık — Attic, old chest
            new[]
            {
                new Cekim(true,  new Vector3(6410f, 3f, 49f),    new Vector3(6414f, 0.8f, 57f), "Köşede eski bir sandık duruyor."),
                new Cekim(true,  new Vector3(6413f, 2.4f, 54f),  new Vector3(6414f, 0.6f, 57.5f), "İçinde bir kutu, bir bavul ve kitaplar var."),
                new Cekim(false, new Vector3(6416f, 4f, -22f),   Vector3.zero,                  "Sayfada aynı anda tek eşya durur."),
                new Cekim(false, new Vector3(6428f, 5f, -22f),   Vector3.zero,                  "Hangisinin sırası geldiğini konuşun."),
            },
            // 32: Çatı Katı, ip makarası — Attic, rope reel
            new[]
            {
                new Cekim(true,  new Vector3(6608f, 3f, 49f),    new Vector3(6612f, 1.2f, 58f), "Duvarda bir ip makarası var."),
                new Cekim(false, new Vector3(6611f, 7f, -24f),   Vector3.zero,                  "Sayfada tek ip iki asansörü birbirine bağlıyor."),
                new Cekim(false, new Vector3(6618f, 11f, -24f),  Vector3.zero,                  "Biri çıkınca öbürü iner."),
                new Cekim(true,  new Vector3(6609f, 2.2f, 53f),  new Vector3(6612f, 1.1f, 58f), "Sarmak da bırakmak da işe yarar."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1796f, 10f, 37f), new Vector3(1818f, 0f, 55f),  "Son sayfa. Öğrendiğiniz her şey burada."),
                new Cekim(false, new Vector3(1810f, 3.5f, -19f), Vector3.zero,              "Gölge basamakları, şalter ve kırmızı duvar..."),
                new Cekim(true,  new Vector3(1820f, 4f, 44f),  new Vector3(1830f, 0f, 50f),  "Kapının ardında bir kutu ve sarı bir plaka var."),
                new Cekim(false, new Vector3(1838f, 3f, -18f), Vector3.zero,                "Gizli platformlardan geçip birlikte çıkın!"),
            },
        };

        Font baslikFont, metinFont;
        GameObject kok;
        RectTransform ustBant, altBant;
        Text baslik, yazi, gec;
        Image karartma;
        AudioSource ses;
        float baslamaZamani;

        /// <summary>Biri konuşuyor mu? (konuşurken müzik kısılır) — Is someone speaking? (music ducks)</summary>
        public static bool Konusuyor { get; private set; }

        // Adımlar: önce hikâye konuşması (açıksa), sonra bölüm anlatımı — Steps: story dialogue first (if on), then level narration
        struct Adim
        {
            public bool Hikaye;
            public bool Kural;
            public Replik R;
            public int Cekim;
            public float Bas, Sure;
        }
        readonly List<Adim> adimlar = new List<Adim>();
        int kurulanBolum = -1;
        bool kurulanHikaye, kurulanGunluk;
        float hikayeSonu, yerelToplam;
        int caliyor = -1;
        int gecilenAsama = -1; // 0: konuşma geçildi, 1: hepsi geçildi — 0: dialogue skipped, 1: all skipped
        float oncekiT = -1f;
        bool atlandi;           // Konuşma geçildi mi (başarım için) — Was dialogue skipped (for achievement)
        string dunyaAdi = "";

        public void Kur(Font baslikF, Font metinF)
        {
            baslikFont = baslikF;
            metinFont = metinF;
            ses = gameObject.AddComponent<AudioSource>();
            ses.playOnAwake = false;
            ses.spatialBlend = 0f;
            ses.loop = false;
            TuvalKur();
        }

        /// <summary>Hikâye konuşması oynar mı? (sunumda oynamaz) — Does story dialogue play? (not in presentation mode)</summary>
        public static bool HikayeOynar(OyunDurumu od, int no) =>
            od != null && od.HikayeModu.Value && !od.SunumModu.Value && !od.GunlukMod.Value && !od.YarisModu.Value && Hikaye.Var(no);

        static Replik KuralSatiri(OyunDurumu od)
        {
            var k = (GunKurali)od.GunKuraliAg.Value;
            return new Replik(Kim.Anlatici, Gunluk.SesId(k), Gunluk.Aciklama(k), "");
        }

        static float AnlatimSuresi(int no, int i, string yazi) => Hikaye.Sure(Hikaye.DersId(no, i), yazi, 2.5f);
        static float ReplikSuresi(Replik r) => Hikaye.Sure(r.Id, r.Tr, 1.6f);

        /// <summary>Sunucu: ara sahnenin toplam süresi (ses uzunluklarından) — Server: total cutscene length (from voice clips)</summary>
        public static float ToplamSure(int no, bool hikaye, bool gunluk)
        {
            float t = 0f;
            if (gunluk && OyunDurumu.I != null) t += ReplikSuresi(KuralSatiri(OyunDurumu.I));
            if (hikaye && Hikaye.Sahneler.TryGetValue(no, out var s))
                foreach (var r in s.Replikler) t += ReplikSuresi(r);
            var c = Bolumler[Mathf.Clamp(no, 0, Bolumler.Length - 1)];
            for (int i = 0; i < c.Length; i++) t += AnlatimSuresi(no, i, c[i].Yazi);
            return t;
        }

        void AdimlariKur(OyunDurumu od, int no, bool hikaye, bool gunluk)
        {
            adimlar.Clear();
            float t = 0f;
            dunyaAdi = "";
            if (gunluk)
            {
                var r = KuralSatiri(od);
                float d = ReplikSuresi(r);
                adimlar.Add(new Adim { Hikaye = false, Kural = true, R = r, Cekim = 0, Bas = t, Sure = d });
                t += d;
            }
            if (hikaye && Hikaye.Sahneler.TryGetValue(no, out var s))
            {
                dunyaAdi = s.Dunya;
                foreach (var r in s.Replikler)
                {
                    float d = ReplikSuresi(r);
                    adimlar.Add(new Adim { Hikaye = true, R = r, Bas = t, Sure = d });
                    t += d;
                }
            }
            hikayeSonu = t;
            var c = Bolumler[Mathf.Clamp(no, 0, Bolumler.Length - 1)];
            for (int i = 0; i < c.Length; i++)
            {
                float d = AnlatimSuresi(no, i, c[i].Yazi);
                adimlar.Add(new Adim { Hikaye = false, R = new Replik(Kim.Anlatici, Hikaye.DersId(no, i), c[i].Yazi, ""), Cekim = i, Bas = t, Sure = d });
                t += d;
            }
            yerelToplam = Mathf.Max(0.1f, t);
            kurulanBolum = no;
            kurulanHikaye = hikaye;
            kurulanGunluk = gunluk;
            caliyor = -1;
            gecilenAsama = -1;
            oncekiT = -1f;
            atlandi = false;
        }

        void Update()
        {
            var od = OyunDurumu.I;
            bool oynuyor = od != null && od.AraSahnede && !Intro.Aktif;
            if (!oynuyor)
            {
                if (Aktif) Bitir();
                Konusuyor = false;
                return;
            }

            int no = Mathf.Clamp(od.BolumNo.Value, 0, Bolumler.Length - 1);
            bool hikaye = HikayeOynar(od, no);
            bool gunluk = od.GunlukMod.Value && !od.SunumModu.Value;
            if (!Aktif) Basla();
            if (no != kurulanBolum || hikaye != kurulanHikaye || gunluk != kurulanGunluk) AdimlariKur(od, no, hikaye, gunluk);

            // Sunucu süresini yerel çizelgeye oturt: iki ekranda aynı satır — Fit server length to local timeline: same line on both screens
            float toplam = od.AraSahneSure.Value > 0.1f ? od.AraSahneSure.Value : yerelToplam;
            float olcek = yerelToplam / toplam;
            float kalan = od.AraSahneKalan;
            float t = Mathf.Clamp((toplam - kalan) * olcek, 0f, yerelToplam - 0.001f);

            // Hikâyede basılırsa konuşma, anlatımda hepsi geçilir (ikisi için) — Press in story skips dialogue, in narration skips all (both)
            var kb = Keyboard.current;
            var fare = Mouse.current;
            bool basti = (kb != null && kb.anyKey.wasPressedThisFrame) || (fare != null && fare.leftButton.wasPressedThisFrame) || Kumanda.GecBasildi();
            if (basti && Time.unscaledTime - baslamaZamani > 0.4f)
            {
                int asama = t < hikayeSonu - 0.05f ? 0 : 1;
                if (asama > gecilenAsama)
                {
                    gecilenAsama = asama;
                    od.AraSahneyiGecRpc(asama == 0 ? (yerelToplam - hikayeSonu) / olcek : 0f);
                    ses.Stop();
                }
            }

            // Başarım: zaman sıçradıysa (arkadaş geçti) dinlenmedi say — Achievement: a time jump (friend skipped) counts as skipped
            if (oncekiT >= 0f && t - oncekiT > 1f) atlandi = true;
            if (hikaye && !atlandi && oncekiT >= 0f && oncekiT < hikayeSonu && t >= hikayeSonu) Basarim.Ac("masal");
            oncekiT = t;

            int i = 0;
            while (i < adimlar.Count - 1 && t >= adimlar[i].Bas + adimlar[i].Sure) i++;
            var a = adimlar[i];

            // Adım değişince satırı çal (geç kalındıysa kaldığı yerden) — Play line on step change (from offset if late)
            if (i != caliyor)
            {
                caliyor = i;
                ses.Stop();
                var klip = Hikaye.Klip(a.R.Id);
                float ofset = t - a.Bas;
                if (klip != null && ofset < klip.length - 0.15f)
                {
                    ses.clip = klip;
                    ses.volume = Mathf.Lerp(0.55f, 1f, Ayarlar.Efekt);
                    ses.time = ofset < 0.25f ? 0f : ofset;
                    ses.Play();
                }
            }
            Konusuyor = ses.isPlaying;

            Oynat(od, no, a, t, kalan);
        }

        void Basla()
        {
            Aktif = true;
            kurulanBolum = -1;
            baslamaZamani = Time.unscaledTime;
            kok.SetActive(true);
            SesYonetici.Cal(Ses.Boyut, 0.8f);
        }

        void Bitir()
        {
            Aktif = false;
            Konusuyor = false;
            if (ses != null) ses.Stop();
            kok.SetActive(false);
            var kam = KameraRig.Kamera;
            if (kam != null) kam.rect = new Rect(0f, 0f, 1f, 1f);
        }

        static void Kamera3D(Camera kam, Vector3 kon, Vector3 bak)
        {
            kam.cullingMask = (1 << 0) | Katman.Maske3D;
            kam.clearFlags = CameraClearFlags.Skybox;
            kam.fieldOfView = 52f;
            kam.nearClipPlane = 0.1f;
            kam.farClipPlane = 900f;
            kam.transform.SetPositionAndRotation(kon, Quaternion.LookRotation(bak - kon));
        }

        static void Kamera2D(Camera kam, Vector3 kon)
        {
            kam.cullingMask = (1 << 0) | Katman.Maske2D;
            kam.clearFlags = CameraClearFlags.SolidColor;
            kam.backgroundColor = Renkler.Kagit;
            kam.fieldOfView = 50f;
            kam.nearClipPlane = 0.3f;
            kam.farClipPlane = 60f;
            kam.transform.SetPositionAndRotation(kon, Quaternion.identity);
        }

        void Oynat(OyunDurumu od, int no, Adim a, float t, float kalan)
        {
            var kam = KameraRig.Kamera;
            if (kam == null) return;
            float yerel = t - a.Bas;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(yerel / a.Sure));
            var cekimler = Bolumler[no];
            Bolum b = Bolum.Get(no);

            if (a.Hikaye && a.R.Kim == Kim.Kafa && b.Baslangic2D != null)
            {
                Vector3 p = b.Baslangic2D.position;
                Kamera2D(kam, new Vector3(p.x + 1.4f - 0.5f * u, p.y + 1.1f, -7.5f + 1.2f * u));
            }
            else if (a.Hikaye && a.R.Kim == Kim.Beden && b.Baslangic3D != null)
            {
                Vector3 p = b.Baslangic3D.position;
                Vector3 ileri = Quaternion.Euler(0f, b.BaslangicYaw, 0f) * Vector3.forward;
                Vector3 sag = Vector3.Cross(Vector3.up, ileri);
                Vector3 bak = p + Vector3.up * 0.9f;
                Vector3 kon = p + ileri * (3.6f - 0.6f * u) + sag * 1.1f + Vector3.up * 1.6f;
                Kamera3D(kam, kon, bak);
            }
            else
            {
                // Anlatım çekimi; ikisi birden konuşurken odanın geniş çekimi — Narration shot; wide room shot when both speak
                var c = a.Hikaye ? cekimler[0] : cekimler[a.Cekim];
                if (c.Uc)
                {
                    Vector3 ileri = (c.Bakis - c.Konum).normalized;
                    Kamera3D(kam, c.Konum + ileri * (2.2f * u) + Vector3.up * (-0.6f * u), c.Bakis);
                }
                else Kamera2D(kam, c.Konum + new Vector3(1.2f * u, 0f, 2.5f * u));
            }

            float kenar = Mathf.Min(yerel, a.Sure - yerel);
            float koyu = a.Hikaye ? 0.55f : 0.9f;
            karartma.color = new Color(0, 0, 0, Mathf.Clamp01(1f - kenar / (a.Hikaye ? 0.18f : 0.25f)) * koyu);
            float gecen = Mathf.Max(0f, od.AraSahneSure.Value - kalan);
            float bant = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(gecen / 0.5f)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(kalan / 0.5f));
            ustBant.sizeDelta = new Vector2(0f, 120f * bant);
            altBant.sizeDelta = new Vector2(0f, 160f * bant);

            float bolumBasi = a.Hikaye ? 0f : hikayeSonu;
            if (a.Kural) bolumBasi = 0f;
            baslik.text = a.Kural ? $"GÜNÜN BULMACASI  ·  {Gunluk.TarihBuyuk(od.GunTarih.Value)}"
                        : a.Hikaye ? $"HİKÂYE  ·  {dunyaAdi}"
                        : od.GunlukMod.Value && !od.SunumModu.Value ? $"GÜNÜN BULMACASI  ·  {TrMetin.Buyuk(b.Ad)}"
                        : $"BÖLÜM {no + 1}  ·  {TrMetin.Buyuk(b.Ad)}";
            baslik.color = new Color(1, 1, 1, Mathf.Clamp01((t - bolumBasi) / 0.6f));

            // Altyazı: İngilizcede seslendirmeyle aynı metin; boyut Erişim'den — Subtitle: English matches voice-over; size from Accessibility
            string satir = Erisim.Altyazi(a.R);
            string kuralAdi = Gunluk.AdBuyuk((GunKurali)od.GunKuraliAg.Value);
            if (Dil.Ingilizce) kuralAdi = Dil.T(kuralAdi);
            yazi.text = a.Kural ? $"<color=#50D678>{kuralAdi}</color>    {satir}"
                      : a.R.Kim == Kim.Anlatici ? satir : $"<color={Hikaye.Renk(a.R.Kim)}>{Hikaye.Ad(a.R.Kim)}</color>    {satir}";
            Erisim.AltyaziUygula(yazi, 34);

            Rol r = YerelGirdi.AktifRol;
            string sen = od.SunumModu.Value ? "SUNUM" : r == Rol.Kafa ? "SEN: KAFA (sayfa)" : r == Rol.Beden ? "SEN: BEDEN (oda)" : "";
            gec.text = sen + (a.Hikaye ? "      Konuşmayı geçmek için bir tuşa bas" : "      Geçmek için bir tuşa bas");
        }

        void TuvalKur()
        {
            kok = new GameObject("AraSahne_Canvas");
            kok.transform.SetParent(transform, false);
            var c = kok.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 60;
            var olcek = kok.AddComponent<CanvasScaler>();
            olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            olcek.referenceResolution = new Vector2(1920, 1080);
            olcek.matchWidthOrHeight = 0.5f;

            karartma = Ogeler<Image>(kok.transform, "Karartma");
            Tam(karartma.rectTransform);
            karartma.color = Color.clear;

            ustBant = Ogeler<Image>(kok.transform, "UstBant").rectTransform;
            ustBant.GetComponent<Image>().color = Color.black;
            ustBant.anchorMin = new Vector2(0, 1); ustBant.anchorMax = new Vector2(1, 1); ustBant.pivot = new Vector2(0.5f, 1f);
            ustBant.anchoredPosition = Vector2.zero; ustBant.sizeDelta = Vector2.zero;
            altBant = Ogeler<Image>(kok.transform, "AltBant").rectTransform;
            altBant.GetComponent<Image>().color = Color.black;
            altBant.anchorMin = new Vector2(0, 0); altBant.anchorMax = new Vector2(1, 0); altBant.pivot = new Vector2(0.5f, 0f);
            altBant.anchoredPosition = Vector2.zero; altBant.sizeDelta = Vector2.zero;

            baslik = Ogeler<Text>(ustBant, "Baslik");
            baslik.font = baslikFont; baslik.fontSize = 44; baslik.alignment = TextAnchor.MiddleCenter; baslik.color = Color.white;
            Yer(baslik.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 60), new Vector2(1400, 70));

            yazi = Ogeler<Text>(altBant, "Yazi");
            yazi.font = metinFont; yazi.fontSize = 34; yazi.alignment = TextAnchor.MiddleCenter; yazi.color = Color.white;
            yazi.supportRichText = true;
            yazi.horizontalOverflow = HorizontalWrapMode.Wrap;
            yazi.verticalOverflow = VerticalWrapMode.Overflow;
            yazi.lineSpacing = 0.95f;
            Yer(yazi.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -72), new Vector2(1600, 104));
            DilCevirici.Atla(yazi); // Altyazı kendi dilinde yazılır, çevirici atlar — Subtitle is already localized, translator skips it

            gec = Ogeler<Text>(altBant, "Gec");
            gec.font = baslikFont; gec.fontSize = 20; gec.alignment = TextAnchor.MiddleRight; gec.color = new Color(1, 1, 1, 0.55f);
            Yer(gec.rectTransform, new Vector2(1f, 1f), new Vector2(-400, -140), new Vector2(760, 28));

            kok.SetActive(false);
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
