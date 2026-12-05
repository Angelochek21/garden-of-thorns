using UnityEngine;
using TMPro; 

public class KeyCollector : MonoBehaviour
{
    public int keysCollected = 0;
    public TextMeshProUGUI scoreText; 

    void Start()
    {
        UpdateScoreUI();
    }

    public void CollectKey(GameObject keyObject)
    {
        keysCollected++;
        UpdateScoreUI();
        Destroy(keyObject);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Ключи: " + keysCollected.ToString();
        }
    }
}
