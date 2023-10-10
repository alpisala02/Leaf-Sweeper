using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Bag : MonoBehaviour
{
    [SerializeField] Slider slider;
    public int maxLeaves;
    public int currentLeaves;
    Camera cam;
    void Start()
    {
        slider.maxValue = maxLeaves;
        cam = Camera.main;
    }
    void Update()
    {
        slider.transform.rotation = Quaternion.LookRotation(transform.position-cam.transform.position);
    }
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Leaf") && currentLeaves<maxLeaves)
        {
            GameManager.Instance.PlayBagSfx();
            currentLeaves++;
            slider.value = currentLeaves;
            Destroy(other.gameObject);
        }
    }
    public void UpdateCurrentLeaves(int leafNum)
    {
        currentLeaves= leafNum;
        slider.value = currentLeaves;
    }
}
