using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public int damage = 15;
    public float explodeSize = 5;
    public float moveSpeed;
    private Rigidbody2D rb;
    public Sprite sixSeven;

    public void SetDir(Vector2 dir)
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = dir.normalized * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            transform.localScale = new(explodeSize, explodeSize);
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0;
            Destroy(gameObject, 0.2f);

            int ran = Random.Range(60, 70);

            if (ran == 67)
            {
                GetComponent<SpriteRenderer>().sprite = sixSeven;
            }
        }

        if (collision.gameObject.CompareTag("Boss"))
        {
            FindObjectOfType<Boss>().TakeDamage(damage);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explodeSize);
    }
}
