using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] Slider sensSlider;
    [SerializeField] Slider sensMultiplierSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] GameObject pauseMenu;
    bool pauseMenuOpen=false;
    [SerializeField] bool isCredits;
    private void Start()
    {
        if(!isCredits)
            OpenSettings();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseMenuOpen)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                GameManager.Instance.Sensitivity = sensSlider.value;
                GameManager.Instance.SensMultiplier = sensMultiplierSlider.value;
                pauseMenu.SetActive(false);
                pauseMenuOpen = false;
                Time.timeScale = 1;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                sensSlider.value = GameManager.Instance.Sensitivity;
                sensMultiplierSlider.value = GameManager.Instance.SensMultiplier;
                musicSlider.value = GameManager.Instance.musicSource.volume;
                sfxSlider.value = GameManager.Instance.SfxSource.volume;
                pauseMenu.SetActive(true);
                pauseMenuOpen = true;
                Time.timeScale = 0;
            }
        }
    }
    public void Play()
    {
        SceneManager.LoadScene(1);
    }
    public void OpenSettings()
    {
        sensSlider.value = GameManager.Instance.Sensitivity;
        sensMultiplierSlider.value = GameManager.Instance.SensMultiplier;
        musicSlider.value = GameManager.Instance.musicSource.volume;
        sfxSlider.value = GameManager.Instance.SfxSource.volume;
    }
    public void Exit()
    {
        Application.Quit();
    }
    public void MusicVolume(float volume)
    {
        GameManager.Instance.musicSource.volume = volume;
    }
    public void SfxVolume(float volume)
    {
        GameManager.Instance.SfxSource.volume = volume;
    }
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
