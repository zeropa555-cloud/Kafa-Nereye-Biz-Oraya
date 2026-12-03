// ============================================================================
// Kafa Nereye Biz Oraya · DaktiloAleti.cs
// Mekanik: Odadaki daktilonun tıklanan parçası (#42): tuşlar, boşluk çubuğu, satır kolu, başa
//          düğmesi. Unity bileşeni dosya adıyla aynı olmalı.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Odadaki daktilonun tıklanan parçası (#42): tuşlar, boşluk çubuğu, satır kolu, başa düğmesi. Unity bileşeni dosya adıyla aynı olmalı.
// Clickable part of the room's typewriter (#42): keys, space bar, line lever, return knob. A Unity component must match its file name.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Daktilo parçası (BEDEN sol tık) — Typewriter part (BEDEN left-click)</summary>
    public class DaktiloAleti : MonoBehaviour
    {
        public DaktiloAlani Alan;
        public DaktiloAlani.Tus Tur;

        public static DaktiloAleti Bul(Collider c) => c != null ? c.GetComponent<DaktiloAleti>() : null;
    }
}
