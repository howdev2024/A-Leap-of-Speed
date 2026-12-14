using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeSpawner3 : MonoBehaviour
{
    public Vector2 spawnPoint;
    private Transform[] spikes;
    public int spawnNum = 5;
    public float spawnRate = 1f;
    public float spikeSpeed = 7.5f;

    private void Start()
    {
        spikes = new Transform[transform.childCount];

        for (int i = 0; i < spikes.Length; i++)
        {
            spikes[i] = transform.GetChild(i);
            spikes[i].gameObject.SetActive(false);
        }
    }

    public void SetSpawnNum(int num)
    {
        spawnNum = num;
        StartCoroutine(Spawning());
    }

    IEnumerator Spawning()
    {
        for (int i = 0; i < spawnNum; i++)
        {
            GameObject spike = null;

            for (int j = 0; j < spikes.Length; j++)
            {
                if (!spikes[j].gameObject.activeSelf)
                {
                    spike = spikes[j].gameObject;
                    break;
                }
            }

            if (spike != null)
            {
                spike.transform.position = spawnPoint;
                spike.GetComponent<Spike3>().moveSpeed = spikeSpeed;
                spike.SetActive(true);
                yield return new WaitForSeconds(spawnRate);
            }
            else
            {
                i--;
                yield return null;
            }
        }

        spawnNum = 0;
    }

    public void SetSpawnRate(float rate)
    {
        spawnRate = rate;
    }

    public void SetSpikeSpeed(float spd)
    {
        spikeSpeed = spd;
    }

    public bool SpikesCleared()
    {
        for (int i = 0; i < spikes.Length; i++)
        {
            if (spikes[i].gameObject.activeSelf)
            {
                return false;
            }
        }

        return spawnNum <= 0;
    }
}
