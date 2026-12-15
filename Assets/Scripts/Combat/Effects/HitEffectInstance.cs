using System;
using UnityEngine;

namespace Combat.Effects
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class HitEffectInstance : MonoBehaviour
    {
        private const bool IncludeChildSystems = true;

        [Tooltip("Root ParticleSystem of this hit effect. Auto-resolved on Awake if left unassigned.")]
        [SerializeField]
        private ParticleSystem rootParticleSystem;

        private Action<HitEffectInstance> onCompleteCallback;
        private bool isPlaying;

        private void Awake()
        {
            if (rootParticleSystem == null)
            {
                rootParticleSystem = GetComponent<ParticleSystem>();
            }
        }

        private void Update()
        {
            if (isPlaying == false)
            {
                return;
            }

            if (rootParticleSystem == null || rootParticleSystem.IsAlive(IncludeChildSystems) == false)
            {
                CompleteEffect();
            }
        }

        public void Play(Action<HitEffectInstance> onComplete = null)
        {
            onCompleteCallback = onComplete;

            if (rootParticleSystem == null)
            {
                rootParticleSystem = GetComponent<ParticleSystem>();
            }

            if (rootParticleSystem == null)
            {
                CompleteEffect();
                return;
            }

            rootParticleSystem.Stop(IncludeChildSystems, ParticleSystemStopBehavior.StopEmittingAndClear);
            rootParticleSystem.Play(IncludeChildSystems);
            isPlaying = true;
        }

        public void StopImmediately()
        {
            isPlaying = false;
            onCompleteCallback = null;

            if (rootParticleSystem != null)
            {
                rootParticleSystem.Stop(IncludeChildSystems, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void CompleteEffect()
        {
            isPlaying = false;

            Action<HitEffectInstance> callback = onCompleteCallback;
            onCompleteCallback = null;

            if (callback != null)
            {
                callback.Invoke(this);
                return;
            }

            Destroy(gameObject);
        }
    }
}
