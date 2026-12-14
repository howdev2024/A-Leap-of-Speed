using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Slingshot5 : MonoBehaviour
{
    public float triggerDistance = 0.5f;
    public LineRenderer topLine;
    public LineRenderer bottomLine;
    private Camera cam;
    public float shootDistance = 5f;

    private Transform currBird;
    public Transform birds;
    public float launchForce = 20f;
    private float birdGrav;
    public TextMeshProUGUI birdText;
    private bool hasBird;
    public Bird5 lastBird;

    private Transform[] circles;

    public int currLevel = 1;
    public SquareSpawner5 mainSpawner;

    private void Start()
    {
        topLine.SetPosition(1, transform.position);
        bottomLine.SetPosition(1, transform.position);
        cam = FindObjectOfType<Camera>();
        StartCoroutine(GetBird());
        birdText.text = birds.childCount + " birds left";
        Transform circleParent = transform.GetChild(0);
        circles = new Transform[circleParent.childCount];

        for (int i = 0; i < circles.Length; i++)
        {
            circles[i] = circleParent.GetChild(i);
            circles[i].localScale = Vector3.one * 4f / (i + 5);
            circles[i].gameObject.SetActive(false);
        }

        InvokeRepeating(nameof(CheckSquares), 0f, 5f);
    }

    private void CheckSquares()
    {
        if (mainSpawner.squareNum <= 0)
        {
            FindObjectOfType<SceneFader>().FadeTo("5Level" + (currLevel + 1));
        }
    }

    IEnumerator GetBird()
    {
        birdText.text = birds.childCount + " birds left";

        if (birds.childCount == 0)
        {
            lastBird = currBird.GetComponent<Bird5>();
            currBird = null;
            yield return new WaitForSeconds(15f);
            FindObjectOfType<SceneFader>().Restart();
        }
        else
        {
            yield return new WaitForSeconds(3f);
            hasBird = true;
            currBird = birds.GetChild(0);
            currBird.position = transform.position;
            currBird.GetComponent<Collider2D>().enabled = false;
            birdGrav = currBird.GetComponent<Rigidbody2D>().gravityScale;
            currBird.GetComponent<Rigidbody2D>().gravityScale = 0;
            currBird.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }
    }

    private void Update()
    {
        Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        float d = Vector2.Distance(mousePos, (Vector2)transform.position);

        if (currBird != null)
        {
            if (Input.GetMouseButton(0) && hasBird)
            {
                currBird.position = topLine.GetPosition(1);

                if (d < triggerDistance)
                {
                    topLine.SetPosition(1, transform.position);
                    bottomLine.SetPosition(1, transform.position);
                }
                else if (d < shootDistance)
                {
                    topLine.SetPosition(1, mousePos);
                    bottomLine.SetPosition(1, mousePos);
                    Vector2 Vi = (transform.position - currBird.position) * launchForce;

                    for (int i = 0; i < circles.Length; i++)
                    {
                        circles[i].gameObject.SetActive(true);
                        circles[i].position = CirclePos(Vi, (i + 1) * 0.05f);
                    }
                }
                else
                {
                    Vector2 pos = (Vector2)transform.position + shootDistance * (mousePos - (Vector2)transform.position).normalized;
                    topLine.SetPosition(1, pos);
                    bottomLine.SetPosition(1, pos);
                    Vector2 Vi = (transform.position - currBird.position) * launchForce;

                    for (int i = 0; i < circles.Length; i++)
                    {
                        circles[i].gameObject.SetActive(true);
                        circles[i].position = CirclePos(Vi, (i + 1) * 0.05f);
                    }
                }
            }

            if (Input.GetMouseButtonDown(0) && !hasBird)
            {
                currBird.GetComponent<Bird5>().Ability();
            }

            if (Input.GetMouseButtonUp(0) && hasBird)
            {
                topLine.SetPosition(1, transform.position);
                bottomLine.SetPosition(1, transform.position);
                currBird.GetComponent<Rigidbody2D>().velocity = (transform.position - currBird.position) * launchForce;
                currBird.GetComponent<Rigidbody2D>().gravityScale = birdGrav;
                currBird.GetComponent<Collider2D>().enabled = true;
                currBird.parent = null;
                hasBird = false;

                for (int i = 0; i < circles.Length; i++)
                {
                    circles[i].gameObject.SetActive(false);
                }

                StartCoroutine(GetBird());
            }
        }
        else
        {
            if (lastBird != null)
            {
                if (Input.GetMouseButtonDown(0) && !hasBird)
                {
                    lastBird.Ability();
                }
            }
        }
    }

    public Vector2 CirclePos(Vector2 Vi, float t)
    {
        float x = Vi.x * t;
        float Vfy = Vi.y - birdGrav * 13f * t;
        float y = 0.5f * (Vi.y + Vfy) * t;
        return new Vector2(transform.position.x + x, transform.position.y + y);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, triggerDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, shootDistance);
    }
}
