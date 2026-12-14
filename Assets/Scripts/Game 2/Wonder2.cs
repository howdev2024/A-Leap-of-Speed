using UnityEngine;

public class Wonder2 : MonoBehaviour
{
    public float moveSpeed = 5;
    private Rigidbody2D rb;
    private Animator ani;
    public Vector2[] targets;
    private int index = 0;
    private bool indexGoUp;
    public float stayTime = 3f;
    private float stayTimer;
    private bool canMove;
    private bool returning;
    public GameObject dots;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        index = 0;
        indexGoUp = true;
        stayTimer = Random.Range(0f, stayTime);
        canMove = true;
        returning = false;

    }

    private void Update()
    {
        if (canMove)
        {
            if (dots != null)
            {
                dots.SetActive(returning);
            }

            if (stayTimer > 0)
            {
                stayTimer -= Time.deltaTime;

                if (returning && index == -1)
                {
                    stayTimer = 1f;
                }

                rb.velocity = Vector2.zero;
            }
            else
            {
                if (Vector2.Distance(transform.position, targets[index]) > 0.5f)
                {
                    rb.velocity = (targets[index] - (Vector2)transform.position).normalized * moveSpeed;

                    if (targets[index].x > transform.position.x)
                    {
                        transform.localScale = new(1, 1, 1);
                    }
                    else
                    {
                        transform.localScale = new(-1, 1, 1);
                    }

                    ani.SetBool("isWalking", true);
                }
                else
                {
                    stayTimer = stayTime;

                    if (indexGoUp)
                    {
                        if (index >= targets.Length - 1)
                        {
                            indexGoUp = false;
                            index--;
                        }
                        else
                        {
                            index++;
                        }
                    }
                    else
                    {
                        if (index <= 0)
                        {
                            if (!returning)
                            {
                                indexGoUp = true;
                                index++;
                            }
                            else
                            {
                                index = -1;
                            }
                        }
                        else
                        {
                            index--;
                        }
                    }

                    ani.SetBool("isWalking", false);
                }
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
            ani.SetBool("isWalking", false);
        }
    }

    public void SetMovement(bool move)
    {
        canMove = move;
        Transform player = FindObjectOfType<Player2>().transform;

        if (player.position.x > transform.position.x)
        {
            transform.localScale = new(1, 1, 1);
            player.localScale = new(-1, 1, 1);
        }
        else
        {
            transform.localScale = new(-1, 1, 1);
            player.localScale = new(1, 1, 1);
        }
    }

    public void StartReturning(bool re)
    {
        if (re)
        {
            returning = true;
            stayTimer = 0;

            if (indexGoUp)
            {
                index--;
            }

            indexGoUp = false;
        }
        else
        {
            returning = false;
            index = 0;
        }
    }

    public void ResetWonder()
    {
        index = 0;
        stayTimer = 0;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        for (int i = 0; i < targets.Length; i++)
        {
            Gizmos.DrawWireSphere(targets[i], 0.25f);

            if (i < targets.Length - 1)
            {
                Gizmos.DrawLine(targets[i], targets[i + 1]);
            }
        }
    }
}
