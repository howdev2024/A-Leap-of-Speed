using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal4 : MonoBehaviour
{
    public float teleportTime = 0.5f;

    [HideInInspector]
    public Portal4 otherPortal;
    private LineRenderer line;

    private void Start()
    {
        line = GetComponentInChildren<LineRenderer>();
        line.SetPosition(0, transform.position);

        Portal4[] portals = FindObjectsOfType<Portal4>();

        for (int i = 0; i < portals.Length; i++)
        {
            if (portals[i] != this && portals[i].otherPortal == null)
            {
                otherPortal = portals[i];
                otherPortal.otherPortal = this;
            }
        }

        if (otherPortal != null)
        {
            line.SetPosition(1, otherPortal.transform.position);
        }
        else
        {
            line.SetPosition(1, transform.position);
        }
    }

    private void Update()
    {
        line.SetPosition(0, transform.position);

        if (otherPortal != null)
        {
            line.SetPosition(1, otherPortal.transform.position);
        }
        else
        {
            line.SetPosition(1, transform.position);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (otherPortal != null && collision.gameObject.GetComponent<TeleportableObject4>() != null && !ObjectEditor4.editing)
        {
            TeleportableObject4 t = collision.gameObject.GetComponent<TeleportableObject4>();

            if (t.teleportTime <= 0)
            {
                t.teleportTime = teleportTime;
                collision.transform.position = otherPortal.transform.position;
            }
        }
    }
}
