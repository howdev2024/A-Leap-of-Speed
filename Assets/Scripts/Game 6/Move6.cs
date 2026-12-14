using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move6 : MonoBehaviour
{
    public float spd;
    public Vector2 direction;

    private void FixedUpdate()
    {
        transform.Translate(Time.fixedDeltaTime * spd * direction);
    }
}
