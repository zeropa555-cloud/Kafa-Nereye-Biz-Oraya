// ============================================================================
// Kafa Nereye Biz Oraya · GokKaydir.cs
// Mekanik: Bahçe tavanındaki gökyüzü dokusunu yavaşça kaydırır: bulutlar hareket ediyormuş gibi
//          görünür. Sadece görsel, ağa bağlı değil.
// Neden:   Bahçe atmosferi için; sadece görsel.
// ============================================================================

// Bahçe tavanındaki gökyüzü dokusunu yavaşça kaydırır: bulutlar hareket ediyormuş gibi görünür. Sadece görsel, ağa bağlı değil.
// Slowly scrolls the sky texture on the garden ceiling so the clouds seem to drift. Visual only, not networked.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Gökyüzü kaydırıcı: malzemenin kopyasında doku kaydırması (asıl malzeme değişmez) — Sky scroller: offsets a material copy (the asset stays untouched)</summary>
    public class GokKaydir : MonoBehaviour
    {
        public Vector2 Hiz = new Vector2(0.012f, 0.004f); // Doku tekrarı/saniye — texture repeats per second

        Material kopya;

        void Start()
        {
            var r = GetComponent<Renderer>();
            if (r != null) kopya = r.material; // Kopya: proje dosyasındaki malzeme kaymaz — a copy, so the project asset doesn't drift
        }

        void Update()
        {
            if (kopya == null) return;
            Vector2 o = Hiz * Time.time;
            o.x -= Mathf.Floor(o.x); o.y -= Mathf.Floor(o.y);
            if (kopya.HasProperty("_BaseMap")) kopya.SetTextureOffset("_BaseMap", o);
            kopya.mainTextureOffset = o;
        }

        void OnDestroy()
        {
            if (kopya != null) Destroy(kopya);
        }
    }
}
