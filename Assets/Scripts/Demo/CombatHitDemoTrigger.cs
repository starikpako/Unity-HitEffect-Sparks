using Combat.Effects;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Demo
{
    public sealed class CombatHitDemoTrigger : MonoBehaviour
    {
        private const float MaxRaycastDistance = 100f;
        private const float ScreenCenterFactor = 0.5f;
        private const int PrimaryMouseButton = 0;
        private const string MissingSpawnerError = "[CombatHitDemoTrigger] HitEffectSpawner reference is not assigned.";
        private const string MissingCameraError = "[CombatHitDemoTrigger] Target Camera is not assigned and Camera.main could not be found.";

        [Tooltip("Spawner responsible for playing pooled hit effects.")]
        [SerializeField]
        private HitEffectSpawner hitEffectSpawner;

        [Tooltip("Camera used to cast hit rays. Defaults to Camera.main if unassigned.")]
        [SerializeField]
        private Camera targetCamera;

        [Tooltip("Physics layers eligible to receive demo hits.")]
        [SerializeField]
        private LayerMask hitLayerMask = ~0;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            if (hitEffectSpawner == null)
            {
                Debug.LogError(MissingSpawnerError, this);
            }

            if (targetCamera == null)
            {
                Debug.LogError(MissingCameraError, this);
            }
        }

        private void Update()
        {
            if (hitEffectSpawner == null || targetCamera == null)
            {
                return;
            }

            if (TryGetPrimaryClickPosition(out Vector2 clickPosition))
            {
                TriggerHitAtScreenPoint(clickPosition);
                return;
            }

            if (IsHotkeyPressed())
            {
                Vector2 screenCenter = new Vector2(Screen.width * ScreenCenterFactor, Screen.height * ScreenCenterFactor);
                TriggerHitAtScreenPoint(screenCenter);
            }
        }

        public void TriggerHitAtScreenPoint(Vector2 screenPoint)
        {
            if (hitEffectSpawner == null)
            {
                Debug.LogError(MissingSpawnerError, this);
                return;
            }

            if (targetCamera == null)
            {
                Debug.LogError(MissingCameraError, this);
                return;
            }

            Ray ray = targetCamera.ScreenPointToRay(screenPoint);
            if (Physics.Raycast(ray, out RaycastHit hitInfo, MaxRaycastDistance, hitLayerMask))
            {
                hitEffectSpawner.SpawnHitEffect(hitInfo);
            }
        }

        private bool TryGetPrimaryClickPosition(out Vector2 screenPosition)
        {
#if ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                screenPosition = mouse.position.ReadValue();
                return true;
            }

            screenPosition = Vector2.zero;
            return false;
#else
            if (Input.GetMouseButtonDown(PrimaryMouseButton))
            {
                screenPosition = Input.mousePosition;
                return true;
            }

            screenPosition = Vector2.zero;
            return false;
#endif
        }

        private bool IsHotkeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }
    }
}
