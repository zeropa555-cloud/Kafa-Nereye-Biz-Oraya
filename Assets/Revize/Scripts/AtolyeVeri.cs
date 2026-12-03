// ============================================================================
// Kafa Nereye Biz Oraya · AtolyeVeri.cs
// Mekanik: Atölyede kurulan bölümün verisini (40×10 sayfa, 46×20 oda) tutar, paylaşım kodunu
//          ("KN1-...") üretip çözer ve bölümleri bu bilgisayarda saklar.
// Neden:   Bölümü kısa bir kodla paylaşabilmek için; sunucu gerektirmez.
// ============================================================================

// Atölyede kurulan bölümün verisini (40×10 sayfa, 46×20 oda) tutar, paylaşım kodunu ("KN1-...") üretip çözer ve bölümleri bu bilgisayarda saklar.
// Holds workshop level data (40×10 page, 46×20 room), encodes/decodes the share code ("KN1-...") and saves levels on this PC.

using System;
using System.Collections.Generic;

namespace KafaNereye
{
    /// <summary>Kod hücreleri sıkıştırır (art arda aynı tür tek bayt); çoğu bölüm 100-250 karakter — Code run-length packs cells; most levels are 100-250 chars</summary>
    public class AtolyeVeri
    {
        public const int G = 40, Y = 10;      // Sayfa ızgarası (x, y) — Page grid (x, y)
        public const int OG = 46, OZ = 20;    // Oda ızgarası (x, z) — Room grid (x, z)
        public const int EnCokKutu = 6, EnCokKapi = 3, EnCokZaman = 3, EnCokDemir = 2, EnCokCam = 31;
        public const int EnUzunKod = 500;

        public const byte Bos = 0, Blok = 1, Silgi = 2, Engel = 3, Gizli = 4, Yasak = 5;
        public const byte Zemin = 0, Cukur = 1, Cam = 2, SahteCam = 3, Duvar = 4;
        public const byte Yok = 255;
        const string On = "KN1-";

        public readonly byte[] Hucre = new byte[G * Y];
        public readonly byte[] OdaHucre = new byte[OG * OZ];
        public readonly List<(byte x, byte z)> Kutular = new List<(byte, byte)>();
        public readonly List<(byte x, byte z)> Kapilar = new List<(byte, byte)>();
        public readonly List<(byte x, byte y)> ZamanSilgi = new List<(byte, byte)>();
        public readonly List<(byte x, byte y)> ZamanPlatform = new List<(byte, byte)>();
        public readonly List<(byte x, byte y)> Demir = new List<(byte, byte)>();
        public (byte x, byte y) Salter = (Yok, Yok), Bekci = (Yok, Yok);
        public (byte x, byte z) Plaka = (Yok, Yok), Hedef = (Yok, Yok), Saat = (Yok, Yok), Ayna = (Yok, Yok), Miknatis = (Yok, Yok);
        public bool Karanlik;
        public byte Cikis2DX = G - 3, Cikis2DY = 1;
        public byte Cikis3DX = OG - 4, Cikis3DZ = 8;

        // Yeni parçalar (#48, kod sürüm 3) — New parts (#48, code version 3)
        public const int EnCokSapan = 2, EnCokNota = 4, EnCokSlayt = 9;
        public (byte x, byte z) Pompa = (Yok, Yok), DevSapan = (Yok, Yok), Sovale = (Yok, Yok), MuzikKutusu = (Yok, Yok), Projektor = (Yok, Yok);
        public (byte x, byte y) Sepet = (Yok, Yok);
        public readonly List<(byte x, byte y)> Sapanlar = new List<(byte, byte)>();
        public readonly List<(byte x, byte y)> Notalar = new List<(byte, byte)>();
        public readonly List<(byte x, byte y, byte s)> Slaytlar = new List<(byte, byte, byte)>();   // s: 0 orman, 1 deniz, 2 şehir — forest, sea, city

        public static bool Var((byte, byte) p) => p.Item1 != Yok;
        public bool Acici => Var(Plaka) || Var(Hedef); // Kırmızı duvarı kaldıran bir şey var mı — Is there anything that removes the red wall

