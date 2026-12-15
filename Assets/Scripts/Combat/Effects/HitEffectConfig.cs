using System.Collections.Generic;
using UnityEngine;

namespace Combat.Effects
{
    [CreateAssetMenu(fileName = DefaultAssetFileName, menuName = CreateAssetMenuPath)]
    public sealed class HitEffectConfig : ScriptableObject
    {
        private const string DefaultAssetFileName = "DefaultHitEffectConfig";
        private const string CreateAssetMenuPath = "Combat/Hit Effect Config";

        [Tooltip("Fallback hit effect prefab used when no specific surface mapping is found.")]
        [SerializeField]
        private HitEffectInstance defaultEffectPrefab;

        [Tooltip("Surface-specific hit effect mappings.")]
        [SerializeField]
        private List<HitEffectEntry> entries = new List<HitEffectEntry>();

        private Dictionary<HitSurfaceType, HitEffectInstance> lookupTable;

        private void OnEnable()
        {
            RebuildLookupTable();
        }

        private void OnValidate()
        {
            RebuildLookupTable();
        }

        public HitEffectInstance GetEffectPrefab(HitSurfaceType surfaceType)
        {
            if (lookupTable == null)
            {
                RebuildLookupTable();
            }

            if (lookupTable.TryGetValue(surfaceType, out HitEffectInstance matchedPrefab) && matchedPrefab != null)
            {
                return matchedPrefab;
            }

            return defaultEffectPrefab;
        }

        private void RebuildLookupTable()
        {
            if (lookupTable == null)
            {
                lookupTable = new Dictionary<HitSurfaceType, HitEffectInstance>();
            }
            else
            {
                lookupTable.Clear();
            }

            if (entries == null)
            {
                return;
            }

            for (int index = 0; index < entries.Count; index++)
            {
                HitEffectEntry entry = entries[index];
                if (entry.EffectPrefab == null)
                {
                    continue;
                }

                lookupTable[entry.SurfaceType] = entry.EffectPrefab;
            }
        }
    }
}
