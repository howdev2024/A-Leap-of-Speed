using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vignette : MonoBehaviour
{
    private float targetScale;
    private float oriScale;

    private void Start()
    {
        targetScale = transform.localScale.x;
        oriScale = transform.localScale.x;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, Time.deltaTime * 3);
    }

    public void MultTargetScale(float mult)
    {
        targetScale *= mult;
    }

    public void ReturnToOriScale()
    {
        targetScale = oriScale;
    }
}
