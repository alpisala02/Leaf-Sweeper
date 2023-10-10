using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHand : MonoBehaviour
{
    [SerializeField] Transform head;
    [SerializeField] Transform orientation;
    [SerializeField] GameObject swipeHitBox;
    [SerializeField] GameObject swipeMesh;
    [SerializeField] GameObject bagMesh;
    [SerializeField] Animator animator;
    [SerializeField] GameObject pauseMenu;
    //look
    Vector2 lookVector;
    float desiredX;
    float xRotation;
    //bag
    Bag currentBag;
    public float PickupRange;
    bool isCarryingBag=false;

    void Start()
    {
        GameManager.Instance.AmbientSource.Play();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        HandFollowCamera();
        Look(); 
        Swipe();
        PickUpBag();
        Interact();
    }
    void HandFollowCamera()
    {
        transform.position = head.position;
    }
    public void Look()
    {
        if (pauseMenu.gameObject.activeInHierarchy) return;
        lookVector = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxisRaw("Mouse Y"));

        float mouseX = lookVector.x * Time.fixedDeltaTime * GameManager.Instance.Sensitivity * GameManager.Instance.SensMultiplier;
        float mouseY = lookVector.y * Time.fixedDeltaTime * GameManager.Instance.Sensitivity * GameManager.Instance.SensMultiplier;

        //Find current look rotation
        Vector3 rot = transform.localRotation.eulerAngles;
        desiredX = rot.y + mouseX;

        //Rotate, and also make sure we dont over- or under-rotate.
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        //Perform the rotations
        transform.localRotation = Quaternion.Euler(xRotation, desiredX, 0);
        orientation.transform.localRotation = Quaternion.Euler(0, desiredX, 0);
    }
    void Swipe()
    {
        if (Input.GetMouseButtonDown(0) && !swipeHitBox.activeInHierarchy && !isCarryingBag)
        {
            animator.SetTrigger("SwipeHit");
        }
    }

    [SerializeField] Slider interactSlider;
    float maxButtonHeld = 1;
    float buttonHeld = 0;
    bool canInteract;
    bool interactionCoolDown;
    void InteractCoolDown()
    {
        interactionCoolDown = false;
    }
    void Interact()
    {
        interactSlider.value = buttonHeld;
        if (Input.GetButton("Interact") && !canInteract && currentBag != null && !interactionCoolDown)
        {
            interactSlider.gameObject.SetActive(true);
            buttonHeld += Time.deltaTime;
        }
        else
        {
            interactSlider.gameObject.SetActive(false);
            buttonHeld = 0;
        }
        canInteract = buttonHeld >= maxButtonHeld;
    }
    void PickUpBag()
    {
        Ray ray=new Ray(transform.position,transform.forward);
        if(Physics.Raycast(ray,out RaycastHit hitInfo, PickupRange))
        {
            if (!isCarryingBag && hitInfo.collider.gameObject.TryGetComponent(out Bag bag))
            {
                currentBag = bag;
            }
            else if(!isCarryingBag)
            {
                currentBag = null;
            }
            if (canInteract)
            {
                if (currentBag != null && !isCarryingBag)
                {
                    GameManager.Instance.PlayPickupSfx();
                    isCarryingBag = true;
                    swipeMesh.SetActive(false);
                    currentBag.gameObject.SetActive(false);
                    bagMesh.SetActive(true);
                }
                else if (hitInfo.collider.CompareTag("Ground") && isCarryingBag)
                {
                    GameManager.Instance.PlayPickupSfx();
                    bagMesh.SetActive(false);
                    swipeMesh.SetActive(true);
                    isCarryingBag = false;
                    currentBag.transform.position = hitInfo.point + new Vector3(0, 0.5f, 0);
                    currentBag.gameObject.SetActive(true);
                    currentBag = null;
                }
                else if (hitInfo.collider.gameObject.TryGetComponent(out Trash trash) && isCarryingBag)
                {
                    trash.AddBag(currentBag);
                    currentBag.UpdateCurrentLeaves(0);
                }
                interactionCoolDown = true;
                Invoke(nameof(InteractCoolDown), 0.3f);
            }
        }
    }
}
