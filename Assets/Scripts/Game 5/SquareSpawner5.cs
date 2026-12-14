using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class SquareSpawner5 : MonoBehaviour
{
    public Sprite[] sprites;
    private GameObject[] squares;
    public float startSpawnDelay = 0f;
    public float spawnDelay = 0.05f;
    private float spawnTimer;
    private bool spawning;
    public float grav = 5;
    public int spawnerNum = 1;
    public int squareNum;
    public TextMeshProUGUI squareText;

    private void Start()
    {
        squares = new GameObject[sprites.Length];
        squareNum = squares.Length * spawnerNum;

        if (squareText != null)
        {
            squareText.text = squareNum + " Howard pieces left";
        }

        for (int i = 0; i < sprites.Length; i++)
        {
            squares[i] = transform.GetChild(i).gameObject;
            squares[i].SetActive(false);
            squares[i].GetComponent<Rigidbody2D>().gravityScale = 0;
            squares[i].GetComponent<SpriteRenderer>().sprite = sprites[i];
        }

        Invoke(nameof(StartSpawning), startSpawnDelay);
    }

    private void StartSpawning()
    {
        spawning = true;
    }

    private void Update()
    {
        if (spawning)
        {
            if (spawnTimer > 0)
            {
                spawnTimer -= Time.deltaTime;
            }
            else
            {
                for (int i = 0; i < squares.Length; i++)
                {
                    if (!squares[i].activeSelf)
                    {
                        squares[i].SetActive(true);
                        spawnTimer = spawnDelay;
                        break;
                    }
                }

                if (spawnTimer <= 0)
                {
                    spawning = false;
                }
            }
        }
        else
        {
            if (spawnTimer <= 0)
            {
                for (int i = 0; i < squares.Length; i++)
                {
                    squares[i].GetComponent<Rigidbody2D>().gravityScale = grav;
                    spawnTimer = spawnDelay;
                }
            }
        }
    }

    public void DestroySquares()
    {
        squareNum--;

        if (squareText != null)
        {
            squareText.text = squareNum + " Howard pieces left";
        }
    }
}
