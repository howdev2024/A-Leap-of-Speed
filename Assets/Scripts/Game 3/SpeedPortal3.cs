using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedPortal3 : MonoBehaviour
{
    public float speed;
    public int activateNum;
    private Cube3 c;
    private Animator ani;

    private void Start()
    {
        ani = GetComponent<Animator>();
        ani.SetInteger("activateNum", activateNum);
        c = FindObjectOfType<Cube3>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && c.moveSpeed < speed)
        {
            c.moveSpeed = speed;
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
