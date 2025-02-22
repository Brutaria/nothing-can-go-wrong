using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public Animator animator;
    public float health;
    public float maxHealth;
    public bool immune = false;
    private LevelManager levelManager;
    private Stats playerStats;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        levelManager = GameObject.Find("GameManager").GetComponent<LevelManager>();
        health = maxHealth;
        playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<Stats>(); 
    }
    public void Damage(float damage)
    {
        if (immune)
        {
            return;
        }
        animator.SetTrigger("damage");
        health -= damage;
        if (CompareTag("Player")){
            playerStats.UpdateHealthBar(health);
        }
        if (health <= 0)
        {
            if (CompareTag("Enemies"))
            {
                playerStats.xp+= 20 * levelManager.xpRatio;
                playerStats.UpdateXpBar();
                playerStats.kills++;
                playerStats.UpdateKills();

                ///Luck based coin drop

                int randomValue = Random.Range(1, 11);
                if(randomValue>=10-levelManager.LuckRatio){
                    ///THIS IS RETARDED, PUT THE COIN PREFAB ON THE LEVELMANAGER SCRIPT (mi-e somn)
                    Instantiate( GameObject.Find("Coin") , gameObject.GetComponent<Transform>().position, Quaternion.identity);
                    playerStats.UpdateCoins();
                }
                Destroy(gameObject);
            }
            if (CompareTag("Player")){
                Debug.Log("You died!");
            }
        }
    }

    public void Heal(float heal)
    {
        if (health + heal <= maxHealth)
            health += heal;
    }
}
