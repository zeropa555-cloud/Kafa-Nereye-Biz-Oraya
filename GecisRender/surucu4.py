# Dünya geçiş filmleri render sürücüsü: setleri sırayla, ayrı Blender süreçlerinde çizer; biten seti atlar.
# Dünya geçiş filmleri render driver: renders the sets one by one in separate Blender processes; skips finished sets.
import subprocess, os, time, bpy
KOK = os.path.dirname(os.path.abspath(__file__))
PROJE = os.path.dirname(KOK)
MODEL = os.path.join(PROJE, "Assets", "Revize", "Modeller")
CIKTI = os.path.join(KOK, "cikti")
os.makedirs(CIKTI, exist_ok=True)
SETLER = ["Mutfak", "Cocuk", "Bahce", "Banyo", "OyunOdasi", "CatiKati", "SonSayfa"]
log = open(os.path.join(KOK, "log.txt"), "a", encoding="utf-8")
def yaz(m):
    log.write(time.strftime("%H:%M:%S ") + m + "\n"); log.flush(); print(m)
yaz("basladi / started")
for s in SETLER:
    if os.path.exists(os.path.join(CIKTI, "bitti_%s.txt" % s)):
        yaz(s + " zaten bitti / already done"); continue
    t0 = time.time(); yaz(s + " basliyor / starting")
    r = subprocess.run([bpy.app.binary_path, "-b", "--factory-startup", "--python", os.path.join(KOK, "film4.py"), "--",
                        "--set", s, "--m", MODEL, "--cikti", CIKTI, "--ornek", "48"],
                       stdout=open(os.path.join(KOK, "log_%s.txt" % s), "w", encoding="utf-8", errors="replace"), stderr=subprocess.STDOUT)
    yaz("%s bitti / done  kod=%d  %.0f sn" % (s, r.returncode, time.time() - t0))
yaz("HEPSI BITTI / ALL DONE")
open(os.path.join(KOK, "HEPSI_BITTI.txt"), "w").write("ok")
