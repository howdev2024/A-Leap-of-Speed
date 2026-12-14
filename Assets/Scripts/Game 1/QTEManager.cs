using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QTEManager : MonoBehaviour
{
    public QTERing[] rings;
    private int requiredQTE;
    [HideInInspector]
    public QTERing currRing;
    private bool spawning;

    private void Start()
    {
        currRing = null;
        spawning = false;
    }

    private void Update()
    {
        if (currRing != null)
        {
            if (Input.GetKeyDown(KeyCode.Space) || currRing.value > 1)
            {
                currRing.Activate();
            }
        }
    }

    public void SpawnQTE(Item item)
    {
        StartCoroutine(SpawningQTE(item));
    }

    private IEnumerator SpawningQTE(Item item)
    {
        requiredQTE = item.QTENum;
        spawning = true;

        for (int i = 0; i < item.QTENum; i++)
        {
            if (currRing == null)
            {
                currRing = rings[i];
            }

            rings[i].Enable(item.QTESpd, item.QTEGap);
            spawning = i < item.QTENum - 1;
            yield return new WaitForSeconds(item.QTEDelay);
        }
    }

    public void ActivateQTE(bool success)
    {
        if (success)
        {
            requiredQTE--;
        }

        if (requiredQTE <= 0)
        {
            FindObjectOfType<Player>().StartAttack();
            currRing = null;
        }
        else
        {
            for (int i = 0; i < rings.Length; i++)
            {
                if (rings[i].filling)
                {
                    currRing = rings[i];
                    return;
                }
            }

            currRing = null;

            if (!spawning)
            {
                FindObjectOfType<Player>().BossTurn();
            }
        }
    }
}