        public byte Al(int x, int y) => x < 0 || y < 0 || x >= G || y >= Y ? Bos : Hucre[y * G + x];
        public void Koy(int x, int y, byte t) { if (x >= 0 && y >= 0 && x < G && y < Y) Hucre[y * G + x] = t; }
        public byte OdaAl(int x, int z) => x < 0 || z < 0 || x >= OG || z >= OZ ? Duvar : OdaHucre[z * OG + x];
        public void OdaKoy(int x, int z, byte t) { if (x >= 0 && z >= 0 && x < OG && z < OZ) OdaHucre[z * OG + x] = t; }

        public int CamSayisi() { int n = 0; foreach (var c in OdaHucre) if (c == Cam || c == SahteCam) n++; return n; }

        /// <summary>Başlangıç bölümü: düz zemin, ortada boşluk, odada iki kutu — Default level: flat floor, a gap, two boxes in the room</summary>
        public static AtolyeVeri Varsayilan()
        {
            var v = new AtolyeVeri();
            for (int x = 0; x < G; x++) if (x < 14 || x > 22) v.Koy(x, 0, Blok);
            v.Kutular.Add((6, 14));
            v.Kutular.Add((10, 15));
            return v;
        }

        // Kod — Code
        static void Sikistir(List<byte> b, byte[] h)
        {
            int i = 0;
            while (i < h.Length)
            {
                int t = h[i] & 7, n = 1;
                while (i + n < h.Length && (h[i + n] & 7) == t && n < 32) n++;
                b.Add((byte)((t << 5) | (n - 1)));
                i += n;
            }
        }

        static int Ac(byte[] b, int p, byte[] h, byte enCok)
        {
            int i = 0;
            while (i < h.Length)
            {
                int t = b[p] >> 5, n = (b[p] & 31) + 1;
                p++;
                for (int k = 0; k < n && i < h.Length; k++) h[i++] = (byte)(t > enCok ? 0 : t);
            }
            return p;
        }

        static void Cift(List<byte> b, (byte, byte) p) { b.Add(p.Item1); b.Add(p.Item2); }
        static void Liste(List<byte> b, List<(byte, byte)> l, int enCok)
        {
            b.Add((byte)Math.Min(l.Count, enCok));
            for (int i = 0; i < l.Count && i < enCok; i++) Cift(b, l[i]);
        }

