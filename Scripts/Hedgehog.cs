using UnityEngine;
using System.Collections;

public class HedgehogWalk : MonoBehaviour
{
    public float speed = 2f;       
    public float distance = 2f;     
    public float bounceForce = 12f; 

    private SpriteRenderer spriteRenderer;
    private Vector3 startPos;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPos = transform.position;
        StartCoroutine(WalkRoutine());
    }

    IEnumerator WalkRoutine()
    {
        while (true)
        {
           
            spriteRenderer.flipX = false;
            yield return MoveTo(startPos.x + distance);

           
            spriteRenderer.flipX = true;
            yield return MoveTo(startPos.x - distance);
        }
    }

    IEnumerator MoveTo(float targetX)
    {
        while (Mathf.Abs(transform.position.x - targetX) > 0.1f)
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.MoveTowards(pos.x, targetX, speed * Time.deltaTime);
            transform.position = pos;
            yield return null;
        }
    }

  
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           
            Hero heroScript = collision.gameObject.GetComponent<Hero>();

            if (heroScript != null)
            {
               
                heroScript.BounceUp(bounceForce);
            }
        }
    }
}
