using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effects : MonoBehaviour
{
    PlayerMovement playerMovement;
    private EnemyMovement enemyMovement;
    Stats stats;
    void Start()
    {
        if (CompareTag("Player"))
        {
            playerMovement = GetComponent<PlayerMovement>();
        }
        else if (CompareTag("Enemies"))
        {
            enemyMovement = GetComponent<EnemyMovement>();
        }
        else
        {
            Debug.LogError("No player or enemies found");
        }
        stats = GetComponent<Stats>();
    }
    // Start is called before the first frame update
    public void ApplySpeed(float multiplier,float duration)
    {
        StartCoroutine(SpeedCoroutine(playerMovement.maxSpeed * multiplier, duration));
    }

    private IEnumerator SpeedCoroutine(float speed, float duration)
    {
        if (CompareTag("Player"))
        {
            float oldSpeed = playerMovement.maxSpeed;
            playerMovement.maxSpeed = speed;
            yield return new WaitForSeconds(duration);
            playerMovement.maxSpeed = oldSpeed;
        }else if (CompareTag("Enemies"))
        {
            float oldSpeed = enemyMovement.speed;
            enemyMovement.speed = speed;
            yield return new WaitForSeconds(duration);
            enemyMovement.speed = oldSpeed;
        }
    }
    
    public void ApplyImmune(float duration)
    {
        StartCoroutine(ImmuneCoroutine(duration));
    }

    private IEnumerator ImmuneCoroutine(float duration)
    {
        stats.immune = true;
        yield return new WaitForSeconds(duration);
        stats.immune = false;
    }

    public void ApplyPoison(float damage, int ticks, float duration)
    {
        float waitTime = duration / ticks;
        for (int i = 0; i < ticks; i++)
        {
                StartCoroutine(DamageCoroutine(damage,waitTime));
        }
    }

    private IEnumerator DamageCoroutine(float damage, float duration)
    {
        stats.Damage(damage);
        yield return new WaitForSeconds(duration);
    }

    public void ApplyHeal(float heal, int ticks, float duration)
    {
        float waitTime = duration / ticks;
        for (int i = 0; i < ticks; i++)
        {
            StartCoroutine(DamageCoroutine(heal, waitTime));
        }
    }

    private IEnumerator HealCoroutine(float heal, float duration)
    {
        stats.Heal(heal);
        yield return new WaitForSeconds(duration);
    }

    public void ApplyDamage(float damage)
    {
        stats.Damage(damage);
    }
}
