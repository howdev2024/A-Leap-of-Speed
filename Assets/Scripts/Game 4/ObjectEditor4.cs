using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class RigidObject
{
    public Rigidbody2D rb;
    public float oriGravity;
    public Vector2 oriPosition;
    public Quaternion oriRotation;
    public NumberBall4 ball;
    public DraggableObject4 drag;
    public Collider2D col;
    public bool oriTrigger;
    public int spawnableIndex = -1;

    public RigidObject(Rigidbody2D rigidBody)
    {
        rb = rigidBody;
        oriGravity = rigidBody.gravityScale;
        oriPosition = rigidBody.position;
        oriRotation = rigidBody.transform.rotation;

        if (rb.GetComponent<NumberBall4>() != null)
        {
            ball = rb.GetComponent<NumberBall4>();
        }

        if (rb.GetComponent<DraggableObject4>() != null)
        {
            drag = rb.GetComponent<DraggableObject4>();
        }

        if (rb.GetComponent<Collider2D>() != null)
        {
            col = rb.GetComponent<Collider2D>();
            oriTrigger = col.isTrigger;
        }
    }
}

[System.Serializable]
public class SpawnableObject4
{
    public GameObject spawnObj;
    public int spawnCount = 1;
    public Button spawnButton;
    public TextMeshProUGUI numText;
}

public class ObjectEditor4 : MonoBehaviour
{
    public SpawnableObject4[] spawnableObjs;
    private List<RigidObject> rigidObjects;
    public static bool editing;
    public Button startButton;
    public GameObject cheatText;
    public KeyCode[] cheatCode;
    private int cheatIndex;

    public TextMeshProUGUI ballText;
    private int ballNum;
    private int totalBallNum = 2;

    public TextMeshProUGUI timeText;
    private float timer;

    private void Start()
    {
        rigidObjects = new List<RigidObject>();
        Rigidbody2D[] rbs = FindObjectsOfType<Rigidbody2D>();
        editing = true;

        for (int i = 0; i < rbs.Length; i++)
        {
            rigidObjects.Add(new RigidObject(rbs[i]));
            rigidObjects[i].rb.gravityScale = 0;

            if (rigidObjects[i].drag != null)
            {
                rigidObjects[i].drag.canDrag = true;
                rigidObjects[i].drag.objIndex = i;
            }

            rigidObjects[i].col.isTrigger = true;
        }

        startButton.Select();

        for (int i = 0; i < spawnableObjs.Length; i++)
        {
            spawnableObjs[i].numText.text = spawnableObjs[i].spawnCount + " left";
        }

        cheatText.SetActive(false);
        cheatIndex = 0;

        ballNum = 0;
        totalBallNum = FindObjectsOfType<NumberBall4>().Length;

        timer = 0f;
    }

    private void Update()
    {
        if (cheatIndex == cheatCode.Length)
        {
            cheatText.SetActive(true);
        }
        else
        {
            if (Input.GetKeyDown(cheatCode[cheatIndex]))
            {
                cheatIndex++;
            }
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            startButton.Select();
        }

        if (ballText != null)
        {
            ballText.text = "Balls: " + ballNum + " / " + totalBallNum;
        }

        if (timeText != null)
        {
            string s = timer.ToString("F2");
            timeText.text = "Time: " + s + "s";
        }
    }

    private void FixedUpdate()
    {
        if (editing)
        {
            timer = 0;
            ballNum = 0;
        }
        else
        {
            if (ballNum < totalBallNum)
            {
                timer += Time.fixedDeltaTime;
            }
        }
    }

    public void SetEditing()
    {
        editing = !editing;

        if (editing)
        {
            for (int i = 0; i < rigidObjects.Count; i++)
            {
                rigidObjects[i].rb.gravityScale = 0;
                rigidObjects[i].rb.velocity = Vector2.zero;
                rigidObjects[i].rb.transform.rotation = rigidObjects[i].oriRotation;
                rigidObjects[i].rb.angularVelocity = 0;
                rigidObjects[i].rb.position = rigidObjects[i].oriPosition;
                rigidObjects[i].ball?.ResetNum();
                rigidObjects[i].col.isTrigger = true;

                if (rigidObjects[i].drag != null)
                {
                    rigidObjects[i].drag.canDrag = true;
                }
            }
        }
        else
        {
            for (int i = 0; i < rigidObjects.Count; i++)
            {
                rigidObjects[i].rb.gravityScale = rigidObjects[i].oriGravity;

                if (rigidObjects[i].drag != null)
                {
                    rigidObjects[i].drag.canDrag = false;
                }

                rigidObjects[i].col.isTrigger = rigidObjects[i].oriTrigger;
            }
        }
    }

