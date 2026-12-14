using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealObject3 : MonoBehaviour
{
    private void Start()
    {
        FindObjectOfType<Tree3>().Heal();
        Destroy(gameObject, 1f);
    }
}
