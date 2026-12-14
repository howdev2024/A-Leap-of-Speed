using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteTrails6 : MonoBehaviour
{
    public SpriteRenderer target;
    private Transform[] trails;
    public float delay = 0.5f;
    private float timer;
    private int index;

    private void Start()
    {
        trails = new Transform[transform.childCount];

        for (int i = 0; i < trails.Length; i++)
        {
            trails[i] = transform.GetChild(i);
        }

        timer = 0;
        index = 0;
    }

    private void Update()
    {
        for (int i = 0;i < trails.Length;i++)
        {
            trails[i].GetComponent<Move6>().spd = Chunk6.speed;
        }

        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            trails[index].GetComponent<SpriteRenderer>().sprite = target.sprite;
            trails[index].position = target.transform.position;
            index = (index + 1) % trails.Length;
            timer = delay / Chunk6.speed;
        }
    }
}
