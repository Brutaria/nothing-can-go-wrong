using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Health : MonoBehaviour
{
    public Animator animator;
    public float health;
    public float maxHealth;
    public bool immune = false;
    private LevelManager levelManager;
    private Stats playerStats;
    private AudioSource AS;
    public AudioClip AC;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        levelManager = GameObject.Find("GameManager").GetComponent<LevelManager>();
        health = maxHealth;
        playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<Stats>();
        AS = GameObject.Find("player").GetComponents<AudioSource>()[1];
    }
    public void Damage(float damage)
    {
        if (immune)
        {
            return;
        }
        AS.clip = AC;
        AS.Play();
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
                if(randomValue>=10){
                    Instantiate( levelManager.CoinPrefab , gameObject.GetComponent<Transform>().position, Quaternion.identity);
                }
                Destroy(gameObject);
            }
            if (CompareTag("Player")){
                GameObject.Find("GameManager").GetComponent<DeathManger>().Die(playerStats.coins, playerStats.kills, Mathf.FloorToInt(Time.time/60),Mathf.FloorToInt(Time.time%60));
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
