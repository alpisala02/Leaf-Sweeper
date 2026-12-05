using UnityEngine;

public class Trash : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (!other.gameObject.activeSelf || !other.CompareTag("Leaf"))
        {
            return;
        }

        // Deactivate immediately so the same leaf cannot be counted twice before end-of-frame Destroy.
        other.gameObject.SetActive(false);
        Destroy(other.gameObject);

        GameManager.Instance?.PlayTrashSfx();
        PlayManager.Instance?.IncreaseLeaf(1);
    }

    public void AddBag(Bag bag)
    {
        if (bag == null || bag.currentLeaves <= 0)
        {
            return;
        }

        GameManager.Instance?.PlayTrashSfx();
        PlayManager.Instance?.IncreaseLeaf(bag.currentLeaves);
    }
}
