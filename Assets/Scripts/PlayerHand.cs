using UnityEngine;
using UnityEngine.UI;

public class PlayerHand : MonoBehaviour
{
    private const float MouseSensitivityScale = 0.02f;
    private const float DefaultSensitivity = 12f;
    private const float DefaultSensMultiplier = 1f;
    private const float MaxHoldDuration = 1f;
    private const float InteractionCooldownDuration = 0.3f;
    private const float BagDropHeightOffset = 0.5f;

    private static readonly int SwipeHitHash = Animator.StringToHash("SwipeHit");

    [SerializeField] Transform head;
    [SerializeField] Transform orientation;
    [SerializeField] GameObject swipeHitBox;
    [SerializeField] GameObject swipeMesh;
    [SerializeField] GameObject bagMesh;
    [SerializeField] Animator animator;
    [SerializeField] GameObject pauseMenu;
    [SerializeField] Slider interactSlider;

    public float PickupRange;

    private Bag currentBag;
    private bool isCarryingBag;
    private float desiredX;
    private float xRotation;
    private float buttonHeld;
    private float cooldownTimer;
    private bool canInteract;
    private int interactLayerMask = ~0;

    private void Awake()
    {
        int excludedMask = 0;
        int leafLayer = LayerMask.NameToLayer("Leaf");
        if (leafLayer >= 0)
        {
            excludedMask |= 1 << leafLayer;
        }

        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer >= 0)
        {
            excludedMask |= 1 << playerLayer;
        }

        interactLayerMask = ~excludedMask;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartAmbient();
        }

        if (!TutorialPopup.IsAnyOpen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Vector3 initialEuler = transform.localEulerAngles;
        desiredX = initialEuler.y;
        xRotation = initialEuler.x > 180f ? initialEuler.x - 360f : initialEuler.x;
    }

    private void Update()
    {
        if (IsPaused())
        {
            ResetInteractionHold();
            return;
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);
        }

        Look();
        Swipe();
        PickUpBag();
        Interact();
    }

    private void LateUpdate()
    {
        HandFollowCamera();
    }

    private bool IsPaused()
    {
        return Time.timeScale <= 0f || (pauseMenu != null && pauseMenu.activeInHierarchy);
    }

    private void HandFollowCamera()
    {
        if (head != null)
        {
            transform.position = head.position;
        }
    }

    public void Look()
    {
        if (IsPaused())
        {
            return;
        }

        float sensitivity = GameManager.Instance != null ? GameManager.Instance.Sensitivity : DefaultSensitivity;
        float sensMultiplier = GameManager.Instance != null ? GameManager.Instance.SensMultiplier : DefaultSensMultiplier;
        float lookScale = MouseSensitivityScale * sensitivity * sensMultiplier;

        float mouseX = Input.GetAxis("Mouse X") * lookScale;
        float mouseY = Input.GetAxisRaw("Mouse Y") * lookScale;

        desiredX += mouseX;
        xRotation = Mathf.Clamp(xRotation - mouseY, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, desiredX, 0f);
        if (orientation != null)
        {
            orientation.localRotation = Quaternion.Euler(0f, desiredX, 0f);
        }
    }

    private void Swipe()
    {
        if (animator == null || swipeHitBox == null)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) && !swipeHitBox.activeInHierarchy && !isCarryingBag)
        {
            animator.SetTrigger(SwipeHitHash);
        }
    }

    private void Interact()
    {
        if (interactSlider == null)
        {
            canInteract = false;
            return;
        }

        if (Input.GetButton("Interact") && !canInteract && currentBag != null && cooldownTimer <= 0f)
        {
            if (!interactSlider.gameObject.activeSelf)
            {
                interactSlider.gameObject.SetActive(true);
            }

            buttonHeld += Time.deltaTime;
            interactSlider.value = buttonHeld;
            canInteract = buttonHeld >= MaxHoldDuration;
        }
        else
        {
            ResetInteractionHold();
        }
    }

    private void ResetInteractionHold()
    {
        buttonHeld = 0f;
        canInteract = false;

        if (interactSlider != null)
        {
            interactSlider.value = 0f;
            if (interactSlider.gameObject.activeSelf)
            {
                interactSlider.gameObject.SetActive(false);
            }
        }
    }

    private void PickUpBag()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        bool hasHit = Physics.Raycast(ray, out RaycastHit hitInfo, PickupRange, interactLayerMask);

        if (!isCarryingBag)
        {
            currentBag = hasHit ? hitInfo.collider.GetComponentInParent<Bag>() : null;
        }

        if (!canInteract || !hasHit)
        {
            return;
        }

        if (!isCarryingBag && currentBag != null)
        {
            PickUpCurrentBag();
        }
        else if (isCarryingBag && hitInfo.collider.CompareTag("Ground"))
        {
            DropCurrentBag(hitInfo.point);
        }
        else if (isCarryingBag && hitInfo.collider.GetComponentInParent<Trash>() is Trash trash)
        {
            if (currentBag != null && currentBag.currentLeaves > 0)
            {
                trash.AddBag(currentBag);
                currentBag.UpdateCurrentLeaves(0);
            }
        }
        else
        {
            return;
        }

        cooldownTimer = InteractionCooldownDuration;
        ResetInteractionHold();
    }

    private void PickUpCurrentBag()
    {
        GameManager.Instance?.PlayPickupSfx();
        isCarryingBag = true;

        if (swipeHitBox != null)
        {
            swipeHitBox.SetActive(false);
        }

        if (swipeMesh != null)
        {
            swipeMesh.SetActive(false);
        }

        currentBag.gameObject.SetActive(false);

        if (bagMesh != null)
        {
            bagMesh.SetActive(true);
        }
    }

    private void DropCurrentBag(Vector3 hitPoint)
    {
        GameManager.Instance?.PlayPickupSfx();
        isCarryingBag = false;

        if (bagMesh != null)
        {
            bagMesh.SetActive(false);
        }

        if (swipeMesh != null)
        {
            swipeMesh.SetActive(true);
        }

        if (currentBag != null)
        {
            currentBag.transform.position = hitPoint + new Vector3(0f, BagDropHeightOffset, 0f);
            currentBag.gameObject.SetActive(true);
            currentBag = null;
        }
    }
}
