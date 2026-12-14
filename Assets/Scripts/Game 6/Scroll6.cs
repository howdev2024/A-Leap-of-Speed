using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scroll6 : MonoBehaviour
{
    private float oriX;
    private float midLine;
    public float speedMult = 1.1f;
    public float midLineRange = 2f;
    public float amplitude = 1f;
    public float impactSize = 2f;

    private void Start()
    {
        oriX = transform.position.x;
        Respawn();
    }

    private void FixedUpdate()
    {
        transform.position = new(transform.position.x - (Chunk6.speed * Time.fixedDeltaTime),
                (amplitude * Mathf.Sin(transform.position.x * Mathf.PI / Chunk6.speed)) + midLine);

        if (transform.position.x < -oriX)
        {
            Respawn();
        }
        else if (transform.position.x < FindObjectOfType<Player6>().transform.position.x - (0.1f * Mathf.Sqrt(Chunk6.speed)))
        {
            GetComponent<Collider2D>().enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Chunk6.speed *= speedMult;
            Respawn();
            SoundManager.instance.Play("Sub Bass", 0);
        }
    }

    void Respawn()
    {
        StartCoroutine(Respawning());
    }

    IEnumerator Respawning()
    {
        float t = 1;

        while (t > 0)
        {
            t -= Time.deltaTime * 2;
            GetComponent<SpriteRenderer>().color = new(1, 1, 1, t);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector2.one * impactSize, 1 - t);
            yield return null;
        }

        midLine = Random.Range(-midLineRange, midLineRange);
        transform.position = new(oriX, midLine);
        GetComponent<SpriteRenderer>().color = new(1, 1, 1, 1);
        transform.localScale = Vector2.one;
        GetComponent<Collider2D>().enabled = true;
    }
}
