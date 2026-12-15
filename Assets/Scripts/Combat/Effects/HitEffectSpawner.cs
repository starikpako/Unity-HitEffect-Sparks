using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Combat.Effects
{
    public sealed class HitEffectSpawner : MonoBehaviour
    {
        private const float SurfaceNormalOffset = 0.02f;
        private const float MinNormalSqrMagnitude = 0.0001f;
        private const int DefaultPoolCapacity = 10;
        private const int MaxPoolSize = 50;
        private const bool EnablePoolCollectionChecks = false;
        private const string MissingConfigWarning = "[HitEffectSpawner] HitEffectConfig is not assigned. Hit effects will not spawn.";
        private const string MissingPrefabWarningFormat = "[HitEffectSpawner] No hit effect prefab configured for surface '{0}' and no default prefab is assigned.";

        [Tooltip("Configuration asset mapping surface types to hit effect prefabs.")]
        [SerializeField]
        private HitEffectConfig effectConfig;

        [Tooltip("Optional parent transform used to organize pooled effect instances in the Hierarchy.")]
        [SerializeField]
        private Transform poolContainer;

        [Tooltip("Initial capacity for each prefab object pool.")]
        [SerializeField]
        private int initialPoolCapacity = DefaultPoolCapacity;

        [Tooltip("Maximum number of inactive instances retained per prefab pool.")]
        [SerializeField]
        private int maxPoolCapacity = MaxPoolSize;

        private Dictionary<HitEffectInstance, IObjectPool<HitEffectInstance>> poolsByPrefab;

        private void Awake()
        {
            poolsByPrefab = new Dictionary<HitEffectInstance, IObjectPool<HitEffectInstance>>();

            if (poolContainer == null)
            {
                poolContainer = transform;
            }

            if (effectConfig == null)
            {
                Debug.LogWarning(MissingConfigWarning, this);
            }
        }

        private void OnDestroy()
        {
            if (poolsByPrefab == null)
            {
                return;
            }

            foreach (IObjectPool<HitEffectInstance> pool in poolsByPrefab.Values)
            {
                pool.Clear();
            }

            poolsByPrefab.Clear();
        }

        public void SpawnHitEffect(RaycastHit hitInfo)
        {
            HitSurfaceType surfaceType = ResolveSurfaceType(hitInfo.collider);
            SpawnHitEffect(hitInfo.point, hitInfo.normal, surfaceType);
        }

        public void SpawnHitEffect(Vector3 position, Vector3 normal, HitSurfaceType surfaceType)
        {
            if (effectConfig == null)
            {
                Debug.LogWarning(MissingConfigWarning, this);
                return;
            }

            HitEffectInstance prefab = effectConfig.GetEffectPrefab(surfaceType);
            if (prefab == null)
            {
                Debug.LogWarning(string.Format(MissingPrefabWarningFormat, surfaceType), this);
                return;
            }

            IObjectPool<HitEffectInstance> pool = GetOrCreatePool(prefab);
            HitEffectInstance instance = pool.Get();

            Vector3 resolvedNormal = ResolveNormal(normal);
            Transform instanceTransform = instance.transform;
            instanceTransform.position = position + resolvedNormal * SurfaceNormalOffset;
            instanceTransform.rotation = Quaternion.LookRotation(resolvedNormal);

            instance.Play(completedInstance => pool.Release(completedInstance));
        }

        private HitSurfaceType ResolveSurfaceType(Collider hitCollider)
        {
            if (hitCollider == null)
            {
                return HitSurfaceType.Default;
            }

            SurfaceMaterial surfaceMaterial = hitCollider.GetComponentInParent<SurfaceMaterial>();
            if (surfaceMaterial == null)
            {
                return HitSurfaceType.Default;
            }

            return surfaceMaterial.SurfaceType;
        }

        private Vector3 ResolveNormal(Vector3 normal)
        {
            if (normal.sqrMagnitude < MinNormalSqrMagnitude)
            {
                return Vector3.up;
            }

            return normal.normalized;
        }

        private IObjectPool<HitEffectInstance> GetOrCreatePool(HitEffectInstance prefab)
        {
            if (poolsByPrefab == null)
            {
                poolsByPrefab = new Dictionary<HitEffectInstance, IObjectPool<HitEffectInstance>>();
            }

            if (poolsByPrefab.TryGetValue(prefab, out IObjectPool<HitEffectInstance> existingPool))
            {
                return existingPool;
            }

            int safeInitialCapacity = Mathf.Max(1, initialPoolCapacity);
            int safeMaxCapacity = Mathf.Max(safeInitialCapacity, maxPoolCapacity);

            IObjectPool<HitEffectInstance> newPool = new ObjectPool<HitEffectInstance>(
                createFunc: () => CreatePooledInstance(prefab),
                actionOnGet: OnGetFromPool,
                actionOnRelease: OnReleaseToPool,
                actionOnDestroy: OnDestroyPooledInstance,
                collectionCheck: EnablePoolCollectionChecks,
                defaultCapacity: safeInitialCapacity,
                maxSize: safeMaxCapacity);

            poolsByPrefab.Add(prefab, newPool);
            return newPool;
        }

        private HitEffectInstance CreatePooledInstance(HitEffectInstance prefab)
        {
            HitEffectInstance instance = Instantiate(prefab, poolContainer);
            instance.gameObject.SetActive(false);
            return instance;
        }

        private void OnGetFromPool(HitEffectInstance instance)
        {
            if (instance != null)
            {
                instance.gameObject.SetActive(true);
            }
        }

        private void OnReleaseToPool(HitEffectInstance instance)
        {
            if (instance != null)
            {
                instance.StopImmediately();
                instance.gameObject.SetActive(false);
            }
        }

        private void OnDestroyPooledInstance(HitEffectInstance instance)
        {
            if (instance != null)
            {
                Destroy(instance.gameObject);
            }
        }
    }
}
