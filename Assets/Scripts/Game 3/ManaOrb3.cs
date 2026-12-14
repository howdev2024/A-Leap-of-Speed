using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManaOrb3 : MonoBehaviour
{
    public float moveSpeed = 15f;
    public float delay = 2f;
    private Rigidbody2D rb;
    public Vector2 viewportTarget;
    private Vector2 target;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        target = FindObjectOfType<Camera>().ViewportToWorldPoint(viewportTarget);
        delay *= Random.Range(0.8f, 1.2f);
    }

    private void Update()
    {
        if (delay > 0)
        {
            delay -= Time.deltaTime;
        }
        else
        {
            transform.position = Vector2.Lerp(transform.position, target, Time.deltaTime * moveSpeed);

            if (Vector2.Distance(transform.position, target) < 0.5f)
            {
                delay = 67f;
                FindObjectOfType<Cube3>().orbNum++;
                Destroy(gameObject);
            }

            rb.gravityScale = 0;
            rb.velocity = Vector2.zero;
        }
    }
}
