using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Handle2 : MonoBehaviour
{
    [Header("Turn")]
    public GameObject turnButton;
    private bool canTurn;
    public float requiredTurnTime = 10f;
    private float currTurnTime;
    [HideInInspector]
    public float turnTimer;
    private Animator ani;

    [Header("Gate")]
    public Transform gate;
    private Vector2 oriPos;
    public Vector2 targetPos;

    private void Start()
    {
        ani = GetComponent<Animator>();
        oriPos = gate.position;
        currTurnTime = 0;
    }

    private void Update()
    {
        if (turnTimer > 0)
        {
            turnTimer -= Time.deltaTime;

            if (currTurnTime < requiredTurnTime)
            {
                currTurnTime += Time.deltaTime;

                if (currTurnTime > requiredTurnTime)
                {
                    FindObjectOfType<Player2>().Win();
                }
            }
        }

        ani.SetBool("Turning", turnTimer > 0);
        gate.transform.position = Vector2.Lerp(oriPos, targetPos, currTurnTime / requiredTurnTime);

        if (turnButton != null)
        {
            turnButton.SetActive(canTurn);
        }
    }

    public void Turn()
    {
        turnTimer = 0.5f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            canTurn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            canTurn = false;
        }
    }
}
