using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayManager : MonoBehaviour
{
    public int MaxLeafNumber;
    public int currentLeafNumber=0;
    public float LeafSpreadAmount=0;
    public GameObject LeafPrefab;
    public static PlayManager Instance=null;

    //UI
    [SerializeField] TMP_Text currentText;
    [SerializeField] TMP_Text maxText;
    [SerializeField] GameObject winPanel;
    private void Awake()
    {
        if (Instance != null)
            Destroy(this);
        else
        {
            Instance = this;
            maxText.text = MaxLeafNumber.ToString();
            currentText.text = currentLeafNumber.ToString();
            SpawnLeafs();
        }
    }
    void SpawnLeafs()
    {
        for (int i = 0; i < MaxLeafNumber; i++)
        {
            var randomYRotation = Random.Range(0, 359);
            Vector3 randomSpawnPosition = new Vector3(transform.position.x+Random.Range(-LeafSpreadAmount, LeafSpreadAmount), transform.position.y, transform.position.z+Random.Range(-LeafSpreadAmount, LeafSpreadAmount));
            Instantiate(LeafPrefab, randomSpawnPosition, Quaternion.Euler(0, randomYRotation, 0));
        }
    }
    public void IncreaseLeaf(int numOfLeaves)
    {
        currentLeafNumber+= numOfLeaves;
        currentText.text = currentLeafNumber.ToString();
        if(currentLeafNumber >= MaxLeafNumber)
        {
            winPanel.SetActive(true);
        }
    }
    private void Update()
    {
        if(currentLeafNumber >= MaxLeafNumber && Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
