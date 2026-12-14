using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportableObject4 : MonoBehaviour
{
    [HideInInspector]
    public float teleportTime;

    private void Update()
    {
        if (teleportTime > 0)
        {
            teleportTime -= Time.deltaTime;
        }
    }
}
