using UnityEngine;

public class Swiper : MonoBehaviour
{
    [SerializeField] Transform head;

    public int Force;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Leaf") || head == null)
        {
            return;
        }

        if (other.TryGetComponent(out Rigidbody leafRb))
        {
            GameManager.Instance?.PlayLeafSfx();
            leafRb.AddForce(head.forward * Force, ForceMode.Impulse);
        }
    }
}
