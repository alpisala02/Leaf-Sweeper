using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swiper : MonoBehaviour
{
    [SerializeField] Transform head;
    public int Force;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Leaf"))
        {
            GameManager.Instance.PlayLeafSfx();
            other.gameObject.GetComponent<Rigidbody>().AddForce((head.transform.forward) * Force, ForceMode.Impulse);
        }
    }
}
