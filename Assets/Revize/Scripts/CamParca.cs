// ============================================================================
// Kafa Nereye Biz Oraya · CamParca.cs
// Mekanik: Cam köprünün tek bir parçası; basılınca köprüye haber verir.
// Neden:   Köprünün her parçasının kendi çarpışmasını bildirmesi için.
// ============================================================================

// Cam köprünün tek bir parçası; basılınca köprüye haber verir.
// A single pane of the glass bridge; reports to the bridge when stepped on.

using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Cam köprünün tek parçası — One pane of the glass bridge</summary>
    public class CamParca : MonoBehaviour
    {
        public CamKoprusu Kopru;
        public int Index;
        public GameObject Catlak; // Sahteyse BEDEN'in gördüğü işaret — Mark BEDEN sees if the pane is fake

        public void Basildi()
        {
            if (Kopru != null) Kopru.Basildi(Index);
        }
    }
}
