# Bitiş filmi render sürücüsü: ortak bölümü ve üç kapanışı sırayla, ayrı Blender süreçlerinde çizer (biten seti atlar);
# sonra her kapanışı ortak bölümün arkasına ekleyip Unity'nin Resources/Bitis klasörüne üç film yazar.
# Ending film render driver: renders the shared part and the three closings one by one in separate Blender processes (skips finished sets);
# then joins each closing after the shared part and writes three films into Unity's Resources/Bitis folder.
import subprocess, os, time, bpy
KOK = os.path.dirname(os.path.abspath(__file__))
PROJE = os.path.dirname(KOK)
MODEL = os.path.join(PROJE, "Assets", "Revize", "Modeller")
ANI = os.path.join(KOK, "ani")
CIKTI = os.path.join(KOK, "cikti")
HEDEF = os.path.join(PROJE, "Assets", "Revize", "Resources", "Bitis")
os.makedirs(CIKTI, exist_ok=True); os.makedirs(HEDEF, exist_ok=True)
SETLER = ["ortak", "bulusma", "birlesme", "altin"]
log = open(os.path.join(KOK, "log.txt"), "a", encoding="utf-8")
def yaz(m):
    log.write(time.strftime("%H:%M:%S ") + m + "\n"); log.flush(); print(m)
yaz("basladi / started")
for s in SETLER:
    if os.path.exists(os.path.join(CIKTI, "bitti_%s.txt" % s)):
        yaz(s + " zaten bitti / already done"); continue
    t0 = time.time(); yaz(s + " basliyor / starting")
    r = subprocess.run([bpy.app.binary_path, "-b", "--factory-startup", "--python", os.path.join(KOK, "bitis.py"), "--",
                        "--set", s, "--m", MODEL, "--ani", ANI, "--cikti", CIKTI, "--ornek", "48"],
                       stdout=open(os.path.join(KOK, "log_%s.txt" % s), "w", encoding="utf-8", errors="replace"), stderr=subprocess.STDOUT)
    yaz("%s bitti / done  kod=%d  %.0f sn" % (s, r.returncode, time.time() - t0))
# Birleştirme: ortak + kapanış → Bitis_<Ad>.mp4 — joining: shared + closing → Bitis_<Name>.mp4
ADLAR = {"bulusma": "Bitis_Bulusma", "birlesme": "Bitis_Birlesme", "altin": "Bitis_Altin"}
for s, ad in ADLAR.items():
    t0 = time.time()
    r = subprocess.run([bpy.app.binary_path, "-b", "--factory-startup", "--python", os.path.join(KOK, "birlestir.py"), "--",
                        os.path.join(CIKTI, "ortak_0001-0720.mp4"), os.path.join(CIKTI, "%s_0721-0960.mp4" % s), os.path.join(HEDEF, ad + ".mp4")],
                       stdout=open(os.path.join(KOK, "log_birlestir_%s.txt" % s), "w", encoding="utf-8", errors="replace"), stderr=subprocess.STDOUT)
    yaz("%s birlestirildi / joined  kod=%d  %.0f sn" % (ad, r.returncode, time.time() - t0))
yaz("HEPSI BITTI / ALL DONE")
open(os.path.join(KOK, "HEPSI_BITTI.txt"), "w").write("ok")
