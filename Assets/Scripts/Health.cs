using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float health;
    public float maxHealth;
    public bool immune = false;
    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;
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
            Destroy(gameObject);
        }
    }

    public void Heal(float heal)
    {
        if (health + heal <= maxHealth)
            health += heal;
    }
}
