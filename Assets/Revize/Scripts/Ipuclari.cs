// ============================================================================
// Kafa Nereye Biz Oraya · Ipuclari.cs
// Mekanik: Takılan çifte 2 ve 4 dakikada bölüme özel ipuçları gösterir; süre sunucu saatinden
//          geldiği için iki oyuncu aynı ipucunu görür.
// Neden:   Takılan çiftin oyunu bırakmaması için; iki oyuncu aynı ipucunu görsün diye süre
//          sunucudan.
// ============================================================================

// Takılan çifte 2 ve 4 dakikada bölüme özel ipuçları gösterir; süre sunucu saatinden geldiği için iki oyuncu aynı ipucunu görür.
// Shows level-specific hints to a stuck pair at 2 and 4 minutes; timing comes from the server clock so both players see the same hint.

namespace KafaNereye
{
    /// <summary>Takılınca 2 dk'da 1., 4 dk'da 2. ipucu; yarışta, atölyede ve kilit açılınca gösterilmez — Hints at 2/4 min; hidden in race, workshop, unlocked</summary>
    public static class Ipuclari
    {
        public const float BirinciSure = 120f, IkinciSure = 240f;

        // Bolum.No sırasıyla: { 1. ipucu, 2. ipucu } — Indexed by Bolum.No: { hint 1, hint 2 }
        static readonly string[][] Liste =
        {
            /* 0 Gölge */ new[] {
                "Gölge sadece ışıklı şeritte düşer: BEDEN kutuyu şeride bıraksın, KAFA gölgenin sayfada nereye düştüğünü söylesin.",
                "İki kutuyu yan yana koyun, gölgeler basamak olsun. Boşluğa kalemle köprü çizin; şalter BEDEN'in kapısını açar." },
            /* 1 Cam Köprü */ new[] {
                "Sahte camları sadece KAFA görür, sağ üstteki pencerede. KAFA \"sol, sağ\" diye yol tarif etsin.",
                "BEDEN kutuyu elinde tutarak yürüsün; kutunun gölgesi hep KAFA'nın altında kalsın. Acele etmeyin, adım adım gidin." },
            /* 2 Atış ve Gizli Yol */ new[] {
                "Hedefe dönüp E'yi basılı tutun, çubuk dolunca bırakın. Hedef vurulunca sayfadaki duvar kalkar.",
                "Gizli platformları sadece BEDEN görür. BEDEN \"şimdi zıpla\", \"bir adım daha\" diye KAFA'yı yönlendirsin." },
            /* 3 Merdiven */ new[] {
                "Kutu elindeyken yukarı bakınca kutu yükselir. Doğru yükseklikte F'ye basıp kutuyu sabitleyin.",
                "Her kutu bir basamak: alçaktan yükseğe doğru dizin. KAFA hangi basamağın eksik olduğunu söylesin." },
            /* 4 Ters Bağlantı */ new[] {
                "Bu sefer şaltere KAFA basıyor: KAFA şalterde durdukça BEDEN'in kapısı açık kalır.",
                "BEDEN içeri girince kutuyu sarı plakaya koysun; plaka basılıyken sayfadaki kırmızı duvar kalkar." },
            /* 5 Ayna */ new[] {
                "BEDEN aynayı çevirdikçe sayfadaki ışık köprüsü döner. KAFA \"biraz yukarı... dur!\" desin.",
                "Önce KAFA ışığın üstüne çıksın, sonra BEDEN aynayı yavaşça çevirsin: ışık KAFA'yı karşıya taşır." },
            /* 6 Adacıklar */ new[] {
                "Kalem sadece kenarlarda tutar; ortadaki boşluğu gölgeler kapatacak.",
                "BEDEN kutuları ışığa aralıklı dizsin, her gölge bir ada olsun. KAFA adalar arasının çok açık olup olmadığını söylesin." },
            /* 7 Çifte Sır */ new[] {
                "Sırayla gidin: önce KAFA cam köprüyü tarif etsin, sonra BEDEN gizli platformları.",
                "Kendi ekranında görmediğin şeye güvenme: ortağın \"dur\" derse dur. İşaret (ping) atmak da işe yarar." },
            /* 8 Kapı Bekçisi */ new[] {
                "KAFA şalterden inerse kapı kapanır: BEDEN geçene kadar KAFA yerinden kıpırdamasın.",
                "Kutuyu yüksekteki hedefe atmak için yukarı bakın ve E'yi basılı tutun, çubuk dolunca bırakın." },
            /* 9 Zaman */ new[] {
                "Saati BEDEN durdurur, ama ne zaman durduracağını KAFA bilir: KAFA \"şimdi!\" desin.",
                "Zaman 4 saniye durur. Platform KAFA'nın tam önündeyken durdurun, KAFA beklemeden geçsin." },
            /* 10 Mıknatıs */ new[] {
                "BEDEN mıknatısı arka duvara yaklaştırınca demir platform peşinden gelir; uzaklaşınca olduğu yerde kalır.",
                "Önce platformu KAFA'nın yanına getirin, KAFA binsin; sonra BEDEN mıknatısla onu yavaşça karşıya taşısın." },
            /* 11 Karanlık Sayfa */ new[] {
                "BEDEN nereye bakarsa orası aydınlanır: KAFA'nın yürüyeceği yere bakın.",
                "Dolaplar ışığı keser. BEDEN dolapların arasından görebileceği bir yer bulsun, KAFA \"biraz sağa!\" desin." },
            /* 12 Sessiz Bölüm */ new[] {
                "Gürültü ölçeğine göz kulak olun: konuşmak ve zıplamak onu doldurur. Hızlı mesajlarla anlaşın.",
                "BEDEN kutuyu fırlatmadan, elinde yürüyerek plakaya taşısın; KAFA gerekmedikçe zıplamasın." },
            /* 13 Musluk (Banyo) */ new[] {
                "Musluk açıkken su yükselir, kapanınca yavaşça iner. KAFA gemideyken BEDEN'e \"aç\" ve \"dur\" desin.",
                "Rafa girmek için gemi ne çok alçak ne çok yüksek olmalı: KAFA'nın başı rafın tavanına çarpmasın. Fazla yükseldiyse musluğu kapatın, su kendi iner." },
            /* 14 Mürekkep Duvar (Banyo) */ new[] {
                "KAFA kuledeyken su ona ulaşamaz. Duvarlar eriyene kadar KAFA aşağı inmesin.",
                "İkinci duvar ancak su neredeyse kulenin hizasına gelince erir. Sonra BEDEN tıpayı çeksin, KAFA aşağıdan şaltere gitsin." },
            /* 15 Taşkın (Banyo) */ new[] {
                "Önce BEDEN kutuyu sarı plakaya koysun: kırmızı duvar kalkar. Sonra suyu yükseltin.",
                "Ortadaki adacıkta beklerken su çok yükselirse KAFA batar. KAFA son gemiye binince suyu en üste çıkarın: gemi uçurumun hizasına gelir." },
            /* 16 Büyüteç (Banyo) */ new[] {
                "BEDEN büyüteci iki platformun arasına tutsun: ikisi birden büyür, KAFA atlar. Sonra bir sonrakine geçin.",
                "Büyüteci acele kaydırmayın: KAFA'nın durduğu platform merceğin dışında kalırsa küçülür ve KAFA düşer." },
            /* 17 Minik Yazı (Banyo) */ new[] {
                "Başlangıçtaki minik yazıyı büyüteçle okuyun: hangi yolun doğru olduğunu söylüyor.",
                "Üst yol için BEDEN büyüteci tutarken yukarı baksın, mercek de yükselir. Alttaki kapı sahte." },
            /* 18 Buhar (Mutfak) */ new[] {
                "BEDEN ocağı yaksın, KAFA ızgaranın üstüne yürüsün: buhar onu yukarı taşır. Tepede süzülürken yana, kayalığa doğru yürü.",
                "İkinci buhar daha yüksek çıkar. Ocak sönerse KAFA düşer; KAFA rafa varana kadar BEDEN ocağı söndürmesin." },
            /* 19 Buz (Mutfak) */ new[] {
                "Suya basmadan önce BEDEN buzdolabını açsın: su donar. Buzdolabı 7 saniye açık kalır, sonra buz az sonra erir.",
                "Adacıkta beklerken BEDEN buzdolabını yeniden açabilir: kapatıp açınca süre baştan başlar." },
            /* 20 Mutfak Telaşı */ new[] {
                "Önce buzdolabı: BEDEN onu açsın, KAFA buzun üstünden ortadaki zemine geçsin. Sonra BEDEN ocağa koşsun.",
                "KAFA ortadaki zeminde güvende: ocak yanana kadar orada beklesin, buhar çıkınca ızgaraya yürüsün." },
            /* 21 Terazi (Oyun Odası) */ new[] {
                "Üç kutuyu da sağ kefeye koyun: sol platform en yukarı çıkar. KAFA oradan zıplayıp duvarı aşsın, sağ platforma düşsün.",
                "KAFA sağ platformdayken kutuları sol kefeye taşıyın: sağ platform yükselir ve rafın hizasına gelir." },
            /* 22 Vantilatör (Oyun Odası) */ new[] {
                "KAFA ilk arabaya binsin, BEDEN vantilatörü açsın: rüzgâr sağa eser, araba adaya gider. Sonra vantilatörü sola çevirin: ikinci araba adaya gelir.",
                "KAFA ikinci arabadayken rüzgârı yeniden sağa çevirin (sol → kapalı → sağ). Araba rayın sonuna varınca KAFA zıplasın: arkadan esen rüzgâr onu 7 metrelik boşluktan geçirir." },
            /* 23 Müzik Kutusu (Oyun Odası) */ new[] {
                "Kol dönerken notalar dalga gibi iner kalkar, bırakınca durur. KAFA bir notadayken ötekiyle aynı hizaya gelince \"dur!\" desin, karşıya geçsin.",
                "Son nota en alttayken KAFA üçüncü notadan ona insin. Sonra BEDEN kolu yarım tur daha çevirsin: son nota rafın hizasına çıkar." },
            /* 24 Ters Yer Çekimi (Oyun Odası) */ new[] {
                "Zemindeki boşluğun üstünde tavan var: KAFA \"çevir!\" desin, BEDEN defteri ters çevirsin. KAFA tavana düşer ve tavanda yürür.",
                "Tavandaki boşluğa gelmeden altında zemin olan yerde defteri düzeltin. Silgilerin üstünden zıplayın; tavandayken zıplama aşağı doğru olur." },
            /* 25 Renkli Kalemler (Oyun Odası) */ new[] {
                "Duvarın dibine sarı çizgi çizin: üstüne basan KAFA 6 metre zıplar. Yaylada BEDEN mavi kalemi seçsin; uzun bir mavi çizgide koşan KAFA hızlanır ve boşluğu atlar.",
                "Çukurun ortasına kısa bir kahverengi çizgi çizin: iki yana uzayıp köprü olur. Kahverengi çizgi 12 saniye durur." },
            /* 26 Sapan (Oyun Odası) */ new[] {
                "KAFA sapanın önünde dururken BEDEN gerdikçe sayfada turuncu noktalar uçuş yolunu gösterir. İlk atış için yarıya kadar gerin: noktalar sütunun üstüne düşünce KAFA \"bırak!\" desin.",
                "Sütundan uzaktaki rafa atış neredeyse tam güç ister: BEDEN sonuna kadar gersin, KAFA sütunun sağ ucunda dursun." },
            /* 27 Domino (Oyun Odası) */ new[] {
                "Odada altıncı taş yere düşmüş: BEDEN önce ona tıklayıp yerine diksin, yoksa zincir orada durur ve köprü yarım kalır.",
                "KAFA köprünün başında hazır beklesin, BEDEN ilk taşı itsin. Taşlar devrildikçe köprü açılır; birkaç saniye sonra baştan kaybolmaya başlar, o yüzden KAFA hemen arkasından koşsun." },
            /* 28 Balon (Oyun Odası) */ new[] {
                "KAFA sepete binsin, BEDEN pompayı basılı tutsun. Sepet yükselir ama balon hava kaçırır: sepet 8 metreye gelince KAFA \"dur!\" desin ve rafa atlasın.",
                "Sepet 9,5 metreyi geçerse balon tavandaki iğneye değip patlar ve sepet düşer. Son vuruşları tek tek yapın; BEDEN ekrandaki yüzdeye baksın (yaklaşık %73-%86 arası güvenli)." },
            /* 29 Çatı Penceresi (Çatı Katı) */ new[] {
                "Tahtalar sadece ışığın altındayken sağlam. KAFA bir tahtadayken BEDEN kolu biraz çevirsin: ışık iki tahtayı birden aydınlatınca KAFA \"dur!\" desin ve atlasın.",
                "Her yeni basışta kol ters döner. Işık fazla ileri kaydıysa BEDEN bir kez bırakıp yeniden bassın, ışık geri gelir." },
            /* 30 Eski Sandık (Çatı Katı) */ new[] {
                "Sıra: önce kutu (ilk rafa basamak), sonra bavul (boşluğa köprü), en son kitaplar (yüksek çıkışa basamak).",
                "Yeni eşya gelince eskisi kaybolur: KAFA bir sonraki rafa geçmeden BEDEN yenisini atmasın. KAFA \"şimdi bavul!\" desin." },
            /* 31 İp Makarası (Çatı Katı) */ new[] {
                "KAFA sol asansöre binsin, BEDEN sarsın: sol asansör ortadaki rafa (6 m) gelince KAFA rafa geçsin.",
                "Sonra BEDEN bıraksın: sağ asansör yükselir. Rafın hizasından geçerken KAFA atlasın, asansör onu en üste taşır. Kaçarsa BEDEN biraz sarıp geri indirsin." },
            /* 32 Sayfa Katlama (Çocuk Odası) */ new[] {
                "BEDEN kitaba tıklayıp sayfayı katlasın: kanattaki basamak KAFA'nın tarafına gelir. KAFA basamağa çıksın.",
                "KAFA basamaktayken BEDEN sayfayı geri açsın: basamak KAFA'yı karşıya taşır. KAFA oradan son zemine atlayıp şaltere bassın, BEDEN'in kapısı açılır." },
            /* 33 Daktilo (Çatı Katı) */ new[] {
                "Her tuş KAFA'nın önüne bir harf basar ve harf orada kalır. Önce tek satırda üç-dört harf yazın, KAFA üstünden yürüsün.",
                "Yükselmek için BEDEN masanın yanındaki büyük kolu çeksin (satır) ve sonra harf bassın: harf bir üst satıra çıkar, basamak olur. Takılırsanız sağ düğme imleci başa alır." },
            /* 34 Ev Kedisi (Bahçe) */ new[] {
                "Kedi en yakın saksıya yürür. BEDEN yün yumağını tutup gezdirsin ya da kedinin önüne atsın: kedi yumakla oynarken KAFA asma saksılardan hızla geçsin.",
                "Yumak durursa kedi birkaç saniyede sıkılır; BEDEN yumağı arada bir oynatsın. Saksı devrilirse BEDEN ona sol tıklasın, ama tıklarken elindeki yumağı bırakır." },
            /* 35 Kar Küresi (Çalışma Masası) */ new[] {
                "BEDEN küreyi iki kez sallasın: sol yığın iki kat olunca KAFA ondan ilk bloğa zıplar.",
                "Lamba yanarken altındaki kar hemen erir. BEDEN önce lambayı kapatsın, sonra küreyi üç kez sallasın; KAFA hemen yığından yüksek bloğa çıksın. Lamba birkaç saniye sonra yeniden yanar." },
            /* 36 Tren Makası (Çocuk Odası) */ new[] {
                "KAFA vagona binsin. BEDEN 1. makası düze çevirsin: yukarı giden yol çıkmaz.",
                "2. makas yaylı, 3 saniye açık kalır. Vagon 2. makasa yaklaşınca KAFA \"şimdi!\" desin, BEDEN kolu çevirsin: vagon yukarıdaki çıkış istasyonuna çıkar." },
            /* 37 Slayt Makinesi (Çatı Katı) */ new[] {
                "Sıra orman, deniz, şehir, orman, deniz. KAFA her platformda dursun; BEDEN ancak KAFA \"şimdi!\" deyince makineye tıklasın.",
                "Geçişten sonra eski platform 1 saniye kadar yanıp söner ama tutar: KAFA bu sürede yeni platforma zıplasın. Düşerseniz BEDEN slaydı ormana getirsin." },
            /* 38 Sulama (Bahçe) */ new[] {
                "BEDEN kovayı alıp 1. tarha döksün, KAFA yaprağa çıkınca 2. tarha. Kovada iki dökümlük su var: boşalınca BEDEN kovayı ortadaki hortum makarasına götürüp doldursun, sonra 3. tarha koşsun.",
                "Sırık 9 saniye taze kalır, sonra solar. KAFA bir sonraki sırığı söylesin; BEDEN 3. ve 4. tarhı KAFA yaklaşınca sulasın ki yapraklar tam o sırada büyümüş olsun." },
            /* 39 Son Sayfa */ new[] {
                "Her istasyonu geçince kontrol noktası açılır: düşen ya da suya batan o istasyonun başına döner. Acele etmeyin; BEDEN her odada KAFA'nın istasyonunu bekleyip sırayla ilerlesin.",
                "En sonda mor takas noktalarına ikiniz aynı anda basın: roller değişir. Gizli platformları artık öbürünüz görür ve tarif eder; takas yapmadan bölüm bitmez." },
        };

        /// <summary>Geçen süreye göre açık ipucu sayısı (0, 1, 2) — Number of unlocked hints for elapsed time</summary>
        public static int Seviye(float gecenSure) => gecenSure >= IkinciSure ? 2 : gecenSure >= BirinciSure ? 1 : 0;

        public static string Al(int bolum, int seviye)
        {
            if (bolum < 0 || bolum >= Liste.Length || seviye < 1 || seviye > 2) return null;
            return Liste[bolum][seviye - 1];
        }

        // Çeviri tablosu için; İngilizceleri DilTablo.cs'te — Used by the translation table; English texts live in DilTablo.cs
        public static int Sayi => Liste.Length;
    }
}
