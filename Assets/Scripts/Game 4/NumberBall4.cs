using System;
using TMPro;
using UnityEngine;

public class NumberBall4 : MonoBehaviour
{
    private Rigidbody2D rb;
    public float num;
    private float oriNum;
    public TextMeshProUGUI numText;
    public float[] textSizes;
    private bool collecting;
    public float suckForce = 15f;
    private Transform pipe;
    private float maxSuckDist = 7.5f;
    private float oriGrav;
    public float avoidanceForce = 10f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        oriGrav = rb.gravityScale;
    }

    private void Start()
    {
        collecting = false;
        oriNum = num;
    }

    private void Update()
    {
        numText.text = num.ToString();
        numText.fontSize = textSizes[Mathf.Min(9, numText.text.Length - 1)];

        if (ObjectEditor4.editing)
        {
            rb.velocity = Vector2.zero;
            
            if (rb.gravityScale > 0)
            {
                rb.gravityScale = 0;
            }
        }
    }
    
    private void FixedUpdate()
    {
        if (collecting)
        {
            Vector2 dir = pipe.position - transform.position;
            float dist = Vector2.Distance(pipe.position, transform.position);
            Vector2 vel = (maxSuckDist - dist) * suckForce * dir.normalized / maxSuckDist;

            if (num != pipe.GetComponent<Pipe4>().goalNum)
            {
                vel = avoidanceForce * -dir.normalized / (dist / maxSuckDist);
                rb.gravityScale = oriGrav;
            }

            rb.velocity = Vector2.Lerp(rb.velocity, vel, Time.fixedDeltaTime * 10f);

            if (dist > maxSuckDist)
            {
                collecting = false;
                rb.gravityScale = oriGrav;
            }
        }
    }
    
    public void ChangeNum(Operation4 operation, float change)
    {
        if (operation == Operation4.Addition)
        {
            num += change;
        }
        else if (operation == Operation4.Multiplication)
        {
            num *= change;
        }
        else if (operation == Operation4.Division)
        {
            num /= change;
        }

        num = (float)Math.Round(num, 2);
    }

    public void CollectBall(Transform target)
    {
        collecting = true;
        rb.gravityScale = 0f;
        pipe = target;
        maxSuckDist = pipe.GetComponent<Pipe4>().maxSuckDist;
    }

    public void FailToSuck()
    {
        collecting = false;
        rb.gravityScale = oriGrav;
        pipe = null;
    }

    public void ResetNum()
    {
        num = oriNum;
        collecting = false;
        rb.velocity = Vector2.zero;
    }
}
