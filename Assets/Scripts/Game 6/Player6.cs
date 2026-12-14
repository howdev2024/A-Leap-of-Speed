using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Player6 : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool onGround;
    public Transform groundCheck;
    public Vector2 groundCheckBox;
    public float jumpForce;
    public LayerMask groundLayer;
    private int jumpNum;
    private float oriX;

    private string currButton;
    public float floatActivateTime = 0.3f;
    private float floatingTimer = 0;
    public float floatMinVy = -1f;

    public Transform wallCheck;
    public Vector2 wallCheckBox;
    public float hitSlowFactor = 1.1f;
    public float invincibleTime = 1f;
    private float iTimer;

    private Animator ani;

    public TextMeshProUGUI speedText;
    public int levelLength = 1000; // In number of blocks;
    public int currLength;
    public int flattenThreshold;
    public int noSpawnThreshold;
    public TextMeshProUGUI percentText;
    public Image progressBar;

    public Move6[] grounds;

    public TextMeshProUGUI extraText;
    private float extraDistance;

    private bool gameEnd;
    public GameObject gameEndCanvas;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    public bool playWhoosh;
    private bool startFloat;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        oriX = transform.position.x;
        floatingTimer = floatActivateTime;
        startFloat = true;
    }

    private void Update()
    {
        onGround = Physics2D.OverlapBox(groundCheck.position, groundCheckBox, 0, groundLayer);

        if (onGround)
        {
            startFloat = false;
        }

        if (startFloat)
        {
            rb.velocity = new(0, Mathf.Max(rb.velocity.y, floatMinVy));
        }

        transform.position = new(oriX, transform.position.y);

        bool hitWall = Physics2D.OverlapBox(wallCheck.position, wallCheckBox, 0, groundLayer);

        if (hitWall && iTimer <= 0)
        {
            iTimer = invincibleTime;
            Chunk6.speed /= hitSlowFactor;
            FindObjectOfType<CameraShake>().Shake(0.2f, 0.2f);
            SoundManager.instance.Play("Ground", 0);
        }

        if (iTimer > 0)
        {
            iTimer -= Time.deltaTime;
        }

        if (onGround)
        {
            if (rb.velocity.y < 0)
            {
                jumpNum = 2;
                floatingTimer = floatActivateTime;
                currButton = "";
            }

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
            {
                jumpNum--;
                rb.velocity = new(0, jumpForce);
                SoundManager.instance.Play("Jump", 0);
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                currButton = "space";

                if (jumpNum > 0)
                {
                    jumpNum--;
                    rb.velocity = new(0, jumpForce);
                    SoundManager.instance.Play("Jump", 0);
                }
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                currButton = "w";

                if (jumpNum > 0)
                {
                    jumpNum--;
                    rb.velocity = new(0, jumpForce);
                    SoundManager.instance.Play("Jump", 0);
                }
            }

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                currButton = "uparrow";

                if (jumpNum > 0)
                {
                    jumpNum--;
                    rb.velocity = new(0, jumpForce);
                    SoundManager.instance.Play("Jump", 0);
                }
            }

            if (currButton == "space")
            {
                if (Input.GetKey(KeyCode.Space))
                {
                    if (floatingTimer > 0)
                    {
                        floatingTimer -= Time.deltaTime;
                    }
                    else
                    {
                        rb.velocity = new(0, Mathf.Max(rb.velocity.y, floatMinVy));
                    }
                }
            }
            else if (currButton == "w")
            {
                if (Input.GetKey(KeyCode.W))
                {
                    if (floatingTimer > 0)
                    {
                        floatingTimer -= Time.deltaTime;
                    }
                    else
                    {
                        rb.velocity = new(0, Mathf.Max(rb.velocity.y, floatMinVy));
                    }
                }
            }
            else if (currButton == "uparrow")
            {
                if (Input.GetKey(KeyCode.UpArrow))
                {
                    if (floatingTimer > 0)
                    {
                        floatingTimer -= Time.deltaTime;
                    }
                    else
                    {
                        rb.velocity = new(0, Mathf.Max(rb.velocity.y, floatMinVy));
                    }
                }
            }
        }

        ani.SetBool("OnGround", onGround);
        ani.SetFloat("Vy", rb.velocity.y);
        ani.SetBool("Floating", (floatingTimer <= 0 && rb.velocity.y >= floatMinVy) || startFloat);

        if (speedText != null)
        {
            speedText.text = "Speed: " + (Chunk6.speed / 2).ToString("0.00") + " m/s";
            // average sprinting speed: ~4.5 m/s
        }

        float percent = 100.0f * currLength / levelLength;

        if (percentText != null)
        {
            percentText.text = Mathf.Min(percent, 100).ToString("0.00") + "%";
        }

        if (progressBar != null)
        {
            progressBar.fillAmount = percent / 100;
        }

        if (extraText != null && extraText.gameObject.activeSelf && !gameEnd)
        {
            extraDistance += Time.deltaTime * Chunk6.speed;
            extraText.text = "Extra Distance: " + extraDistance.ToString("0.00") + " m";
        }

        if (playWhoosh)
        {
            SoundManager.instance.Play("Whoosh", 0);
        }
    }

    public void AddProgress()
    {
        currLength++;
        
        if (currLength > flattenThreshold)
        {
            flattenThreshold *= 10;
            Chunk6[] chunks = FindObjectsOfType<Chunk6>();

            for (int i = 0; i < chunks.Length; i++)
            {
                chunks[i].Flatten();
            }
        }

        if (currLength > noSpawnThreshold)
        {
            noSpawnThreshold *= 10;
            Chunk6[] chunks = FindObjectsOfType<Chunk6>();

            for (int i = 0; i < chunks.Length; i++)
            {
                chunks[i].minX = -676767;
            }
        }

        if (currLength > levelLength)
        {
            for (int i = 0; i < grounds.Length; i++)
            {
                grounds[i].spd = Mathf.Sqrt(Chunk6.speed);
            }

            if (extraText != null)
            {
                extraText.gameObject.SetActive(true);
            }
        }
    }

    public void EndGame()
    {
        gameEnd = true;
        string score = extraDistance.ToString("0.00");

        if (scoreText != null)
        {
            scoreText.text = "The samurai took a leap of faith, he jumped " + score + " m.";
        }

        float high = PlayerPrefs.GetFloat("Highscore", 0);

        if (high == 0)
        {
            highScoreText.text = "He does not remember any other lifetime.";
            PlayerPrefs.SetFloat("Highscore", extraDistance);
        }
        else
        {
            if (high < extraDistance)
            {
                highScoreText.text = "He does not remember any other lifetime where he jumped farther than this.";
                PlayerPrefs.SetFloat("Highscore", extraDistance);
            }
            else
            {
                highScoreText.text = "He remembers a time where he jumped " + high + " m.";
            }
        }

        gameEndCanvas.SetActive(true);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckBox);
        Gizmos.DrawWireCube(wallCheck.position, wallCheckBox);
    }
}
