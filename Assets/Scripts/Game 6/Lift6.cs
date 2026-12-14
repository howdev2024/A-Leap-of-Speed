using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lift6 : MonoBehaviour
{
    public Vector2 criticalStrip; // Ha math reference
    public float yOffset = 0.5f;

    private void FixedUpdate()
    {
        if (transform.position.x > criticalStrip.x && transform.position.x < criticalStrip.y)
        {
            Transform p = FindObjectOfType<Player6>().transform;
            p.position = new(p.position.x, Mathf.Clamp(p.position.y, transform.position.y + yOffset, 100));
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new(criticalStrip.x, -100), new(criticalStrip.x, 100));
        Gizmos.DrawLine(new(criticalStrip.y, -100), new(criticalStrip.y, 100));
    }
}
