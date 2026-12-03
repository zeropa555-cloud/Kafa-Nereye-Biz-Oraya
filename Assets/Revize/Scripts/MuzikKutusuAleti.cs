// ============================================================================
// Kafa Nereye Biz Oraya · MuzikKutusuAleti.cs
// Mekanik: Müzik kutusunun tıklanan parçası (#34). Unity bileşeni dosya adıyla aynı olmalı, o
//          yüzden ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Müzik kutusunun tıklanan parçası (#34). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable part of the music box (#34). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Müzik kutusu (BEDEN sol tık basılı: kolu çevirir) — Music box (BEDEN holds left click to turn the crank)</summary>
    public class MuzikKutusuAleti : MonoBehaviour
    {
        public MuzikKutusuAlani Alan;

        public static MuzikKutusuAleti Bul(Collider c) => c != null ? c.GetComponentInParent<MuzikKutusuAleti>() : null;
    }
}
