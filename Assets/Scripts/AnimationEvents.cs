using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    [SerializeField] GameObject swipeHitBox;

    public void SwipeStart()
    {
        swipeHitBox.SetActive(true);
        GameManager.Instance.PlaySwipeSfx();
    }
    public void SwipeEnd()
    {
        swipeHitBox.SetActive(false);
    }
    public void PlayStepSound()
    {
        GameManager.Instance.PlayStepSfx();
    }
    public void PlaySwipeSound()
    {
        GameManager.Instance.PlaySwipeSfx();
    }
}
