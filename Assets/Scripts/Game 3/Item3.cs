using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Item3 : MonoBehaviour
{
    public GameObject item;
    public int cost;
    public TextMeshProUGUI costText;
    public Button butt;
    public Vector2 spawnPoint;
    private Cube3 c;
    public GameObject dragText;
    private Draggable2D currItem;

    private void Start()
    {
        c = FindObjectOfType<Cube3>();
    }

    private void Update()
    {
        if (costText != null)
        {
            costText.text = cost.ToString();
        }

        butt.interactable = c.orbNum >= cost;

        if (dragText != null && dragText.activeSelf)
        {
            if (currItem != null && currItem.isDragging)
            {
                dragText.SetActive(false);
            }
        }
    }

    public void SpawnItem()
    {
        c.orbNum -= cost;
        GameObject g = Instantiate(item, spawnPoint, Quaternion.identity);
        currItem = g.GetComponent<Draggable2D>();

        if (dragText != null)
        {
            dragText.GetComponent<TextMeshProUGUI>().color = new(1, 1, 1, 1);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(spawnPoint, 0.5f);
    }
}
