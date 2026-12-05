using UnityEngine;
using UnityEngine.UI;

public class Bag : MonoBehaviour
{
    [SerializeField] Slider slider;

    public int maxLeaves;
    public int currentLeaves;

    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;

        if (slider != null)
        {
            slider.maxValue = maxLeaves;
            slider.value = currentLeaves;
        }
    }

    private void LateUpdate()
    {
        if (slider == null)
        {
            return;
        }

        if (mainCam == null)
        {
            mainCam = Camera.main;
            if (mainCam == null)
            {
                return;
            }
        }

        Vector3 lookDirection = transform.position - mainCam.transform.position;
        if (lookDirection.sqrMagnitude > 0.0001f)
        {
            slider.transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (currentLeaves >= maxLeaves || !other.gameObject.activeSelf || !other.CompareTag("Leaf"))
        {
            return;
        }

        // Deactivate immediately so the same leaf cannot be collected twice before end-of-frame Destroy.
        other.gameObject.SetActive(false);
        Destroy(other.gameObject);

        GameManager.Instance?.PlayBagSfx();
        UpdateCurrentLeaves(currentLeaves + 1);
    }

    public void UpdateCurrentLeaves(int leafNum)
    {
        currentLeaves = Mathf.Clamp(leafNum, 0, maxLeaves);
        if (slider != null)
        {
            slider.value = currentLeaves;
        }
    }
}
