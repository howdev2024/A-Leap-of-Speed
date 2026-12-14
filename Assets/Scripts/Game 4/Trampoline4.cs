using UnityEngine;

public enum Operation4 {Addition, Multiplication, Division}

public class Trampoline4 : MonoBehaviour
{
    public float trampolineForce = 5;
    public Operation4 operation;
    public float change;
    public float knockBack = 5f;
    private Rigidbody2D rb;
    private void Start()
    {
        rb = GetComponentInParent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!ObjectEditor4.editing)
        {
            if (collision.gameObject.CompareTag("Rigidbody") || collision.gameObject.CompareTag("Ball"))
            {
                collision.GetComponent<Rigidbody2D>().velocity = transform.up * trampolineForce;
                rb.velocity += (Vector2)(-transform.up * knockBack);
            }

            if (collision.gameObject.CompareTag("Ball"))
            {
                NumberBall4 ball = collision.GetComponent<NumberBall4>();
                ball.ChangeNum(operation, change);
            }
        }
    }
}
