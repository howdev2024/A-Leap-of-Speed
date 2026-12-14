using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird5 : MonoBehaviour
{
    public enum BirdType
    {
        None,
        Fast,
        Explode,
        Spinning
    }

    public BirdType type;
    public float speedMult = 10f;
    public Sprite explodeSprite;
    public float explodeSize;
    public bool activated;
    public LayerMask enemyLayer;
    public float spinSpeed = 10f;
    private bool spinning;
    public float spinningTime = 20f;
    public float attractionForce = 20f;

    public void Ability()
    {
        if (!activated)
        {
            if (type == BirdType.Fast)
            {
                GetComponent<Rigidbody2D>().velocity *= speedMult;
            }
            else if (type == BirdType.Explode)
            {
                transform.localScale *= explodeSize;
                GetComponent<SpriteRenderer>().sprite = explodeSprite;

                Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, transform.localScale.x * 2, enemyLayer);

                foreach (Collider2D c in colliders)
                {
                    Rigidbody2D rb = c.GetComponent<Rigidbody2D>();
                    rb.velocity = 10 * transform.localScale.x * (rb.position - (Vector2)transform.position);
                }
            }
            else if (type == BirdType.Spinning)
            {
                spinning = true;
            }

            activated = true;
        }
    }

    private void Update()
    {
        if (type == BirdType.Explode)
        {
            if (activated)
            {
                if (transform.localScale.x > 0)
                {
                    transform.localScale -= Vector3.one * Time.deltaTime;
                }
                else
                {
                    gameObject.SetActive(false);
                }
            }
        }
        else if (type == BirdType.Spinning && spinning)
        {
            GetComponent<Rigidbody2D>().angularVelocity = spinSpeed;

            if (spinningTime > 0)
            {
                spinningTime -= Time.deltaTime;
            }
            else
            {
                if (transform.localScale.x > 0)
                {
                    transform.localScale -= Vector3.one * Time.deltaTime;
                }
                else
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Rigidbody") && spinning)
        {
            collision.GetComponent<Rigidbody2D>().velocity = (transform.position - collision.transform.position) * attractionForce;
        }
    }
}
