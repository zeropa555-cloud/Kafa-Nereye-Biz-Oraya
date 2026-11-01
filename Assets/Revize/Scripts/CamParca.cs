using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Cam köprünün tek bir parçası.</summary>
    public class CamParca : MonoBehaviour
    {
        public CamKoprusu Kopru;
        public int Index;
        public GameObject Catlak; // sahteyse Beden'in gördüğü işaret

        public void Basildi()
        {
            if (Kopru != null) Kopru.Basildi(Index);
        }
    }
}
