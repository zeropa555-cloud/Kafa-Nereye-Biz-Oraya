using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

/// <summary>
/// Menü: Kafa Nereye > Dışa Aktar.
/// Tek tıkla Windows build alır (proje klasöründeki Build/ altına, tarihli klasör),
/// istenirse arkadaşa göndermek için zip'ler, test için iki pencere açar.
/// </summary>
public static class DisaAktar
{
    const string SahneYolu = "Assets/Revize/Sahneler/Revize.unity";
    const string ExeAdi = "KafaNereyeBizOraya.exe";
    const string SonBuildAnahtari = "KafaNereye_SonBuild";

    static string ProjeKoku => Path.GetDirectoryName(Application.dataPath);
    static string BuildKoku => Path.Combine(ProjeKoku, "Build");

    static string SonBuild
    {
        get => EditorPrefs.GetString(SonBuildAnahtari, "");
        set => EditorPrefs.SetString(SonBuildAnahtari, value);
    }

    // ---------------------------------------------------------------------
    [MenuItem("Kafa Nereye/Dışa Aktar/Windows Build Al", false, 100)]
    public static void BuildAl() => Al(false);

    [MenuItem("Kafa Nereye/Dışa Aktar/Build Al + Zip'le (arkadaşına gönder)", false, 101)]
    public static void BuildAlZip() => Al(true);

    [MenuItem("Kafa Nereye/Dışa Aktar/Son Build'i Çalıştır (2 pencere, test)", false, 120)]
    public static void IkiPencere()
    {
        string exe = Path.Combine(SonBuild, ExeAdi);
        if (!File.Exists(exe))
        {
            EditorUtility.DisplayDialog("Dışa Aktar", "Önce bir build al.", "Tamam");
            return;
        }
        // Yan yana iki pencere: biri odayı açar, diğeri katılır (aynı bilgisayarda deneme)
        Baslat(exe, "-screen-fullscreen 0 -screen-width 960 -screen-height 540");
        Baslat(exe, "-screen-fullscreen 0 -screen-width 960 -screen-height 540");
    }

    [MenuItem("Kafa Nereye/Dışa Aktar/Son Build'i Çalıştır (2 pencere, test)", true)]
    static bool IkiPencereGecerli() => Directory.Exists(SonBuild);

    [MenuItem("Kafa Nereye/Dışa Aktar/Build Klasörünü Aç", false, 121)]
    public static void KlasoruAc()
    {
        Directory.CreateDirectory(BuildKoku);
        EditorUtility.RevealInFinder(Directory.Exists(SonBuild) ? Path.Combine(SonBuild, ExeAdi) : BuildKoku);
    }

    // ---------------------------------------------------------------------
    static void Al(bool zip)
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
        if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // Oyun ayarları: ad, ekran, kalite (sahne kurucuyla aynı)
        PlayerSettings.companyName = "Varkhun";
        PlayerSettings.productName = "Kafa Nereye Biz Oraya";
        RevizeSahneKurucu.OyuncuAyarlari();
        EnsureBuildListesi();

        string klasor = Path.Combine(BuildKoku, "KafaNereye_" + DateTime.Now.ToString("yyyy-MM-dd_HHmm"));
        var secenek = new BuildPlayerOptions
        {
            scenes = new[] { SahneYolu },
            locationPathName = Path.Combine(klasor, ExeAdi),
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None,
        };

        BuildReport rapor = BuildPipeline.BuildPlayer(secenek);
        var ozet = rapor.summary;
        if (ozet.result != BuildResult.Succeeded)
        {
            EditorUtility.DisplayDialog("Build alınamadı",
                $"Sonuç: {ozet.result}, hata sayısı: {ozet.totalErrors}\nAyrıntı için Console'a bak.", "Tamam");
            return;
        }

        // Unity'nin build'e koyduğu hata ayıklama klasörü gönderirken gereksiz
        foreach (var d in Directory.GetDirectories(klasor, "*BurstDebugInformation_DoNotShip"))
            try { Directory.Delete(d, true); } catch { }

        SonBuild = klasor;
        string mesaj = $"Build hazır ({ozet.totalSize / (1024f * 1024f):0} MB, {ozet.totalTime.TotalSeconds:0} sn).\n{klasor}";

        if (zip)
        {
            string zipYolu = klasor + ".zip";
            try
            {
                EditorUtility.DisplayProgressBar("Dışa Aktar", "Zip'leniyor...", 0.5f);
                if (File.Exists(zipYolu)) File.Delete(zipYolu);
                ZipFile.CreateFromDirectory(klasor, zipYolu, System.IO.Compression.CompressionLevel.Optimal, true);
                mesaj += $"\n\nZip: {Path.GetFileName(zipYolu)} ({new FileInfo(zipYolu).Length / (1024f * 1024f):0} MB)\nBunu arkadaşına gönder; açıp {ExeAdi} ile çalıştırsın.";
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                mesaj += "\n\nZip'lenemedi (Console'a bak). Klasörü elle zip'leyebilirsin.";
            }
            finally { EditorUtility.ClearProgressBar(); }
        }

        mesaj += "\n\nİlk açılışta Windows güvenlik duvarı sorarsa 'İzin ver' de (LAN ve online için).";
        int secim = EditorUtility.DisplayDialogComplex("Kafa Nereye Biz Oraya", mesaj, "Klasörü aç", "Kapat", "2 pencere çalıştır");
        if (secim == 0) EditorUtility.RevealInFinder(zip ? klasor + ".zip" : Path.Combine(klasor, ExeAdi));
        else if (secim == 2) IkiPencere();
    }

    /// <summary>Build listesinde revize sahnesi ilk sırada ve açık olsun.</summary>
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
