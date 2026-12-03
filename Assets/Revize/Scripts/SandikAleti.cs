// ============================================================================
// Kafa Nereye Biz Oraya · SandikAleti.cs
// Mekanik: Eski sandığın tıklanan parçaları (#47): kapak ya da içindeki eşyalar. Unity bileşeni
//          dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Eski sandığın tıklanan parçaları (#47): kapak ya da içindeki eşyalar. Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable parts of the old chest (#47): the lid or the items inside. A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Sandık parçası: Tur -1 kapak, 0 kutu, 1 bavul, 2 kitaplar — Chest part: Tur -1 lid, 0 box, 1 suitcase, 2 books</summary>
    public class SandikAleti : MonoBehaviour
    {
        public SandikAlani Alan;
        public int Tur = SandikAlani.Yok;

        public static SandikAleti Bul(Collider c) => c != null ? c.GetComponentInParent<SandikAleti>() : null;
    }
}
