// ============================================================================
// Kafa Nereye Biz Oraya · DisaAktar.cs
// Mekanik: Editör menüsünden tek tıkla Windows ve Mac build alır, arkadaşa göndermek için zip'ler
//          ve test için iki pencere açar.
// Neden:   Build ve paylaşım adımlarını tek tıkla yapmak için.
// ============================================================================

// Editör menüsünden tek tıkla Windows ve Mac build alır, arkadaşa göndermek için zip'ler ve test için iki pencere açar.
// Editor menu that builds Windows and Mac with one click, zips them for sharing and opens two windows for testing.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

/// <summary>Mac build'i Windows'tan alınır (Mac Build Support gerekli); zip'e ad-hoc imzalayan ilk açılış betiği konur — Mac built on Windows; zip has first-run script</summary>
public static class DisaAktar
{
    enum Hedef { Windows, Mac }

    const string SahneYolu = "Assets/Revize/Sahneler/Revize.unity";
    const string ExeAdi = "KafaNereyeBizOraya.exe";
    const string MacUygulamaAdi = "Kafa Nereye Biz Oraya.app";
    const string MacBetikAdi = "Mac_Ilk_Acilis.command";
    const string SonBuildAnahtari = "KafaNereye_SonBuild";

    static string ProjeKoku => Path.GetDirectoryName(Application.dataPath);
    static string BuildKoku => Path.Combine(ProjeKoku, "Build");

    static string SonBuild
    {
        get => EditorPrefs.GetString(SonBuildAnahtari, "");
        set => EditorPrefs.SetString(SonBuildAnahtari, value);
    }

    [MenuItem("Kafa Nereye/Dışa Aktar/Windows Build Al", false, 100)]
    public static void BuildAl() => Calistir(new[] { Hedef.Windows }, false);

    [MenuItem("Kafa Nereye/Dışa Aktar/Windows Build Al + Zip'le (arkadaşına gönder)", false, 101)]
    public static void BuildAlZip() => Calistir(new[] { Hedef.Windows }, true);

    [MenuItem("Kafa Nereye/Dışa Aktar/Mac Build Al + Zip'le", false, 102)]
    public static void MacBuildAl() => Calistir(new[] { Hedef.Mac }, true);

    [MenuItem("Kafa Nereye/Dışa Aktar/Windows + Mac İkisi Birden (Zip'li)", false, 103)]
    public static void IkisiBirden() => Calistir(new[] { Hedef.Windows, Hedef.Mac }, true);

    [MenuItem("Kafa Nereye/Dışa Aktar/Son Build'i Çalıştır (2 pencere, test)", false, 120)]
    public static void IkiPencere()
    {
        string exe = Path.Combine(SonBuild, ExeAdi);
        if (!File.Exists(exe))
        {
            EditorUtility.DisplayDialog("Dışa Aktar", "Önce bir Windows build al.", "Tamam");
            return;
        }
        // Yan yana iki pencere: biri odayı açar, diğeri katılır — Two side-by-side windows: one hosts, one joins
        Baslat(exe, "-screen-fullscreen 0 -screen-width 960 -screen-height 540");
        Baslat(exe, "-screen-fullscreen 0 -screen-width 960 -screen-height 540");
    }

    [MenuItem("Kafa Nereye/Dışa Aktar/Son Build'i Çalıştır (2 pencere, test)", true)]
    static bool IkiPencereGecerli() => Directory.Exists(SonBuild);

    [MenuItem("Kafa Nereye/Dışa Aktar/Build Klasörünü Aç", false, 121)]
    public static void KlasoruAc()
    {
        Directory.CreateDirectory(BuildKoku);
        EditorUtility.RevealInFinder(BuildKoku);
    }

