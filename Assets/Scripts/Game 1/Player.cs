using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("Main")]
    public float moveSpeed;
    private Rigidbody2D rb;
    private bool canControl;

    [Header("Jump")]
    public Transform groundCheck;
    public Vector2 groundCheckBox;
    public LayerMask environmentLayer;
    public float jumpForce;
    private bool canJump = false;

    [Header("Wall")]
    public Transform wallCheck;
    public Vector2 wallCheckBox;
    private bool hitWall;

    [Header("Health")]
    public int startHealth = 10;
    private float health;
    public Image healthBar;

    [Header("Items")]
    public Image[] shownItems;
    [HideInInspector]
    public List<Item> items;

    [Header("Attack")]
    public Transform gun;
    public Transform firePoint;
    private int attackIndex;
    private float atkTimer;
    public GameObject straightBullet;
    private Boss boss;
    private int atkIndex;

    [Header("Attack1")]
    public float atk1FireRate = 0.5f;
    public int atk1Num = 5;
    private int atk1StartNum;

    [Header("Attack2")]
    public float atk2FireRate = 0.2f;
    public int atk2Num = 3;
    private int atk2StartNum;

    [Header("Attack3")]
    public int atk3Num = 4;
    private int atk3StartNum;
    public float atk3FireRate = 0.1f;
    public float atk3TargetGap = 2;
    public GameObject bomb;

    [Header("Attack4")]
    public GameObject bigBomb;
    private float atk4Timer;

    [Header("Attack5")]
    public int atk5Num = 5;
    private float atk5Timer;
    private bool stomping;
    private int atk5StartNum;
    public LayerMask bossLayer;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        canJump = true;
        canControl = false;
        health = startHealth;
        attackIndex = -1;
        atkIndex = 0;
        boss = FindObjectOfType<Boss>();
        atk1StartNum = atk1Num;
        atk2StartNum = atk2Num;
        atk3StartNum = atk3Num;
        atk5StartNum = atk5Num;
    }

    private void Update()
    {
        canJump = Physics2D.OverlapBox(groundCheck.position, groundCheckBox, 0, environmentLayer);

        if (!canControl)
        {
            if (attackIndex >= 0 && attackIndex < items.Count)
            {
                int itemIndex = items[attackIndex].index;

                if (itemIndex == 0)
                {
                    if (atk1Num == 0)
                    {
                        atk1Num = atk1StartNum;
                        attackIndex++;

                        if (attackIndex >= items.Count)
                        {
                            BossTurn();
                        }
                        else
                        {
                            StartCoroutine(DelayedSpawnQTE(attackIndex));
                        }
                    }

                    if (boss.transform.position.x > transform.position.x)
                    {
                        transform.localScale = new(1, 1, 1);
                    }
                    else
                    {
                        transform.localScale = new(-1, 1, 1);
                    }

                    gun.right = boss.transform.position - transform.position;
                    gun.localScale = transform.localScale * gun.localScale.y;

                    if (atkTimer > 0)
                    {
                        atkTimer -= Time.deltaTime;
                    }
                    else 
                    {
                        atkTimer = atk1FireRate;
                        GameObject b = Instantiate(straightBullet, firePoint.position, Quaternion.identity);
                        b.GetComponent<StraightBullet>().SetDir(gun.right);
                        atk1Num--;
                    }
                }
                else if (itemIndex == 1)
                {
                    if (atk2Num == 0)
                    {
                        atk2Num = atk2StartNum;
                        attackIndex++;

                        if (attackIndex >= items.Count)
                        {
                            BossTurn();
                        }
                        else
                        {
                            StartCoroutine(DelayedSpawnQTE(attackIndex));
                        }
                    }
                    else
                    {
                        rb.velocity = new(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -0.1f, jumpForce));
                    }

                    if (canJump)
                    {
                        rb.velocity = new(rb.velocity.x, jumpForce);
                    }
                    
                    if (rb.velocity.y < 0)
                    {
                        gun.right = boss.transform.position - transform.position;
                        gun.localScale = transform.localScale * gun.localScale.y;

                        if (atkTimer > 0)
                        {
                            atkTimer -= Time.deltaTime;
                        }
                        else
                        {
                            atkTimer = atk2FireRate;
                            GameObject b = Instantiate(straightBullet, firePoint.position, Quaternion.identity);
                            b.GetComponent<StraightBullet>().SetDir(gun.right);
                            atk2Num--;
                        }
                    }
                }
                else if (itemIndex == 2)
                {
                    if (atk3Num == 0)
                    {
                        atk3Num = atk3StartNum;
                        attackIndex++;

                        if (attackIndex >= items.Count)
                        {
                            BossTurn();
                        }
                        else
                        {
                            StartCoroutine(DelayedSpawnQTE(attackIndex));
                        }
                    }

                    if (atkTimer > 0)
                    {
                        atkTimer -= Time.deltaTime;
                    }
                    else
                    {
                        atkTimer = atk3FireRate;
                        atk3Num--;
                        float firstX = transform.position.x - ((atk3StartNum - 1) / 2 * atk3TargetGap);
                        Vector2 target = new(firstX + (atk3Num * atk3TargetGap), transform.position.y + 2f);
                        GameObject b = Instantiate(bomb, firePoint.position, Quaternion.identity);
                        b.GetComponent<Bomb>().SetDir(target - (Vector2)firePoint.position);
                        transform.localScale = new(1, 1, 1);
                        gun.right = target - (Vector2)firePoint.position;
                        gun.localScale = transform.localScale * gun.localScale.y;
                    }
                }
                else if (itemIndex == 3)
                {
                    if (atk4Timer > 0)
                    {
                        atk4Timer -= Time.deltaTime;
                    }
                    else
                    {
                        atk4Timer = 1f;
                        Vector2 dir = new(Mathf.Sign(boss.transform.position.x - transform.position.x) * 7, 2);
                        transform.localScale = new(1, 1, 1);
                        gun.right = dir;
                        gun.localScale = transform.localScale * gun.localScale.y;
                        GameObject b = Instantiate(bigBomb, firePoint.position, Quaternion.identity);
                        b.GetComponent<Bomb>().SetDir(dir);
                        attackIndex++;

                        if (attackIndex >= items.Count)
                        {
                            BossTurn();
                        }
                        else
                        {
                            StartCoroutine(DelayedSpawnQTE(attackIndex));
                        }
                    }
                }
                else if (itemIndex == 4)
                {
                    if (atk5Num == 0)
                    {
                        atk5Num = atk5StartNum;
                        stomping = false;
                        attackIndex++;

                        if (attackIndex >= items.Count)
                        {
                            BossTurn();
                        }
                        else
                        {
                            StartCoroutine(DelayedSpawnQTE(attackIndex));
                        }
                    }

                    if (atk5Timer > 0)
                    {
                        atk5Timer -= Time.deltaTime;
                    }
                    else
                    {
                        if (!stomping)
                        {
                            transform.localScale = new(Mathf.Sign(boss.transform.position.x - transform.position.x), 1);
                            rb.velocity = new(transform.localScale.x * 50, jumpForce * 2);
                        }

                        atk5Timer = 676767;
                    }

                    if (atk5Timer > 6767)
                    {
                        if (transform.localScale.x != Mathf.Sign(boss.transform.position.x - transform.position.x) || stomping)
                        {
                            rb.velocity = new(0, -jumpForce * 1.5f);
                            stomping = true;
                            atk5Timer = 670;
                        }
                    }

                    if (stomping)
                    {
                        transform.position = new(boss.transform.position.x - 0.01f, transform.position.y);

                        if (atk5Timer > 67 && Physics2D.OverlapBox(groundCheck.position, groundCheckBox, 0, bossLayer))
                        {
                            atk5Timer = 0.25f;
                            atk5Num--;
                            boss.TakeDamage(15);

                            if (atk5Num > 0)
                            {
                                rb.velocity = new(0, jumpForce * 2);
                            }
                            else
                            {
                                rb.velocity = new(transform.localScale.x, jumpForce);
                            }
                        }
                    }
                }
            }

            return;
        }

        hitWall = Physics2D.OverlapBox(wallCheck.position, wallCheckBox, 0, environmentLayer);

        if (!hitWall)
        {
            rb.velocity = new(Input.GetAxis("Horizontal") * moveSpeed, rb.velocity.y);
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            transform.localScale = new(1, 1, 1);
            healthBar.fillOrigin = 0;
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            transform.localScale = new(-1, 1, 1);
            healthBar.fillOrigin = 1;
        }

        if (canJump && Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new(rb.velocity.x, jumpForce);
        }

        healthBar.fillAmount = health / startHealth;

        for (int i = 0; i < items.Count; i++)
        {
            shownItems[i].sprite = items[i].sprite;
            shownItems[i].GetComponent<Animator>().SetBool("Enabled", true);
        }
    }

    public void StartAttack()
    {
        canControl = false;
        attackIndex = atkIndex;
    }

    public void SetControl(bool control)
    {
        canControl = control;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        FindObjectOfType<CameraShake>().Shake(0.1f, 0.2f);

        if (health <= 0)
        {
            StartCoroutine(Die());
        }
    }

    public void SpawnItemQTE(int index)
    {
        Item item = items[index];
        FindObjectOfType<QTEManager>().SpawnQTE(item);

        for (int i = 0; i < shownItems.Length; i++)
        {
            shownItems[i].GetComponent<Animator>().SetBool("Flickering", i == index);
        }

    }

    IEnumerator DelayedSpawnQTE(int index)
    {
        atkIndex = attackIndex;
        attackIndex = -1;
        yield return new WaitForSeconds(1);
        SpawnItemQTE(index);
    }

    public void BossTurn()
    {
        canControl = true;
        boss.Walking();
        atkIndex = 0;
        attackIndex = -1;
        FindObjectOfType<Vignette>().ReturnToOriScale();

        for (int i = 0; i < shownItems.Length; i++)
        {
            shownItems[i].GetComponent<Animator>().SetBool("Flickering", false);
        }
    }

    private IEnumerator Die()
    {
        canControl = false;
        yield return new WaitForSeconds(1f);
        FindObjectOfType<SceneFader>().Restart();
        PlayerPrefs.DeleteAll();
    }

    public void SaveItems()
    {
        for (int i = 0; i < Mathf.Min(5, items.Count); i++)
        {
            PlayerPrefs.SetInt(i.ToString(), items[i].index);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckBox);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(wallCheck.position, wallCheckBox);
    }
}
