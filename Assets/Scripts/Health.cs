using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float health;
    public float maxHealth;
    public bool immune = false;
    private Stats playerStats;
    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;
        if (CompareTag("Enemies"))
        {
            playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<Stats>(); 
        }
    }
    public void Damage(float damage)
    {
        if (immune)
        {
            return;
        }

        health -= damage;
        if (health <= 0)
        {
            if (CompareTag("Enemies"))
            {
                playerStats.kills++;
                playerStats.UpdateKills();
            }
            Destroy(gameObject);
        }
    }

    public void Heal(float heal)
    {
        if (health + heal <= maxHealth)
            health += heal;
    }
}
