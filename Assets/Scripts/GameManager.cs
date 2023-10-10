using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public float Sensitivity = 12f;
    public float SensMultiplier = 2f;
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        musicSource.volume = 0.1f;
        SfxSource.volume = 0.2f;
        PlaySong();
    }
    //sounds
    public AudioClip[] leaves;
    public AudioClip[] steps;
    public AudioClip music;
    public AudioClip pickUpSound;
    public AudioClip swipeSound;
    public AudioClip trashSound;
    public AudioClip bagSound;
    public AudioSource musicSource, SfxSource,AmbientSource;
    public void PlaySong()
    {
        musicSource.clip = music;
        musicSource.Play();
    }
    public void PlayLeafSfx()
    {
        int rand=Random.Range(0, leaves.Length-1);
        SfxSource.PlayOneShot(leaves[rand]);
    }
    public void PlayStepSfx()
    {
        int rand = Random.Range(0, steps.Length - 1);
        SfxSource.PlayOneShot(steps[rand]);
    }
    public void PlayPickupSfx()
    {
        SfxSource.PlayOneShot(pickUpSound);
    }
    public void PlaySwipeSfx()
    {
        SfxSource.PlayOneShot(swipeSound);
    }
    public void PlayTrashSfx()
    {
        SfxSource.PlayOneShot(trashSound);
    }
    public void PlayBagSfx()
    {
        SfxSource.PlayOneShot(bagSound);
    }
}
