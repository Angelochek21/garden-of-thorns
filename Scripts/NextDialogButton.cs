using UnityEngine;
using UnityEngine.SceneManagement;

public class NextDialogButton : MonoBehaviour
{
    public void NextDialog()
    {
        SceneManager.LoadScene("DIALOG2");
    }
}
