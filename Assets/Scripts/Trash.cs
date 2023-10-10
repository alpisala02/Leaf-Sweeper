using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trash : MonoBehaviour
{
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Leaf"))
        {
            GameManager.Instance.PlayTrashSfx();
            PlayManager.Instance.IncreaseLeaf(1);
            Destroy(other.gameObject);
        }
    }

    public void AddBag(Bag bag)
    {
        GameManager.Instance.PlayTrashSfx();
        PlayManager.Instance.IncreaseLeaf(bag.currentLeaves);
    }
}
