using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class Item
{
    public string name;
    public Sprite sprite;
    public int index;
    public int QTENum;
    public float QTESpd;
    public float QTEGap;
    public float QTEDelay;
}

public class ItemManager : MonoBehaviour
{
    public List<Item> allItems;
    private List<Item> itemOptions;
    private Player player;
    public Image[] itemOptionImages;
    public static ItemManager instance;

    private void Start()
    {
        itemOptions = new List<Item>();
        List<Item> temp = new List<Item>();

        for (int i = 0; i < allItems.Count; i++)
        {
            temp.Add(allItems[i]);
        }

        for (int i = 0; i < 3; i++)
        {
            Item item = temp[Random.Range(0, temp.Count)];
            temp.Remove(item);
            itemOptions.Add(item);
            itemOptionImages[i].sprite = item.sprite;
        }

        player = FindObjectOfType<Player>();
        player.items = new List<Item>();

        for (int i = 0; i < allItems.Count; i++)
        {
            int j = PlayerPrefs.GetInt(i.ToString(), -1);

            if (j >= 0)
            {
                player.items.Add(allItems[j]);
            }
        }
    }

    public void ChooseItem(int index)
    {
        player.items.Add(itemOptions[index]);
    }
}
