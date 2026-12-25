using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class JellyTapAnimation : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private Camera arCamera;
    [SerializeField] private float maxRayDistance = 100f;

    [Header("Jelly Animation")]
    [SerializeField] private float duration = 0.38f;
    [SerializeField] private float squashAmount = 0.18f;
    [SerializeField] private float wobbleAmount = 8f;

    private InputAction pressAction;
    private Vector3 originalScale;
    private Quaternion originalRotation;
    private Coroutine animationCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;

        if (arCamera == null)
        {
            arCamera = Camera.main;
        }

        pressAction = new InputAction(
            name: "TapToJelly",
            type: InputActionType.Button,
            binding: "<Pointer>/press"
        );
        pressAction.performed += OnPressed;
    }

    private void OnEnable()
    {
        pressAction?.Enable();
    }

    private void OnDisable()
    {
        pressAction?.Disable();

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }

        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
    }

    private void OnDestroy()
    {
        if (pressAction != null)
        {
            pressAction.performed -= OnPressed;
            pressAction.Dispose();
        }
    }

    private void OnPressed(InputAction.CallbackContext context)
    {
        if (arCamera == null || Pointer.current == null)
        {
            return;
        }

        Vector2 screenPosition = Pointer.current.position.ReadValue();
        Ray ray = arCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance))
        {
            JellyTapAnimation tappedJelly =
                hit.collider.GetComponentInParent<JellyTapAnimation>();

            if (tappedJelly == this)
            {
                PlayJellyAnimation();
            }
        }
    }

    private void PlayJellyAnimation()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        animationCoroutine = StartCoroutine(JellyRoutine());
    }

    private IEnumerator JellyRoutine()
    {
        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.05f, duration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / safeDuration);

            // 阻尼振盪曲線：先壓縮，再回彈並逐漸停止晃動。
            float damping = 1f - t;
            float wave = Mathf.Sin(t * Mathf.PI * 4f) * damping;

            float squash = Mathf.Sin(t * Mathf.PI) * squashAmount;
            transform.localScale = new Vector3(
                originalScale.x * (1f + squash * 0.35f),
                originalScale.y * (1f - squash),
                originalScale.z * (1f + squash * 0.35f)
            );

            transform.localRotation = originalRotation *
                Quaternion.Euler(0f, 0f, wave * wobbleAmount);

            yield return null;
        }

        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
        animationCoroutine = null;
    }
}
