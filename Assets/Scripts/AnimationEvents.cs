using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    [SerializeField] GameObject swipeHitBox;

    public void SwipeStart()
    {
        if (swipeHitBox != null)
        {
            swipeHitBox.SetActive(true);
        }

        GameManager.Instance?.PlaySwipeSfx();
    }

    public void SwipeEnd()
    {
        if (swipeHitBox != null)
        {
            swipeHitBox.SetActive(false);
        }
    }

    public void PlayStepSound()
    {
        GameManager.Instance?.PlayStepSfx();
    }

    public void PlaySwipeSound()
    {
        GameManager.Instance?.PlaySwipeSfx();
    }
}
