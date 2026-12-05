using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayManager : MonoBehaviour
{
    public static PlayManager Instance { get; private set; }

    public int MaxLeafNumber;
    public int currentLeafNumber = 0;
    public float LeafSpreadAmount = 0;
    public GameObject LeafPrefab;

    // UI
    [SerializeField] TMP_Text currentText;
    [SerializeField] TMP_Text maxText;
    [SerializeField] GameObject winPanel;

    public bool HasWon => currentLeafNumber >= MaxLeafNumber;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (maxText != null)
        {
            maxText.text = MaxLeafNumber.ToString();
        }

        if (currentText != null)
        {
            currentText.text = currentLeafNumber.ToString();
        }

        SpawnLeaves();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (HasWon && Time.timeScale > 0f && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
        {
            int nextBuildIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextBuildIndex >= SceneManager.sceneCountInBuildSettings)
            {
                nextBuildIndex = 0;
            }

            SceneManager.LoadScene(nextBuildIndex);
        }
    }

    public void IncreaseLeaf(int numOfLeaves)
    {
        if (numOfLeaves <= 0)
        {
            return;
        }

        currentLeafNumber += numOfLeaves;

        if (currentText != null)
        {
            currentText.text = currentLeafNumber.ToString();
        }

        if (HasWon && winPanel != null && !winPanel.activeSelf)
        {
            winPanel.SetActive(true);
        }
    }

    private void SpawnLeaves()
    {
        if (LeafPrefab == null)
        {
            return;
        }

        Vector3 origin = transform.position;
        for (int i = 0; i < MaxLeafNumber; i++)
        {
            float randomYRotation = Random.Range(0f, 360f);
            Vector3 randomSpawnPosition = new Vector3(
                origin.x + Random.Range(-LeafSpreadAmount, LeafSpreadAmount),
                origin.y,
                origin.z + Random.Range(-LeafSpreadAmount, LeafSpreadAmount));
            Instantiate(LeafPrefab, randomSpawnPosition, Quaternion.Euler(0f, randomYRotation, 0f));
        }
    }
}