    public void SetObjectData(int i)
    {
        rigidObjects[i].oriPosition = rigidObjects[i].rb.transform.position;
        rigidObjects[i].oriRotation = rigidObjects[i].rb.transform.rotation;
    }

    public void MoveObjectHorizontal(int h)
    {
        if (!editing && !cheatText.activeSelf)
        {
            return;
        }

        if (DraggableObject4.selected == null)
        {
            for (int i = 0; i < rigidObjects.Count; i++)
            {
                if (rigidObjects[i].drag != null)
                {
                    DraggableObject4.selected = rigidObjects[i].drag;
                    break;
                }
            }
        }
        else
        {
            DraggableObject4.selected.MoveObject(new(h, 0));
        }
    }

    public void MoveObjectVertical(int v)
    {
        if (!editing && !cheatText.activeSelf)
        {
            return;
        }

        if (DraggableObject4.selected == null)
        {
            for (int i = 0; i < rigidObjects.Count; i++)
            {
                if (rigidObjects[i].drag != null)
                {
                    DraggableObject4.selected = rigidObjects[i].drag;
                    break;
                }
            }
        }
        else
        {
            DraggableObject4.selected.MoveObject(new(0, v));
        }
    }

    public void RotateObject(float amount)
    {
        if (!editing && !cheatText.activeSelf)
        {
            return;
        }

        if (DraggableObject4.selected == null)
        {
            for (int i = 0; i < rigidObjects.Count; i++)
            {
                if (rigidObjects[i].drag != null)
                {
                    DraggableObject4.selected = rigidObjects[i].drag;
                    break;
                }
            }
        }
        else
        {
            DraggableObject4.selected.RotateObject(amount);
        }
    }

    public void DeleteObject()
    {
        if (!editing && !cheatText.activeSelf)
        {
            return;
        }

        if (DraggableObject4.selected == null)
        {
            for (int i = 0; i < rigidObjects.Count; i++)
            {
                if (rigidObjects[i].drag != null)
                {
                    DraggableObject4.selected = rigidObjects[i].drag;
                    break;
                }
            }
        }
        else
        {
            bool deleted = false;

            for (int i = 0; i < rigidObjects.Count; i++)
            {
                if (rigidObjects[i].drag == DraggableObject4.selected)
                {
                    spawnableObjs[rigidObjects[i].spawnableIndex].spawnCount++;
                    UpdateSpawnNum(rigidObjects[i].spawnableIndex);
                    rigidObjects.RemoveAt(i);
                    Destroy(DraggableObject4.selected.gameObject);
                    deleted = true;
                    i--;
                }
                else
                {
                    if (deleted && rigidObjects[i].drag != null)
                    {
                        rigidObjects[i].drag.objIndex--;
                    }
                }
            }
        }
    }

    public void SpawnObject(int index)
    {
        if (!editing && !cheatText.activeSelf)
        {
            return;
        }

        if (spawnableObjs[index].spawnCount > 0)
        {
            GameObject obj = Instantiate(spawnableObjs[index].spawnObj, Vector2.zero, Quaternion.identity);
            rigidObjects.Add(new RigidObject(obj.GetComponent<Rigidbody2D>()));
            rigidObjects[^1].spawnableIndex = index;
            rigidObjects[^1].rb.gravityScale = 0;

            if (rigidObjects[^1].drag != null)
            {
                rigidObjects[^1].drag.canDrag = true;
                rigidObjects[^1].drag.objIndex = rigidObjects.Count - 1;
            }

            rigidObjects[^1].col.isTrigger = true;

            spawnableObjs[index].spawnCount--;
        }

        UpdateSpawnNum(index);
    }

    public void UpdateSpawnNum(int index)
    {
        spawnableObjs[index].spawnButton.interactable = spawnableObjs[index].spawnCount > 0;
        spawnableObjs[index].numText.text = spawnableObjs[index].spawnCount + " left";
    }

    public void AddBall()
    {
        ballNum++;
    }
}
