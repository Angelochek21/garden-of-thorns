using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public KeyCollector collector;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            collector.CollectKey(gameObject);
        }
    }
}
