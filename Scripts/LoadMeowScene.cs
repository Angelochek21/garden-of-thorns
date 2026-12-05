using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadMeowScene : MonoBehaviour
{
    public void LoadNextScene()
    {
        SceneManager.LoadScene("Meow");
    }
}
