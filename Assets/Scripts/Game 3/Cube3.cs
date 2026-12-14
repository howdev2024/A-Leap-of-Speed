using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Cube3 : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    private float oriSpeed;
    private Rigidbody2D rb;
    private Animator spriteAni;
    private bool moving;
    private Vector2 oriPos;
    private bool respawning;
    public float spawnTime = 1f;
    private float spawnTimer;
    public UnityEvent endBattleEvent;
    private bool battling;
    public Animation cannotLeave;
    public Sprite colored;
    public GameObject win;

    [Header("Orbs")]
    public int minOrbs;
    public int maxOrbs;
    [HideInInspector]
    public int orbNum;
    public GameObject manaOrb;
    public float orbSpeed = 20f;
    public GameObject itemsUI;
    public TextMeshProUGUI orbText;

    [Header("Jumping")]
    public Transform sprite;
    public float rotateSpeed;
    public Transform groundCheck;
    public Vector2 groundCheckBox;
    public LayerMask environmentLayer;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        oriPos = transform.position;
        oriSpeed = moveSpeed;
        spriteAni = GetComponentInChildren<Animator>();
        battling = false;
    }

    private void Update()
    {
        if (moving)
        {
            bool canJump = Physics2D.OverlapBox(groundCheck.position, groundCheckBox, 0f, environmentLayer);

            if (!canJump)
            {
                float rot = sprite.rotation.eulerAngles.y;
                sprite.Rotate(new(0, 0, rot == 0 ? -1f : 1f), rotateSpeed);
            }
            else
            {
                Vector2 targetUp;
                float upX = sprite.up.x;
                float upY = sprite.up.y;

                if (upX > 0)
                {
                    if (upY > 0)
                    {
                        if (upX > upY)
                        {
                            targetUp = Vector2.right;
                        }
                        else
                        {
                            targetUp = Vector2.up;
                        }
                    }
                    else
                    {
                        if (upX > -upY)
                        {
                            targetUp = Vector2.right;
                        }
                        else
                        {
                            targetUp = Vector2.down;
                        }
                    }
                }
                else
                {
                    if (upY > 0)
                    {
                        if (-upX > upY)
                        {
                            targetUp = Vector2.left;
                        }
                        else
                        {
                            targetUp = Vector2.up;
                        }
                    }
                    else
                    {
                        if (-upX > -upY)
                        {
                            targetUp = Vector2.left;
                        }
                        else
                        {
                            targetUp = Vector2.down;
                        }
                    }
                }

                sprite.up = Vector2.Lerp(sprite.up, targetUp, Time.deltaTime * 10);
            }

            if (respawning)
            {
                rb.velocity = Vector2.zero;
            }
            else
            {
                rb.velocity = new(moveSpeed, rb.velocity.y);

                if (transform.position.x > 25f)
                {
                    if (sprite.GetComponent<SpriteRenderer>().sprite == colored)
                    {
                        respawning = true;
                        win.SetActive(true);
                        FindObjectOfType<Tree3>().GetComponent<Collider2D>().enabled = false;
                    }
                    else
                    {
                        transform.position = oriPos;
                        moveSpeed = oriSpeed;
                        spawnTimer = spawnTime;
                        respawning = true;
                        sprite.up = Vector2.up;
                        CheckSpikes(null);
                    }
                }
            }
        }
        else
        {
            if (battling)
            {
                if (transform.position.x - oriPos.x < 0.1f)
                {
                    transform.position = oriPos;
                    rb.velocity = new(0, rb.velocity.y);
                    battling = false;
                    endBattleEvent.Invoke();
                }
                else
                {
                    rb.velocity = new(-moveSpeed, rb.velocity.y);
                }
            }
        }

        transform.localScale = new(moving ? -1 : 1, 1, 1);

        if (respawning)
        {
            if (spawnTimer > 0)
            {
                spawnTimer -= Time.deltaTime;
            }
            else
            {
                respawning = false;
            }
        }
        else
        {
            itemsUI.SetActive(moving);
        }

        spriteAni.SetBool("Respawning", respawning);

        if (orbText != null)
        {
            orbText.text = orbNum.ToString();
        }
    }

    public void SetMoving(bool move)
    {
        moving = move;

        if (moving)
        {
            battling = true;
        }
    }

    public void CheckSpikes(GameObject g)
    {
        if (g != null)
        {
            g.SetActive(false);
        }

        SpikeSpawner3[] spawners = FindObjectsOfType<SpikeSpawner3>();

        foreach (var s in spawners)
        {
            if (!s.SpikesCleared())
            {
                if (g == null)
                {
                    cannotLeave.Play();
                }

                return;
            }
        }

        SetMoving(false);
    }

    public void SwitchSprite()
    {
        sprite.GetComponent<SpriteRenderer>().sprite = colored;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard") && !respawning)
        {
            int random = Random.Range(minOrbs, maxOrbs + 1);

            for (int i = 0; i < random; i++)
            {
                GameObject orb = Instantiate(manaOrb, transform.position, Quaternion.identity);
                Vector2 dir = new(Random.Range(-1f, 1f), Random.Range(1f, 2f));
                orb.GetComponent<Rigidbody2D>().velocity = dir.normalized * orbSpeed;
            }

            collision.GetComponent<Spike3>().TakeDamage();
            transform.position = oriPos;
            moveSpeed = oriSpeed;
            spawnTimer = spawnTime;
            respawning = true;
        }
    }
}
