// ============================================================================
// Kafa Nereye Biz Oraya · TrenAleti.cs
// Mekanik: Tren makası bölümünün makas kolu (#44): BEDEN sol tıkla çevirir. Unity bileşeni dosya
//          adıyla aynı olmalı.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Tren makası bölümünün makas kolu (#44): BEDEN sol tıkla çevirir. Unity bileşeni dosya adıyla aynı olmalı.
// A switch lever of the train switch level (#44): BEDEN left-clicks to throw it. A Unity component must match its file name.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Makas kolu (BEDEN sol tık) — Switch lever (BEDEN left-click)</summary>
    public class TrenAleti : MonoBehaviour
    {
        public TrenAlani Alan;
        public int No;

        public static TrenAleti Bul(Collider c) => c != null ? c.GetComponentInParent<TrenAleti>() : null;
    }
}
