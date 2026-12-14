using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie2 : MonoBehaviour
{
    public Vector2[] escape;
    public float moveSpeed;
    private Wonder2 wonder;

    private void Start()
    {
        wonder = GetComponent<Wonder2>();
    }

    public void Escape()
    {
        wonder.ResetWonder();
        wonder.targets = escape;
        wonder.stayTime = 0;
        wonder.moveSpeed = moveSpeed;
    }
}
