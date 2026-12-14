using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpPad3 : MonoBehaviour
{
    private Animator ani;
    public float jumpForce = 15f;
    public int activateNum = 5;
    private Cube3 c;

    private void Start()
    {
        ani = GetComponent<Animator>();
        ani.SetInteger("activateNum", activateNum);
        c = FindObjectOfType<Cube3>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            c.GetComponent<Rigidbody2D>().velocity = new(c.moveSpeed, jumpForce);
            activateNum--;
            ani.SetTrigger("Activate");
            ani.SetInteger("activateNum", activateNum);

            if (activateNum == 0)
            {
                Destroy(gameObject, 1f);
            }
        }
    }
}
