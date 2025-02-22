using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effects : MonoBehaviour
{
    private Animator animator;
    PlayerMovement playerMovement;
    private EnemyMovement enemyMovement;
    Health health;
    void Start()
    {
        animator = GetComponent<Animator>();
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
        health = GetComponent<Health>();
    }

    float GetSpeed()
    {
        if (CompareTag("Player"))
        {
            return playerMovement.maxSpeed;
        }
        else if (CompareTag("Enemies"))
        {
            return enemyMovement.speed;
        }
        else
        {
            throw new System.Exception("No player or enemies found");
        }
    }

    void SetSpeed(float speed)
    {
        if (CompareTag("Player"))
        {
            playerMovement.maxSpeed = speed;
        }else if (CompareTag("Enemies"))
        {
            enemyMovement.speed = speed;
        }
        else
        {
            throw new System.Exception("No player or enemies found");
        }
    }

    // Start is called before the first frame update
    public void ApplySpeed(float multiplier,float duration)
    {
        if (multiplier < 1)
            animator.SetTrigger("freeze");
        StartCoroutine(SpeedCoroutine(multiplier, duration));
    }

    private IEnumerator SpeedCoroutine(float multiplier, float duration)
    {
        SetSpeed(GetSpeed()*multiplier);
        yield return new WaitForSeconds(duration);
        SetSpeed(GetSpeed()/multiplier);
    }
    
    public void ApplyImmune(float duration)
    {
        StartCoroutine(ImmuneCoroutine(duration));
    }

    private IEnumerator ImmuneCoroutine(float duration)
    {
        animator.SetTrigger("immunity");
        health.immune = true;
        yield return new WaitForSeconds(duration);
        health.immune = false;
    }

    public void ApplyPoison(float damage, int ticks, float duration)
    {
        float waitTime = duration / ticks;
        StartCoroutine(DamageCoroutine(damage,ticks,waitTime));
    }

    private IEnumerator DamageCoroutine(float damage,int ticks, float waitTime)
    {
        for (int i = 0; i < ticks; i++)
        {
            animator.SetTrigger("dot");
            health.Damage(damage);
            yield return new WaitForSeconds(waitTime);
        }
    }

    public void ApplyHeal(float heal, int ticks, float duration)
    {
        float waitTime = duration / ticks;
        StartCoroutine(HealCoroutine(heal, ticks, waitTime));
    }

    private IEnumerator HealCoroutine(float heal,int ticks,float waitTime)
    {
        for (int i = 0; i < ticks; i++)
        {
            animator.SetTrigger("heal");
            health.Heal(heal);
            yield return new WaitForSeconds(waitTime);
        }
    }

    public void ApplyDamage(float damage)
    {
        health.Damage(damage);
    }
}
