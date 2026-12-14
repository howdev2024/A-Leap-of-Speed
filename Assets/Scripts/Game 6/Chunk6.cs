using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chunk6 : MonoBehaviour
{
    public float startSpeed = 10f;
    public static float speed = 10f;
    public float minX = -20f;
    public float maxX = 20f;
    public Transform[] grounds;
    public int columnCount = 40;
    public int minHeight = -3;
    public int maxHeight = 3;
    public int minHeightDiff = 1;
    public Dictionary<int, int> columnHeights;
    Camera cam;

    private void Start()
    {
        grounds = new Transform[transform.childCount];

        for (int i = 0; i < grounds.Length; i++)
        {
            grounds[i] = transform.GetChild(i);
        }

        RandomizeColumnHeights();
        cam = FindObjectOfType<Camera>();
        speed = startSpeed;
    }

    private void FixedUpdate()
    {
        transform.Translate(speed * Time.fixedDeltaTime * Vector2.left);

        if (transform.position.x < minX)
        {
            transform.position = new(maxX, transform.position.y);
            RandomizeColumnHeights();
        }

        if (speed < startSpeed)
        {
            speed += Time.fixedDeltaTime * (startSpeed - speed);
        }

        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, (-117f / speed) + 22f, Time.fixedDeltaTime);
    }

    void RandomizeColumnHeights()
    {
        columnHeights = new Dictionary<int, int>();
        int previous = 0;

        for (int i = 0; i < columnCount; i++)
        {
            int h = Mathf.Clamp(Random.Range(-minHeightDiff, minHeightDiff + 1) + previous, minHeight, maxHeight);
            previous = h;
            columnHeights.Add(i, h);
        }

        int rowCount = grounds.Length / columnCount;

        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < columnCount; j++)
            {
                int groundIndex = i * columnCount + j;
                grounds[groundIndex].localPosition = new(grounds[groundIndex].localPosition.x, columnHeights[j] - i);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new(minX, transform.position.y), new(maxX, transform.position.y));
    }

    public void Flatten()
    {
        minHeight = 0;
        maxHeight = 0;
        minHeightDiff = 0;
    }
}
