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
    [SerializeField] bool isCredits;

    private bool pauseMenuOpen;

    private void Start()
    {
        RegisterSliderListeners();

        if (!isCredits)
        {
            OpenSettings();
        }
    }

    private void OnDestroy()
    {
        UnregisterSliderListeners();
    }

    private void Update()
    {
        if (isCredits || pauseMenu == null || TutorialPopup.IsAnyOpen)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetPaused(!pauseMenuOpen);
        }
    }

    public void Play()
    {
        ApplySensitivityFromSliders();
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void OpenSettings()
    {
        SyncSlidersFromGameManager();
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void MusicVolume(float volume)
    {
        if (GameManager.Instance != null && GameManager.Instance.musicSource != null)
        {
            GameManager.Instance.musicSource.volume = Mathf.Clamp01(volume);
        }
    }

    public void SfxVolume(float volume)
    {
        if (GameManager.Instance != null && GameManager.Instance.SfxSource != null)
        {
            GameManager.Instance.SfxSource.volume = Mathf.Clamp01(volume);
        }
    }

    public void RestartLevel()
    {
        ApplySensitivityFromSliders();
        Time.timeScale = 1f;
        pauseMenuOpen = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetPaused(bool paused)
    {
        pauseMenuOpen = paused;

        if (paused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SyncSlidersFromGameManager();
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            ApplySensitivityFromSliders();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            pauseMenu.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    private void SyncSlidersFromGameManager()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null)
        {
            return;
        }

        if (sensSlider != null)
        {
            sensSlider.SetValueWithoutNotify(gm.Sensitivity);
        }

        if (sensMultiplierSlider != null)
        {
            sensMultiplierSlider.SetValueWithoutNotify(gm.SensMultiplier);
        }

        if (musicSlider != null && gm.musicSource != null)
        {
            musicSlider.SetValueWithoutNotify(gm.musicSource.volume);
        }

        if (sfxSlider != null && gm.SfxSource != null)
        {
            sfxSlider.SetValueWithoutNotify(gm.SfxSource.volume);
        }
    }

    private void ApplySensitivityFromSliders()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null)
        {
            return;
        }

        if (sensSlider != null)
        {
            gm.Sensitivity = sensSlider.value;
        }

        if (sensMultiplierSlider != null)
        {
            gm.SensMultiplier = sensMultiplierSlider.value;
        }
    }

    private void OnSensitivityChanged(float value)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Sensitivity = value;
        }
    }

    private void OnSensMultiplierChanged(float value)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SensMultiplier = value;
        }
    }

    private void RegisterSliderListeners()
    {
        if (sensSlider != null)
        {
            sensSlider.onValueChanged.AddListener(OnSensitivityChanged);
        }

        if (sensMultiplierSlider != null)
        {
            sensMultiplierSlider.onValueChanged.AddListener(OnSensMultiplierChanged);
        }
    }

    private void UnregisterSliderListeners()
    {
        if (sensSlider != null)
        {
            sensSlider.onValueChanged.RemoveListener(OnSensitivityChanged);
        }

        if (sensMultiplierSlider != null)
        {
            sensMultiplierSlider.onValueChanged.RemoveListener(OnSensMultiplierChanged);
        }
    }
}
