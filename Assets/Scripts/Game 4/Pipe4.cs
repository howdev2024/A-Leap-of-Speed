using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Pipe4 : MonoBehaviour 
{
    public float goalNum;
    public float maxSuckDist = 15f;
    public TextMeshProUGUI goalText;

    private void Start()
    {
        goalNum = Random.Range(-20, 21);
        goalText.text = goalNum.ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            collision.GetComponent<NumberBall4>().CollectBall(transform);
            /*
            if (collision.GetComponent<NumberBall4>().num == goalNum)
            {
                collision.GetComponent<NumberBall4>().CollectBall(transform);
            }
            else
            {
                collision.GetComponent<NumberBall4>().AvoidPipe(transform);
            }*/
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            collision.GetComponent<NumberBall4>().FailToSuck();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maxSuckDist);
    }
}
