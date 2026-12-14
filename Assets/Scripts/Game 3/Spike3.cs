using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spike3 : MonoBehaviour
{
    private int spikeNum;
    private Collider2D[] colliders;
    public float moveSpeed;
    public float rotateSpeed;

    private void Start()
    {
        colliders = GetComponents<Collider2D>();
        Randomize();
    }

    private void Randomize()
    {
        spikeNum = Random.Range(1, transform.childCount + 1);

        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i < spikeNum);
        }

        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = i == spikeNum - 1;
        }
    }

    private void SetSpikeNum(int num)
    {
        spikeNum = num;

        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i < spikeNum);
        }

        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = i == spikeNum - 1;
        }
    }

    private void Update()
    {
        transform.Translate(moveSpeed * Time.deltaTime * Vector3.left);
        transform.GetChild(0).Rotate(new(0, 0, 1f), rotateSpeed);
    }

    public void TakeDamage()
    {
        if (spikeNum > 1)
        {
            transform.Translate(Vector2.right * 2);
            SetSpikeNum(spikeNum - 1);
        }
        else
        {
            FindObjectOfType<Cube3>().CheckSpikes(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Environment"))
        {
            FindObjectOfType<Tree3>().TakeDamage(spikeNum);
            FindObjectOfType<Cube3>().CheckSpikes(gameObject);
            Randomize();
        }
    }
}
