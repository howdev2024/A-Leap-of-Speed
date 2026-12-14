using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StraightBullet : MonoBehaviour
{
    public float moveSpeed = 20f;
    public int damage = 10;
    private Rigidbody2D rb;

    public void SetDir(Vector2 dir)
    {
        transform.right = dir;
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = dir.normalized * moveSpeed;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            Boss boss = FindObjectOfType<Boss>();
            boss.TakeDamage(damage);
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Environment"))
        {
            Destroy(gameObject);
        }
    }
}
