using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 oriPos;

    private void Start()
    {
        oriPos = transform.position;
    }

    public void ResetOriPos(Vector3 OriPos)
    {
        oriPos = OriPos;
    }

    public void Shake(float time, float magnitude)
    {
        StartCoroutine(Shaking(time, magnitude));
    }

    private IEnumerator Shaking(float time, float magnitude)
    {
        float t = 0;

        while (t <= time)
        {
            t += Time.deltaTime;
            transform.position = new(oriPos.x + Random.Range(magnitude, -magnitude)
                , oriPos.y + Random.Range(magnitude, -magnitude), -10);
            yield return null;
        }

        transform.position = oriPos;
    }
}
