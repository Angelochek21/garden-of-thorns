using UnityEngine;
using UnityEngine.SceneManagement;

public class ToSampleButton : MonoBehaviour
{
    public void ToSample()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
