// ============================================================================
// Kafa Nereye Biz Oraya · SaksiAleti.cs
// Mekanik: Ev kedisinin devirdiği saksı (#46): BEDEN sol tıkla saksıyı tabureye geri koyar. Unity
//          bileşeni dosya adıyla aynı olmalı.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Ev kedisinin devirdiği saksı (#46): BEDEN sol tıkla saksıyı tabureye geri koyar. Unity bileşeni dosya adıyla aynı olmalı.
// A pot the house cat knocks over (#46): BEDEN left-clicks to put it back on the stool. A Unity component must match its file name.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Saksı (BEDEN sol tık: devrikse düzelt) — Pot (BEDEN left-click: stand it up if fallen)</summary>
    public class SaksiAleti : MonoBehaviour
    {
        public KediAlani Alan;
        public int No;

        public static SaksiAleti Bul(Collider c) => c != null ? c.GetComponentInParent<SaksiAleti>() : null;
    }
}
