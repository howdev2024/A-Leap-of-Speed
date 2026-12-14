using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    [Header("Main")]
    public float moveSpeed = 10;
    private Rigidbody2D rb;
    private Player player;
    private int attackState;
    // -1 is dodging
    // 0 is walking
    // 1 is point and shoot 5 times
    // 2 is jump then shoot 3 times
    // 3 is throw bombs upwards
    // 4 is throw bombs towards player
    // 5 is stomp on player

    private bool canControl;
    private float timer;
    public float walkTime = 2f;
    private int dir;

    [Header("Attack")]
    public Transform gun;
    public Transform firePoint;
    public GameObject bullet;
    private int num = 3;
    private float fireRate = 0.5f;

    [Header("Health")]
    public int health;
    private float startHealth;
    public Image healthBar;
    public TextMeshProUGUI healthText;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<Player>();
        canControl = false;
        attackState = 0;
        timer = walkTime;
        num = 3;
        fireRate = 0.5f;

        if (player.transform.position.x > transform.position.x)
        {
            dir = 1;
        }
        else
        {
            dir = -1;
        }

        for (int i = 0; i < 5; i++)
        {
            if (PlayerPrefs.GetInt(i.ToString(), -1) != -1)
            {
                health *= 2;
                num++;
                fireRate *= 0.9f;
            }
        }

        for (int i = 0; i < PlayerPrefs.GetInt("Skip", 0); i++)
        {
            health *= 2;
            num++;
            fireRate *= 0.9f;
        }

        startHealth = health;
    }

    private void Update()
    {
        healthBar.fillAmount = health / startHealth;
        healthText.text = health + " / " + startHealth;

        if (!canControl)
        {
            return;
        }

        if (attackState == 0) // Walking
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;

                if (dir > 0)
                {
                    rb.velocity = new(moveSpeed, rb.velocity.y);
                }
                else
                {
                    rb.velocity = new(-moveSpeed, rb.velocity.y);
                }
            }
            else
            {
                ChooseAttack();
            }
        }
        else if (attackState == 1) // Direct Shooting
        {
            gun.right = player.transform.position - gun.position;

            if (player.transform.position.x > transform.position.x)
            {
                dir = 1;
            }
            else
            {
                dir = -1;
            }

            transform.localScale = new(dir, 1, 1);
            gun.localScale = new(dir * Mathf.Abs(gun.localScale.x), gun.localScale.y);
        }
        else // attackState is -1: dodging
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                rb.velocity = new(moveSpeed * dir, rb.velocity.y);

                if (Mathf.Abs(transform.position.x - player.transform.position.x) < 10f)
                {
                    dir = (int)Mathf.Sign(transform.position.x - player.transform.position.x);
                }
            }
            else
            {
                timer = Random.Range(0.5f, 1f);

                if (timer < 0.75f)
                {
                    dir = (dir + 2) % 3 - 1; // Cycle between -1, 0, and 1
                }
                else
                {
                    dir = (dir - 2) % 3 + 1; // Cycle between 1, 0, and -1
                }
            }

            int ran = Random.Range(0, 500);

            if (ran == 67)
            {
                rb.velocity = new(rb.velocity.x, 15);
            }
        }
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
            player.SaveItems();

            if (startHealth < 1000)
            {
                FindObjectOfType<SceneFader>().Restart();
            }
            else
            {
                FindObjectOfType<SceneFader>().FadeTo("1End");
            }
        }
    }

    public void Walking()
    {
        attackState = 0;
        timer = walkTime;
    }

    private void ChooseAttack()
    {
        attackState = 1;
        StartCoroutine(Attack1());
    }

    public void SkipItem()
    {
        PlayerPrefs.SetInt("Skip", PlayerPrefs.GetInt("Skip", 0) + 1);
    }

    private IEnumerator Attack1()
    {
        for (int i = 0; i < num; i++)
        {
            yield return new WaitForSeconds(fireRate);
            GameObject b = Instantiate(bullet, firePoint.position, Quaternion.identity);
            b.GetComponent<BossBullet>().SetDir(gun.right);
        }

        attackState = -1;
        timer = Random.Range(2f, 5f);
        dir = Random.Range(-1, 2);
        yield return new WaitForSeconds(2f);
        FindObjectOfType<Vignette>().MultTargetScale(0.75f);
        yield return new WaitForSeconds(1f);
        player.SetControl(false);
        player.SpawnItemQTE(0);
    }
}
