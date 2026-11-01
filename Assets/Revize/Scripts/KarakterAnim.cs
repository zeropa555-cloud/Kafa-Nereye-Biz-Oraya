using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Karakterin kodla yapılan animasyonu (iskelet gerekmez).
    /// Dururken: nefes, kafa sallanması, kol kıpırtısı, göz kırpma.
    /// Yürürken: kol sallama, adımla kafa sallanması. Zıplarken: kollar havaya.
    /// Modelde Govde, Kafa, KolSol, KolSag, GozSol, GozSag parçaları olmalı.
    /// </summary>
    public class KarakterAnim : MonoBehaviour
    {
        [Header("Dururken")]
        public float NefesHizi = 2.2f;
        public float NefesMiktari = 0.025f;
        public float KafaSallanma = 2f;
        public float KolKipirti = 3f;

        [Header("Yürürken")]
        public float AdimHizi = 11f;
        public float KolSallama = 22f;
        public float KafaAdim = 2f;
        public float BacakSallama = 32f;

        [Header("Zıplarken")]
        public float KolKaldirma = 55f;

        Transform govde, kafa, kolSol, kolSag, gozSol, gozSag, bacakSol, bacakSag;
        Vector3 govdeOlcek, kafaKonum, gozOlcekSol, gozOlcekSag;
        Quaternion kafaDonus, kolSolDonus, kolSagDonus, bacakSolDonus, bacakSagDonus;
        float adimFaz;
        Vector3 yumusakHiz;

        Vector3 sonKonum;
        float yuruyus, dikey;
        float kirpmaBasi = -10f, sonrakiKirpma;
        float faz;

        void Start()
        {
            govde = Bul("Govde");
            kafa = Bul("Kafa");
            kolSol = Bul("KolSol");
            kolSag = Bul("KolSag");
            gozSol = Bul("GozSol");
            gozSag = Bul("GozSag");
            bacakSol = Bul("BacakSol");
            bacakSag = Bul("BacakSag");
            if (bacakSol) bacakSolDonus = bacakSol.localRotation;
            if (bacakSag) bacakSagDonus = bacakSag.localRotation;

            // Gözler FBX'te köke bağlı gelir (eksen çevirisi hatası olmasın diye); kafayla birlikte dönsünler
            if (kafa)
            {
                if (gozSol && gozSol.parent != kafa) gozSol.SetParent(kafa, true);
                if (gozSag && gozSag.parent != kafa) gozSag.SetParent(kafa, true);
            }

            if (govde) govdeOlcek = govde.localScale;
            if (kafa) { kafaKonum = kafa.localPosition; kafaDonus = kafa.localRotation; }
            if (kolSol) kolSolDonus = kolSol.localRotation;
            if (kolSag) kolSagDonus = kolSag.localRotation;
            if (gozSol) gozOlcekSol = gozSol.localScale;
            if (gozSag) gozOlcekSag = gozSag.localScale;

            sonKonum = transform.position;
            faz = Random.value * 10f;
            sonrakiKirpma = Time.time + Random.Range(1.5f, 4f);
        }

        Transform Bul(string ad)
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name == ad) return t;
            return null;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            // Hareketi konum değişiminden çıkar (ağda karşı tarafta da çalışsın diye)
            Vector3 p = transform.position;
            Vector3 fark = p - sonKonum;
            sonKonum = p;
            if (fark.sqrMagnitude > 4f) fark = Vector3.zero; // ışınlanma (tek karede 2 m'den fazla)
            // Fizik adımı ile kare hızı farklı olduğunda bazı karelerde hareket 0 görünür; hızı yumuşat
            yumusakHiz = Vector3.Lerp(yumusakHiz, fark / dt, 1f - Mathf.Exp(-12f * dt));
            Vector3 hiz = yumusakHiz;

            yuruyus = Mathf.Lerp(yuruyus, Mathf.Clamp01(new Vector2(hiz.x, hiz.z).magnitude / 5f), 10f * dt);
            dikey = Mathf.Lerp(dikey, hiz.y, 8f * dt);
            float durgun = 1f - yuruyus;
            float t = Time.time + faz;
            float yatayHiz = new Vector2(hiz.x, hiz.z).magnitude;
            adimFaz += dt * Mathf.Lerp(AdimHizi * 0.6f, AdimHizi * 1.15f, Mathf.Clamp01(yatayHiz / 5f)) * yuruyus;
            bool havada = Mathf.Abs(dikey) > 1.5f;

            // Nefes: gövde hafifçe uzayıp kısalır
            float nefes = Mathf.Sin(t * NefesHizi);
            if (govde)
            {
                float ny = 1f + NefesMiktari * nefes * durgun;
                float nx = 1f - NefesMiktari * 0.5f * nefes * durgun;
                govde.localScale = new Vector3(govdeOlcek.x * nx, govdeOlcek.y * ny, govdeOlcek.z * nx);
            }

            // Kafa: dururken yavaş yana sallanma, yürürken adımla sallanma
            if (kafa)
            {
                float yan = Mathf.Sin(t * 1.3f) * KafaSallanma * durgun;
                float adim = Mathf.Sin(adimFaz * 2f) * KafaAdim * yuruyus;
                float yukari = 0.012f * nefes * durgun + Mathf.Abs(Mathf.Sin(adimFaz)) * 0.03f * yuruyus;
                kafa.localPosition = kafaKonum + Vector3.up * yukari;
                kafa.localRotation = kafaDonus * Quaternion.Euler(adim, 0f, yan);
            }

            // Kollar: kıpırtı + yürüyüşte sallama + zıplarken havaya
            float kipirti = Mathf.Sin(t * NefesHizi + 0.6f) * KolKipirti;
            float sallama = Mathf.Sin(adimFaz) * KolSallama * yuruyus;
            float kaldir = Mathf.Clamp01((dikey - 2.5f) / 5f) * KolKaldirma;
            KolAyarla(kolSol, kolSolDonus, kipirti + kaldir, sallama);
            KolAyarla(kolSag, kolSagDonus, kipirti + kaldir, -sallama);

            // Bacaklar: kollarla ters fazda ileri-geri adım; havadayken biri öne biri geriye toplanır
            float bacak = havada ? 18f : Mathf.Sin(adimFaz) * BacakSallama * yuruyus;
            if (bacakSol) bacakSol.localRotation = bacakSolDonus * Quaternion.Euler(-bacak, 0f, 0f);
            if (bacakSag) bacakSag.localRotation = bacakSagDonus * Quaternion.Euler(havada ? -bacak * 0.4f : bacak, 0f, 0f);

            // Göz kırpma
            if (Time.time >= sonrakiKirpma)
            {
                kirpmaBasi = Time.time;
                sonrakiKirpma = Time.time + Random.Range(2.2f, 5f);
                if (Random.value < 0.2f) sonrakiKirpma = Time.time + 0.25f; // bazen çift kırpma
            }
            float k = Time.time - kirpmaBasi;
            float kapak = k < 0.14f ? Mathf.Sin(k / 0.14f * Mathf.PI) : 0f;
            if (gozSol) gozSol.localScale = new Vector3(gozOlcekSol.x, gozOlcekSol.y * (1f - 0.9f * kapak), gozOlcekSol.z);
            if (gozSag) gozSag.localScale = new Vector3(gozOlcekSag.x, gozOlcekSag.y * (1f - 0.9f * kapak), gozOlcekSag.z);
        }

        void KolAyarla(Transform kol, Quaternion temel, float acilma, float ileriGeri)
        {
            if (kol == null) return;
            // Kol hangi taraftaysa o yöne açılsın (Z ekseni etrafında), X ekseni etrafında ileri-geri sallansın
            float taraf = Mathf.Sign(kol.localPosition.x);
            kol.localRotation = temel * Quaternion.Euler(ileriGeri, 0f, taraf * acilma);
        }
    }
}
