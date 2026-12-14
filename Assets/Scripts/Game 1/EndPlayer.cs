using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndPlayer : MonoBehaviour
{
    public float shake = 0;
    private Vector2 oriPos;
    public Sprite[] itemSprites;
    public string[] itemNames;
    public TextMeshProUGUI itemText;
    public Image[] itemImages;

    public GameObject butNo;
    public GameObject butYes;

    private void Start()
    {
        oriPos = transform.position;
        itemText.text = "You destroyed the boss using ";

        if (butNo != null)
        {
            butNo.SetActive(true);
            butYes.SetActive(false);
        }

        for (int i = 0; i < 5; i++)
        {
            int j = PlayerPrefs.GetInt(i.ToString(), -1);

            if (j != -1)
            {
                itemImages[i].sprite = itemSprites[j];

                if (i > 0)
                {
                    itemText.text += ", ";
                }

                itemText.text += itemNames[j];
            }
            else
            {
                if (butNo != null)
                {
                    butNo.SetActive(false);
                    butYes.SetActive(true);
                }
            }
        }

        itemText.text += ".";
    }

    private void Update()
    {
        transform.position = new(oriPos.x + Random.Range(-shake, shake), oriPos.y + Random.Range(-shake, shake));
    }
}