    static void Calistir(Hedef[] hedefler, bool zip)
    {
        if (!File.Exists(SahneYolu))
        {
            EditorUtility.DisplayDialog("Dışa Aktar",
                "Revize sahnesi yok.\nÖnce: Kafa Nereye > Revize Sahnesini Kur", "Tamam");
            return;
        }
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Dışa Aktar", "Önce Play modundan çık.", "Tamam");
            return;
        }
        if (hedefler.Contains(Hedef.Mac) &&
            !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX))
        {
            EditorUtility.DisplayDialog("Mac modülü kurulu değil",
                "Mac build'i için Unity'ye Mac modülünü eklemen lazım:\n\n" +
                "Unity Hub > Installs > " + Application.unityVersion + " > ⚙ (dişli) > Add modules >\n" +
                "\"Mac Build Support (Mono)\" işaretle > Install.\n\n" +
                "Kurulunca Unity'yi kapatıp aç, bu menüyü yeniden çalıştır.", "Tamam");
            return;
        }
        if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // Oyun ayarları: ad, ekran, kalite (sahne kurucuyla aynı) — Player settings: name, screen, quality (same as scene builder)
        PlayerSettings.companyName = "Varkhun";
        PlayerSettings.productName = "Kafa Nereye Biz Oraya";
        RevizeSahneKurucu.OyuncuAyarlari();
        EnsureBuildListesi();

        string tarih = DateTime.Now.ToString("yyyy-MM-dd_HHmm");
        var mesajlar = new List<string>();
        string acilacak = null;
        foreach (var h in hedefler)
        {
            string sonuc = h == Hedef.Windows ? WindowsAl(tarih, zip, out string yol) : MacAl(tarih, out yol);
            if (sonuc == null) return;
            mesajlar.Add(sonuc);
            acilacak = yol;
        }

        string mesaj = string.Join("\n\n", mesajlar);
        bool winVar = hedefler.Contains(Hedef.Windows);
        int secim = winVar
            ? EditorUtility.DisplayDialogComplex("Kafa Nereye Biz Oraya", mesaj, "Klasörü aç", "Kapat", "2 pencere çalıştır")
            : (EditorUtility.DisplayDialog("Kafa Nereye Biz Oraya", mesaj, "Klasörü aç", "Kapat") ? 0 : 1);
        if (secim == 0) EditorUtility.RevealInFinder(acilacak ?? BuildKoku);
        else if (secim == 2) IkiPencere();
    }

    static BuildReport Al(BuildTarget hedef, string konum)
    {
        var secenek = new BuildPlayerOptions
        {
            scenes = new[] { SahneYolu },
            locationPathName = konum,
            target = hedef,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None,
        };
        return BuildPipeline.BuildPlayer(secenek);
    }

    static bool Basarili(BuildReport rapor, string ad)
    {
        var ozet = rapor.summary;
        if (ozet.result == BuildResult.Succeeded) return true;
        EditorUtility.DisplayDialog(ad + " build'i alınamadı",
            $"Sonuç: {ozet.result}, hata sayısı: {ozet.totalErrors}\nAyrıntı için Console'a bak.", "Tamam");
        return false;
    }

    static void HataAyiklamaKlasorleriniSil(string klasor)
    {
        // Unity'nin hata ayıklama klasörleri (_DoNotShip) gönderirken gereksiz — Unity's _DoNotShip debug folders aren't needed for sharing
        foreach (var d in Directory.GetDirectories(klasor, "*_DoNotShip"))
            try { Directory.Delete(d, true); } catch { }
    }

    // Windows build — Windows build
    static string WindowsAl(string tarih, bool zip, out string acilacak)
    {
        acilacak = null;
        string klasor = Path.Combine(BuildKoku, "KafaNereye_Windows_" + tarih);
        var rapor = Al(BuildTarget.StandaloneWindows64, Path.Combine(klasor, ExeAdi));
        if (!Basarili(rapor, "Windows")) return null;
        HataAyiklamaKlasorleriniSil(klasor);
        SonBuild = klasor;
        acilacak = Path.Combine(klasor, ExeAdi);

        var ozet = rapor.summary;
        string mesaj = $"WINDOWS hazır ({ozet.totalSize / (1024f * 1024f):0} MB, {ozet.totalTime.TotalSeconds:0} sn).";
        if (zip)
        {
            string zipYolu = klasor + ".zip";
            try
            {
                EditorUtility.DisplayProgressBar("Dışa Aktar", "Windows zip'leniyor...", 0.5f);
                if (File.Exists(zipYolu)) File.Delete(zipYolu);
                ZipFile.CreateFromDirectory(klasor, zipYolu, System.IO.Compression.CompressionLevel.Optimal, true);
                mesaj += $"\nZip: {Path.GetFileName(zipYolu)} ({new FileInfo(zipYolu).Length / (1024f * 1024f):0} MB). Açıp {ExeAdi} ile çalıştırsın.";
                acilacak = zipYolu;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                mesaj += "\nZip'lenemedi (Console'a bak). Klasörü elle zip'leyebilirsin.";
            }
            finally { EditorUtility.ClearProgressBar(); }
        }
        mesaj += "\nİlk açılışta Windows güvenlik duvarı sorarsa 'İzin ver' desin (LAN ve online için).";
        return mesaj;
    }

    // Mac build — Mac build
    static string MacAl(string tarih, out string acilacak)
    {
        acilacak = null;
        // Intel (x64): Windows'ta imzasız Apple Silicon kodu açılmaz; Intel kodu M serisinde Rosetta ile çalışır — Unsigned arm64 won't launch; x64 runs via Rosetta
        MimariAyarla("x64");
        MikrofonAciklamasi();

        string klasor = Path.Combine(BuildKoku, "KafaNereye_Mac_" + tarih);
        string uygulama = Path.Combine(klasor, MacUygulamaAdi);
        var rapor = Al(BuildTarget.StandaloneOSX, uygulama);
        if (!Basarili(rapor, "Mac")) return null;
        HataAyiklamaKlasorleriniSil(klasor);

        InfoPlistDuzelt(uygulama);
        Yaz(Path.Combine(klasor, MacBetikAdi), MacBetik);
        Yaz(Path.Combine(klasor, "OKU_BENI.txt"), MacOkuBeni);

        var ozet = rapor.summary;
        string mesaj = $"MAC hazır ({ozet.totalSize / (1024f * 1024f):0} MB, {ozet.totalTime.TotalSeconds:0} sn).";
        string zipYolu = klasor + ".zip";
        try
        {
            EditorUtility.DisplayProgressBar("Dışa Aktar", "Mac zip'leniyor (çalıştırma izinleriyle)...", 0.5f);
            UnixZip(klasor, zipYolu);
            mesaj += $"\nZip: {Path.GetFileName(zipYolu)} ({new FileInfo(zipYolu).Length / (1024f * 1024f):0} MB).\n" +
                     "Mac'teki arkadaşın zip'i açıp içindeki OKU_BENI.txt'deki tek adımı yapsın (sadece ilk sefer).\n" +
                     "Önemli: Mac'e klasörü değil ZIP'i gönder; yoksa çalıştırma izinleri kaybolur.";
            acilacak = zipYolu;
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            mesaj += "\nZip'lenemedi (Console'a bak).";
            acilacak = klasor;
        }
        finally { EditorUtility.ClearProgressBar(); }
        return mesaj;
    }

    /// <summary>Mac mimarisini ayarlar; Mac modülü yoksa sessizce geçer — Sets Mac architecture; silently skips if module missing</summary>
    static void MimariAyarla(string deger)
    {
        try
        {
            Type tip = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("UnityEditor.OSXStandalone.UserBuildSettings"))
                .FirstOrDefault(t => t != null);
            var ozellik = tip?.GetProperty("architecture",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (ozellik == null) return;
            ozellik.SetValue(null, Enum.Parse(ozellik.PropertyType, deger));
        }
        catch (Exception e) { Debug.LogWarning("Mac mimarisi ayarlanamadı: " + e.Message); }
    }

    static void MikrofonAciklamasi()
    {
        try
        {
            var ayarlar = Resources.FindObjectsOfTypeAll<PlayerSettings>().FirstOrDefault();
            if (ayarlar == null) return;
            var so = new SerializedObject(ayarlar);
            var p = so.FindProperty("microphoneUsageDescription");
            if (p != null && string.IsNullOrEmpty(p.stringValue))
            {
                p.stringValue = "Sesli sohbet için mikrofon gerekiyor.";
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        catch (Exception e) { Debug.LogWarning("Mikrofon açıklaması yazılamadı: " + e.Message); }
    }

    /// <summary>Mac izin pencereleri için açıklamaları ekler (yoksa) — Adds Mac permission prompt descriptions if missing</summary>
    static void InfoPlistDuzelt(string uygulama)
    {
        string plist = Path.Combine(uygulama, "Contents", "Info.plist");
        if (!File.Exists(plist)) return;
        string t = File.ReadAllText(plist);
        int son = t.LastIndexOf("</dict>", StringComparison.Ordinal);
        if (son < 0) return;
        var ek = new StringBuilder();
        if (!t.Contains("NSMicrophoneUsageDescription"))
            ek.Append("\t<key>NSMicrophoneUsageDescription</key>\n\t<string>Sesli sohbet için mikrofon gerekiyor.</string>\n");
        if (!t.Contains("NSLocalNetworkUsageDescription"))
            ek.Append("\t<key>NSLocalNetworkUsageDescription</key>\n\t<string>Aynı ağdaki arkadaşının odasını bulmak için.</string>\n");
        if (ek.Length == 0) return;
        File.WriteAllText(plist, t.Insert(son, ek.ToString()), new UTF8Encoding(false));
    }

    static void Yaz(string yol, string metin) =>
        File.WriteAllText(yol, metin.Replace("\r\n", "\n"), new UTF8Encoding(false)); // Mac: LF satır sonu, BOM yok — Mac: LF line endings, no BOM

    const string MacBetik =
@"#!/bin/bash
# Kafa Nereye Biz Oraya: Mac'te ilk açılış (sadece bir kere gerekir)
cd ""$(dirname ""$0"")"" || exit 1
APP=""Kafa Nereye Biz Oraya.app""
echo ""Kafa Nereye Biz Oraya hazırlanıyor...""
xattr -cr ""$APP"" 2>/dev/null
chmod +x ""$APP""/Contents/MacOS/* 2>/dev/null
codesign --force --deep --sign - ""$APP"" >/dev/null 2>&1
xattr -cr ""$APP"" 2>/dev/null
open ""$APP""
echo ""Hazır! Bundan sonra oyunu doğrudan çift tıklayarak açabilirsin.""
";

    const string MacOkuBeni =
@"KAFA NEREYE BİZ ORAYA (Mac)
============================

İLK AÇILIŞ (sadece bir kere):
1) Terminal'i aç: Cmd + Boşluk, ""Terminal"" yaz, Enter.
2) Şunu yaz ve sonuna bir boşluk bırak:   bash
3) Bu klasördeki Mac_Ilk_Acilis.command dosyasını Terminal penceresine sürükle.
4) Enter'a bas. Oyun açılır.

Mikrofon ve ""yerel ağ"" izni sorarsa İzin Ver de (sesli sohbet ve LAN için).
Bundan sonra ""Kafa Nereye Biz Oraya"" uygulamasına çift tıklaman yeter.

Neden? Oyun App Store'dan gelmediği için Mac ilk seferde açmaya izin vermez.
Betik oyunu senin Mac'inde onaylar; başka hiçbir şeye dokunmaz.

Apple Silicon (M1/M2/M3) Mac'lerde ilk açılışta ""Rosetta"" kurulmasını isterse Yükle de.
";

    // Unix izinli zip (Windows'un zip'i çalıştırma iznini yazamaz) — Unix-permission zip (Windows zip can't store the exec bit)
    static void UnixZip(string klasor, string zipYolu)
    {
        if (File.Exists(zipYolu)) File.Delete(zipYolu);
        string ust = Path.GetDirectoryName(Path.GetFullPath(klasor).TrimEnd('\\', '/'));
        var dizinler = new List<string> { klasor };
        dizinler.AddRange(Directory.GetDirectories(klasor, "*", SearchOption.AllDirectories));
        var dosyalar = Directory.GetFiles(klasor, "*", SearchOption.AllDirectories);
        var merkez = new List<(byte[] ad, uint crc, uint csize, uint usize, ushort yontem, uint dis, uint ofset)>();
        DosZamani(DateTime.Now, out ushort saat, out ushort gun);

        using (var fs = new FileStream(zipYolu, FileMode.Create, FileAccess.ReadWrite))
        using (var w = new BinaryWriter(fs))
        {
            foreach (var d in dizinler)
            {
                byte[] ad = Encoding.UTF8.GetBytes(Goreli(ust, d) + "/");
                uint ofset = (uint)fs.Position;
                YerelBaslik(w, ad, 0, saat, gun, 0, 0, 0);
                merkez.Add((ad, 0, 0, 0, 0, (0x41EDu << 16) | 0x10u, ofset)); // drwxr-xr-x
            }
            for (int i = 0; i < dosyalar.Length; i++)
            {
                string f = dosyalar[i];
                if (i % 20 == 0) EditorUtility.DisplayProgressBar("Dışa Aktar", "Mac zip'leniyor: " + Path.GetFileName(f), (float)i / dosyalar.Length);
                string goreli = Goreli(ust, f);
                byte[] ad = Encoding.UTF8.GetBytes(goreli);
                bool calisir = goreli.Contains("/Contents/MacOS/") || goreli.EndsWith(".command") || goreli.EndsWith(".dylib");
                uint mod = calisir ? 0x81EDu : 0x81A4u; // -rwxr-xr-x : -rw-r--r--
                uint ofset = (uint)fs.Position;
                if (new FileInfo(f).Length == 0)
                {
                    // Boş dosya sıkıştırılmaz (boş deflate akışı bazı açıcıları bozar) — Empty files stored raw (empty deflate breaks some unzippers)
                    YerelBaslik(w, ad, 0, saat, gun, 0, 0, 0);
                    merkez.Add((ad, 0, 0, 0, 0, mod << 16, ofset));
                    continue;
                }
                YerelBaslik(w, ad, 8, saat, gun, 0, 0, 0);
                long veriBasi = fs.Position;
                uint crc = 0xFFFFFFFFu; long boy = 0;
                using (var giris = File.OpenRead(f))
                using (var ds = new DeflateStream(fs, System.IO.Compression.CompressionLevel.Optimal, true))
                {
                    var tampon = new byte[1 << 16]; int n;
                    while ((n = giris.Read(tampon, 0, tampon.Length)) > 0)
                    {
                        crc = Crc32(crc, tampon, n);
                        boy += n;
                        ds.Write(tampon, 0, n);
                    }
                }
                crc ^= 0xFFFFFFFFu;
                long veriSonu = fs.Position;
                uint csize = (uint)(veriSonu - veriBasi);
                fs.Position = ofset + 14;
                w.Write(crc); w.Write(csize); w.Write((uint)boy);
                fs.Position = veriSonu;
                merkez.Add((ad, crc, csize, (uint)boy, 8, mod << 16, ofset));
            }

            uint cdBasi = (uint)fs.Position;
            foreach (var m in merkez)
            {
                w.Write(0x02014b50u);
                w.Write((ushort)0x031E);          // Unix'te oluşturuldu: izinler okunsun — Made on Unix so permissions are read
                w.Write((ushort)20);
                w.Write((ushort)0x0800);
                w.Write(m.yontem);
                w.Write(saat); w.Write(gun);
                w.Write(m.crc); w.Write(m.csize); w.Write(m.usize);
                w.Write((ushort)m.ad.Length);
                w.Write((ushort)0); w.Write((ushort)0); w.Write((ushort)0); w.Write((ushort)0);
                w.Write(m.dis);
                w.Write(m.ofset);
                w.Write(m.ad);
            }
            uint cdBoy = (uint)fs.Position - cdBasi;
            w.Write(0x06054b50u);
            w.Write((ushort)0); w.Write((ushort)0);
            w.Write((ushort)merkez.Count); w.Write((ushort)merkez.Count);
            w.Write(cdBoy); w.Write(cdBasi);
            w.Write((ushort)0);
        }
    }

    static string Goreli(string ust, string yol) =>
        Path.GetFullPath(yol).Substring(ust.Length).TrimStart('\\', '/').Replace('\\', '/');

    static void YerelBaslik(BinaryWriter w, byte[] ad, ushort yontem, ushort saat, ushort gun, uint crc, uint csize, uint usize)
    {
        w.Write(0x04034b50u);
        w.Write((ushort)20);
        w.Write((ushort)0x0800);
        w.Write(yontem);
        w.Write(saat); w.Write(gun);
        w.Write(crc); w.Write(csize); w.Write(usize);
        w.Write((ushort)ad.Length);
        w.Write((ushort)0);
        w.Write(ad);
    }

    static void DosZamani(DateTime t, out ushort saat, out ushort gun)
    {
        saat = (ushort)((t.Hour << 11) | (t.Minute << 5) | (t.Second / 2));
        gun = (ushort)(((t.Year - 1980) << 9) | (t.Month << 5) | t.Day);
    }

    static uint[] crcTablo;
    static uint Crc32(uint crc, byte[] veri, int n)
    {
        if (crcTablo == null)
        {
            crcTablo = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint c = i;
                for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                crcTablo[i] = c;
            }
        }
        for (int i = 0; i < n; i++) crc = crcTablo[(crc ^ veri[i]) & 0xFF] ^ (crc >> 8);
        return crc;
    }

    static void EnsureBuildListesi()
    {
        var liste = EditorBuildSettings.scenes.Where(s => s.path != SahneYolu)
            .Select(s => new EditorBuildSettingsScene(s.path, false)).ToList();
        liste.Insert(0, new EditorBuildSettingsScene(SahneYolu, true));
        EditorBuildSettings.scenes = liste.ToArray();
    }

    static void Baslat(string exe, string arg)
    {
        try { Process.Start(new ProcessStartInfo(exe, arg) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(exe) }); }
        catch (Exception e) { Debug.LogException(e); }
    }
}