        public string Kodla()
        {
            var b = new List<byte>(240) { 3 };
            Sikistir(b, Hucre);
            Sikistir(b, OdaHucre);
            b.Add(Cikis2DX); b.Add(Cikis2DY); b.Add(Cikis3DX); b.Add(Cikis3DZ);
            b.Add((byte)(Karanlik ? 1 : 0));
            Cift(b, Salter); Cift(b, Bekci); Cift(b, Plaka); Cift(b, Hedef); Cift(b, Saat); Cift(b, Ayna); Cift(b, Miknatis);
            Liste(b, Kutular, EnCokKutu); Liste(b, Kapilar, EnCokKapi);
            Liste(b, ZamanSilgi, EnCokZaman); Liste(b, ZamanPlatform, EnCokZaman); Liste(b, Demir, EnCokDemir);
            // Sürüm 3 eki: yeni parçalar (eski kodlarda bu kısım yok) — Version 3 tail: new parts (old codes lack it)
            Cift(b, Pompa); Cift(b, DevSapan); Cift(b, Sovale); Cift(b, MuzikKutusu); Cift(b, Projektor); Cift(b, Sepet);
            Liste(b, Sapanlar, EnCokSapan); Liste(b, Notalar, EnCokNota);
            b.Add((byte)Math.Min(Slaytlar.Count, EnCokSlayt));
            for (int i = 0; i < Slaytlar.Count && i < EnCokSlayt; i++) { b.Add(Slaytlar[i].x); b.Add(Slaytlar[i].y); b.Add(Slaytlar[i].s); }
            byte s = 0;
            foreach (var x in b) s = (byte)(s * 31 + x);
            b.Add(s); // Bozuk kopyalamayı yakalamak için sağlama — Checksum to catch broken copy-paste
            return On + Convert.ToBase64String(b.ToArray()).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        /// <summary>Kodu çözer, bozuksa null; eski (ilk sürüm) kodları da açar — Decodes; null if broken; also reads old v1 codes</summary>
        public static AtolyeVeri Coz(string kod)
        {
            try
            {
                if (string.IsNullOrEmpty(kod)) return null;
                kod = kod.Trim().Replace(" ", "").Replace("\n", "").Replace("\r", "");
                if (!kod.StartsWith(On, StringComparison.OrdinalIgnoreCase)) return null;
                string s64 = kod.Substring(On.Length).Replace('-', '+').Replace('_', '/');
                while (s64.Length % 4 != 0) s64 += "=";
                byte[] b = Convert.FromBase64String(s64);
                if (b.Length < 2) return null;
                byte sag = 0;
                for (int i = 0; i < b.Length - 1; i++) sag = (byte)(sag * 31 + b[i]);
                if (b[b.Length - 1] != sag) return null;
                if (b[0] == 1) return CozEski(b);
                if (b[0] != 2 && b[0] != 3) return null;
                var v = new AtolyeVeri();
                int p = 1;
                p = Ac(b, p, v.Hucre, Yasak);
                p = Ac(b, p, v.OdaHucre, Duvar);
                v.Cikis2DX = S(b[p++], G - 1); v.Cikis2DY = S(b[p++], Y - 1);
                v.Cikis3DX = S(b[p++], OG - 1); v.Cikis3DZ = S(b[p++], OZ - 1);
                v.Karanlik = (b[p++] & 1) != 0;
                v.Salter = Tek(b, ref p, G, Y); v.Bekci = Tek(b, ref p, G, Y);
                v.Plaka = Tek(b, ref p, OG, OZ); v.Hedef = Tek(b, ref p, OG, OZ); v.Saat = Tek(b, ref p, OG, OZ);
                v.Ayna = Tek(b, ref p, OG, OZ); v.Miknatis = Tek(b, ref p, OG, OZ);
                Oku(b, ref p, v.Kutular, EnCokKutu, OG, OZ); Oku(b, ref p, v.Kapilar, EnCokKapi, OG, OZ);
                Oku(b, ref p, v.ZamanSilgi, EnCokZaman, G, Y); Oku(b, ref p, v.ZamanPlatform, EnCokZaman, G, Y);
                Oku(b, ref p, v.Demir, EnCokDemir, G, Y);
                if (b[0] >= 3)
                {
                    v.Pompa = Tek(b, ref p, OG, OZ); v.DevSapan = Tek(b, ref p, OG, OZ); v.Sovale = Tek(b, ref p, OG, OZ);
                    v.MuzikKutusu = Tek(b, ref p, OG, OZ); v.Projektor = Tek(b, ref p, OG, OZ); v.Sepet = Tek(b, ref p, G, Y);
                    Oku(b, ref p, v.Sapanlar, EnCokSapan, G, Y); Oku(b, ref p, v.Notalar, EnCokNota, G, Y);
                    int ns = Math.Min((int)b[p++], EnCokSlayt);
                    for (int i = 0; i < ns; i++) { v.Slaytlar.Add((S(b[p], G - 1), S(b[p + 1], Y - 1), S(b[p + 2], 2))); p += 3; }
                }
                return v;
            }
            catch { return null; }
        }

        static (byte, byte) Tek(byte[] b, ref int p, int gx, int gy)
        {
            byte x = b[p++], y = b[p++];
            return x == Yok ? (Yok, Yok) : (S(x, gx - 1), S(y, gy - 1));
        }

        static void Oku(byte[] b, ref int p, List<(byte, byte)> l, int enCok, int gx, int gy)
        {
            int n = Math.Min((int)b[p++], enCok);
            for (int i = 0; i < n; i++) { l.Add((S(b[p], gx - 1), S(b[p + 1], gy - 1))); p += 2; }
        }

        /// <summary>İlk sürüm kodu: sayfa 2 bit/hücre, kutu ve duvar listesi — v1 code: page 2 bits/cell, box and wall lists</summary>
        static AtolyeVeri CozEski(byte[] b)
        {
            var v = new AtolyeVeri();
            int p = 1;
            for (int i = 0; i < v.Hucre.Length; i += 4)
            {
                int x = b[p++];
                for (int k = 0; k < 4 && i + k < v.Hucre.Length; k++)
                {
                    byte t = (byte)((x >> (k * 2)) & 3);
                    v.Hucre[i + k] = t > Silgi ? Bos : t;
                }
            }
            v.Cikis2DX = S(b[p++], G - 1); v.Cikis2DY = S(b[p++], Y - 1);
            v.Cikis3DX = S(b[p++], OG - 1); v.Cikis3DZ = S(b[p++], OZ - 1);
            int nk = Math.Min((int)b[p++], EnCokKutu);
            for (int i = 0; i < nk; i++) { v.Kutular.Add((S(b[p], OG - 1), S(b[p + 1], OZ - 1))); p += 2; }
            int nd = b[p++];
            for (int i = 0; i < nd; i++) { v.OdaKoy(S(b[p], OG - 1), S(b[p + 1], OZ - 1), Duvar); p += 2; }
            return v;
        }

        static byte S(byte v, int ust) => (byte)Math.Min((int)v, ust);

        // Düzenleme (sunucu) — Editing (server)
        public static bool SayfaBaslangic(int x, int y) => x <= 1 && y >= 1 && y <= 2;  // KAFA'nın doğduğu yer — KAFA's spawn
        public static bool OdaBaslangic(int x, int z) => x <= 2 && z >= 5 && z <= 9;     // BEDEN'in doğduğu yer — BEDEN's spawn

        static bool Ayni((byte, byte) p, int x, int y) => p.Item1 == x && p.Item2 == y;
        static int Bul(List<(byte, byte)> l, int x, int y) => l.FindIndex(k => k.Item1 == x && k.Item2 == y);

        /// <summary>Sayfa aracı: 0 sil,1 blok,2 silgi,3 çıkış,4 kırmızı,5 gizli,6 yasak,7 şalter,8-9 zaman,10 demir,11 bekçi,12 karanlık — Page tool ids</summary>
        public bool Sayfa(int x, int y, byte arac)
        {
            if (arac >= 13) return SayfaYeni(x, y, arac);
            if (arac == 12) { Karanlik = !Karanlik; return true; }
            if (x < 0 || y < 0 || x >= G || y >= Y) return false;
            bool bas = SayfaBaslangic(x, y);
            switch (arac)
            {
                case 0:
                    if (Ayni(Salter, x, y)) { Salter = (Yok, Yok); return true; }
                    if (Ayni(Bekci, x, y)) { Bekci = (Yok, Yok); return true; }
                    int i;
                    if ((i = Bul(ZamanSilgi, x, y)) >= 0) { ZamanSilgi.RemoveAt(i); return true; }
                    if ((i = Bul(ZamanPlatform, x, y)) >= 0) { ZamanPlatform.RemoveAt(i); return true; }
                    if ((i = Bul(Demir, x, y)) >= 0) { Demir.RemoveAt(i); return true; }
                    if (YeniSil(x, y)) return true;
                    if (Al(x, y) == Bos) return false;
                    Koy(x, y, Bos);
                    return true;
                case 1: case 2: case 4: case 5: case 6:
                    byte t = arac == 1 ? Blok : arac == 2 ? Silgi : arac == 4 ? Engel : arac == 5 ? Gizli : Yasak;
                    if (bas || Al(x, y) == t) return false;
                    Koy(x, y, t);
                    return true;
                case 3:
                    if (bas || (Cikis2DX == x && Cikis2DY == y)) return false;
                    Cikis2DX = (byte)x; Cikis2DY = (byte)y;
                    return true;
                case 7:
                    if (bas || Ayni(Salter, x, y)) return false;
                    Salter = ((byte)x, (byte)y);
                    return true;
                case 11:
                    if (Ayni(Bekci, x, y)) return false;
                    Bekci = ((byte)x, (byte)y);
                    return true;
                case 8: return Ekle(ZamanSilgi, x, y, EnCokZaman, bas);
                case 9: return Ekle(ZamanPlatform, x, y, EnCokZaman, bas);
                case 10: return Ekle(Demir, x, y, EnCokDemir, bas);
            }
            return false;
        }

        /// <summary>Yeni sayfa araçları: 13 balon sepeti, 14 sapan, 15 nota, 16-18 slayt platformu (orman, deniz, şehir) — New page tools</summary>
        bool SayfaYeni(int x, int y, byte arac)
        {
            if (x < 0 || y < 0 || x >= G || y >= Y || SayfaBaslangic(x, y)) return false;
            switch (arac)
            {
                case 13: if (Ayni(Sepet, x, y)) return false; Sepet = ((byte)x, (byte)y); return true;
                case 14: return Ekle(Sapanlar, x, y, EnCokSapan, false);
                case 15: return Ekle(Notalar, x, y, EnCokNota, false);
                case 16: case 17: case 18:
                {
                    byte s = (byte)(arac - 16);
                    int i = Slaytlar.FindIndex(k => k.x == x && k.y == y);
                    if (i >= 0) { if (Slaytlar[i].s == s) return false; Slaytlar[i] = ((byte)x, (byte)y, s); return true; }
                    if (Slaytlar.Count >= EnCokSlayt) return false;
                    Slaytlar.Add(((byte)x, (byte)y, s));
                    return true;
                }
            }
            return false;
        }

        /// <summary>Hücredeki yeni sayfa parçasını kaldırır — Removes a new page part from the cell</summary>
        bool YeniSil(int x, int y)
        {
            int i;
            if (Ayni(Sepet, x, y)) { Sepet = (Yok, Yok); return true; }
            if ((i = Bul(Sapanlar, x, y)) >= 0) { Sapanlar.RemoveAt(i); return true; }
            if ((i = Bul(Notalar, x, y)) >= 0) { Notalar.RemoveAt(i); return true; }
            if ((i = Slaytlar.FindIndex(k => k.x == x && k.y == y)) >= 0) { Slaytlar.RemoveAt(i); return true; }
            return false;
        }

        static bool Ekle(List<(byte, byte)> l, int x, int y, int enCok, bool yasak)
        {
            if (yasak || Bul(l, x, y) >= 0 || l.Count >= enCok) return false;
            l.Add(((byte)x, (byte)y));
            return true;
        }

        bool OdaDolu(int x, int z) =>
            Bul(Kutular, x, z) >= 0 || Bul(Kapilar, x, z) >= 0 || Ayni(Plaka, x, z) || Ayni(Hedef, x, z) ||
            Ayni(Saat, x, z) || Ayni(Ayna, x, z) || Ayni(Miknatis, x, z) || (Cikis3DX == x && Cikis3DZ == z) ||
            Ayni(Pompa, x, z) || Ayni(DevSapan, x, z) || Ayni(Sovale, x, z) || Ayni(MuzikKutusu, x, z) || Ayni(Projektor, x, z);

        /// <summary>Oda aracı: 0 sil,1 kutu,2 duvar,3 çıkış,4 kapı,5 plaka,6 hedef,7 çukur,8 cam,9 sahte cam,10 saat,11 ayna,12 mıknatıs, 13 pompa,14 dev sapan,15 şövale,16 müzik kutusu,17 slayt makinesi — Room tool ids</summary>
        public bool Oda(int x, int z, byte arac)
        {
            if (x < 0 || z < 0 || x >= OG || z >= OZ) return false;
            bool bas = OdaBaslangic(x, z);
            byte h = OdaAl(x, z);
            int i;
            switch (arac)
            {
                case 0:
                    if ((i = Bul(Kutular, x, z)) >= 0) { Kutular.RemoveAt(i); return true; }
                    if ((i = Bul(Kapilar, x, z)) >= 0) { Kapilar.RemoveAt(i); return true; }
                    if (Ayni(Plaka, x, z)) { Plaka = (Yok, Yok); return true; }
                    if (Ayni(Hedef, x, z)) { Hedef = (Yok, Yok); return true; }
                    if (Ayni(Saat, x, z)) { Saat = (Yok, Yok); return true; }
                    if (Ayni(Ayna, x, z)) { Ayna = (Yok, Yok); return true; }
                    if (Ayni(Miknatis, x, z)) { Miknatis = (Yok, Yok); return true; }
                    if (Ayni(Pompa, x, z)) { Pompa = (Yok, Yok); return true; }
                    if (Ayni(DevSapan, x, z)) { DevSapan = (Yok, Yok); return true; }
                    if (Ayni(Sovale, x, z)) { Sovale = (Yok, Yok); return true; }
                    if (Ayni(MuzikKutusu, x, z)) { MuzikKutusu = (Yok, Yok); return true; }
                    if (Ayni(Projektor, x, z)) { Projektor = (Yok, Yok); return true; }
                    if (h == Zemin) return false;
                    OdaKoy(x, z, Zemin);
                    return true;
                case 2: case 7: case 8: case 9:
                    byte t = arac == 2 ? Duvar : arac == 7 ? Cukur : arac == 8 ? Cam : SahteCam;
                    if (bas || h == t || OdaDolu(x, z)) return false;
                    if ((t == Cam || t == SahteCam) && h != Cam && h != SahteCam && CamSayisi() >= EnCokCam) return false;
                    OdaKoy(x, z, t);
                    return true;
            }
            if (bas || h != Zemin || OdaDolu(x, z))
            {
                if (arac != 3 || !(Cikis3DX == x && Cikis3DZ == z)) return false;
            }
            switch (arac)
            {
                case 1: if (Kutular.Count >= EnCokKutu) return false; Kutular.Add(((byte)x, (byte)z)); return true;
                case 3: if (Cikis3DX == x && Cikis3DZ == z) return false; Cikis3DX = (byte)x; Cikis3DZ = (byte)z; return true;
                case 4: if (Kapilar.Count >= EnCokKapi) return false; Kapilar.Add(((byte)x, (byte)z)); return true;
                case 5: Plaka = ((byte)x, (byte)z); return true;
                case 6: Hedef = ((byte)x, (byte)z); return true;
                case 10: Saat = ((byte)x, (byte)z); return true;
                case 11: Ayna = ((byte)x, (byte)z); return true;
                case 12: Miknatis = ((byte)x, (byte)z); return true;
                case 13: Pompa = ((byte)x, (byte)z); return true;
                case 14: DevSapan = ((byte)x, (byte)z); return true;
                case 15: Sovale = ((byte)x, (byte)z); return true;
                case 16: MuzikKutusu = ((byte)x, (byte)z); return true;
                case 17: Projektor = ((byte)x, (byte)z); return true;
            }
            return false;
        }
    }
}

namespace KafaNereye
{
    /// <summary>Atölye bölümleri bu bilgisayarda saklanır (en çok 10, ad + kod) — Workshop levels saved locally (max 10, name + code)</summary>
    public static class AtolyeKayit
    {
        public const int EnCok = 10;

