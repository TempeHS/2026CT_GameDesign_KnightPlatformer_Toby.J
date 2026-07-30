using UnityEngine;
using System.Collections;


public class GameController : MonoBehaviour
{
    Rigidbody2D playerRb;
    Vector2 startPos;
    Vector3 originalScale;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        startPos = transform.position;
        originalScale = transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    void Die()
    {
        StartCoroutine(Respawn(0.5f));
    }

    IEnumerator Respawn(float duration)
    {
        playerRb.linearVelocity = Vector2.zero;
        playerRb.simulated = false;
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        yield return new WaitForSeconds(duration);
        transform.position = startPos;
        if (sr != null) sr.enabled = true;
        if (col != null) col.enabled = true;
        playerRb.linearVelocity = Vector2.zero;
        playerRb.simulated = true;
    }
}
