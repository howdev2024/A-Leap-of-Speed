using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tree3 : MonoBehaviour
{
    public Image healthBar;
    public TextMeshProUGUI healthText;
    public float health;
    private float startHealth;

    private void Start()
    {
        startHealth = health;
    }

    private void Update()
    {
        if (healthBar != null)
        {
            healthBar.fillAmount = health / startHealth;
        }

        if (healthText != null)
        {
            healthText.text = health + " / " + startHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            FindObjectOfType<SceneFader>().Restart();
        }
    }

    public void Heal()
    {
        health = Mathf.Min(health + 1, startHealth);
    }
}
