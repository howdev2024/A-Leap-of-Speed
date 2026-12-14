using UnityEngine.EventSystems;
using UnityEngine;
using TMPro;

public class Player2 : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5;
    private Rigidbody2D rb;
    private Vector2 mousePos;
    private bool isMoving;
    private bool canMove;
    public GameObject pointer;

    [Header("Animation")]
    public float animationSpeed = 1;
    private Animator ani;
    private float animationTimer;
    public float scaleOffset = 0.1f;

    [Header("LoseAndWin")]
    public GameObject discoveredPanel;
    private float timer;
    public TextMeshProUGUI timerText;
    public GameObject outOfTimePanel;
    public GameObject winPanel;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        animationTimer = 0;
        isMoving = false;
        canMove = false;
        timer = 60f;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject() && canMove)
        {
            Camera cam = FindObjectOfType<Camera>();
            mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
            pointer.SetActive(true);
            pointer.transform.position = mousePos;
            isMoving = true;
            ani.SetBool("IsWalking", true);
        }

        GetComponent<Collider2D>().enabled = canMove;

        if (canMove && timer > 0)
        {
            timer -= Time.deltaTime;
            timerText.text = ((int)timer).ToString();

            if (timer < 0)
            {
                GameOver(false);
            }
        }

        if (isMoving)
        {
            if (Vector2.Distance(transform.position, mousePos) < 0.5f)
            {
                isMoving = false;
                ani.SetBool("IsWalking", false);
                pointer.SetActive(false);
                rb.velocity = Vector2.zero;
            }
            else
            {
                rb.velocity = (mousePos - (Vector2)transform.position).normalized * moveSpeed;
            }
        }
        
        animationTimer += Time.deltaTime * animationSpeed;
        transform.localScale = new(1 + (Mathf.Sin(animationTimer) * scaleOffset), 1 - (Mathf.Sin(animationTimer) * scaleOffset));

        if (mousePos.x < transform.position.x)
        {
            transform.localScale = new(-1f * transform.localScale.x, transform.localScale.y);
        }

        if (animationTimer > 676767)
        {
            animationTimer = 0;
        }
    }

    public void GameOver(bool discovered)
    {
        SetMovement(false);

        if (discovered)
        {
            discoveredPanel.SetActive(true);
        }
        else
        {
            outOfTimePanel.SetActive(true);
        }
    }

    public void Win()
    {
        SetMovement(false);
        winPanel.SetActive(true);

        Zombie2[] zombies = FindObjectsOfType<Zombie2>();

        for (int i = 0; i < zombies.Length; i++)
        {
            zombies[i].Escape();
        }
    }

    public void SetMovement(bool move)
    {
        canMove = move;
        mousePos = transform.position;
    }
}