        public static int Sayi => UnityEngine.Mathf.Clamp(UnityEngine.PlayerPrefs.GetInt("kn_atolye_sayi", 0), 0, EnCok);
        public static string Ad(int i) => UnityEngine.PlayerPrefs.GetString("kn_atolye_ad_" + i, "Bölümüm " + (i + 1));
        public static string Kod(int i) => UnityEngine.PlayerPrefs.GetString("kn_atolye_kod_" + i, "");

        /// <summary>Aynı ad varsa üstüne yazar; yer yoksa -1 — Overwrites same name; -1 if full</summary>
        public static int Kaydet(string ad, string kod)
        {
            int n = Sayi;
            for (int i = 0; i < n; i++)
                if (Ad(i) == ad) { Yaz(i, ad, kod); return i; }
            if (n >= EnCok) return -1;
            Yaz(n, ad, kod);
            UnityEngine.PlayerPrefs.SetInt("kn_atolye_sayi", n + 1);
            UnityEngine.PlayerPrefs.Save();
            return n;
        }

        static void Yaz(int i, string ad, string kod)
        {
            UnityEngine.PlayerPrefs.SetString("kn_atolye_ad_" + i, ad);
            UnityEngine.PlayerPrefs.SetString("kn_atolye_kod_" + i, kod);
            UnityEngine.PlayerPrefs.Save();
        }

        public static void Sil(int i)
        {
            int n = Sayi;
            if (i < 0 || i >= n) return;
            for (int k = i; k < n - 1; k++) Yaz(k, Ad(k + 1), Kod(k + 1));
            UnityEngine.PlayerPrefs.DeleteKey("kn_atolye_ad_" + (n - 1));
            UnityEngine.PlayerPrefs.DeleteKey("kn_atolye_kod_" + (n - 1));
            UnityEngine.PlayerPrefs.SetInt("kn_atolye_sayi", n - 1);
            UnityEngine.PlayerPrefs.Save();
        }

        public static string YeniAd()
        {
            for (int k = 1; k <= 99; k++)
            {
                string ad = "Bölümüm " + k;
                bool var_ = false;
                for (int i = 0; i < Sayi; i++) if (Ad(i) == ad) { var_ = true; break; }
                if (!var_) return ad;
            }
            return "Bölümüm";
        }
    }
}
