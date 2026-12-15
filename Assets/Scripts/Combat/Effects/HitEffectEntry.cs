using System;
using UnityEngine;

namespace Combat.Effects
{
    [Serializable]
    public struct HitEffectEntry
    {
        [Tooltip("Target surface category that triggers this visual effect.")]
        [SerializeField]
        private HitSurfaceType surfaceType;

        [Tooltip("Hit effect prefab spawned when striking this surface type.")]
        [SerializeField]
        private HitEffectInstance effectPrefab;

        public HitSurfaceType SurfaceType => surfaceType;

        public HitEffectInstance EffectPrefab => effectPrefab;

        public HitEffectEntry(HitSurfaceType surfaceType, HitEffectInstance effectPrefab)
        {
            this.surfaceType = surfaceType;
            this.effectPrefab = effectPrefab;
        }
    }
}
