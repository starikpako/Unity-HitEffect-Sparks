using UnityEngine;

namespace Combat.Effects
{
    public sealed class SurfaceMaterial : MonoBehaviour
    {
        [Tooltip("Surface category used by the hit effect system to select the matching VFX.")]
        [SerializeField]
        private HitSurfaceType surfaceType = HitSurfaceType.Default;

        public HitSurfaceType SurfaceType => surfaceType;
    }
}
