using UnityEngine;


public class Stats : MonoBehaviour
{
    public float health;
    public float maxHealth;
    public float xp=0;
    public bool immune = false;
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
        if(health + heal <= maxHealth)
            health += heal;
    }
}
