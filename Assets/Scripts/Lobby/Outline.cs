using UnityEngine;

namespace HMOutline
{
    [DisallowMultipleComponent]
    public class Outline : MonoBehaviour
    {
        public bool isCustomOutline;
        public Material customOutlineMaterial;
        public Renderer[] renderers;
    }
}
