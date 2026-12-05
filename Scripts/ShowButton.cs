using UnityEngine;

public class ShowButton : MonoBehaviour
{
  
    public GameObject buttonToShow;

    private void Start()
    {
       
        if (buttonToShow != null)
        {
            buttonToShow.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
       
        Debug.Log("В зону зашел объект: " + other.name);

        
        if (other.CompareTag("Player"))
        {
            Debug.Log("Это Игрок. Включаем кнопку.");
            if (buttonToShow != null)
            {
                buttonToShow.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
     
        if (other.CompareTag("Player"))
        {
            Debug.Log("Игрок вышел. Выключаем кнопку.");
            if (buttonToShow != null)
            {
                buttonToShow.SetActive(false);
            }
        }
    }
}
