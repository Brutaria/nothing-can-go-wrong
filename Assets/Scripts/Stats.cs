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

    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    public void Damage(float damage)
    {
        health -= damage;
    }

    public void Heal(float heal)
    {
        health += heal;
    }
}
