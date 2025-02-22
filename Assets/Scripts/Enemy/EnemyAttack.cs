using System;
using System.Collections;
using System.Collections.Generic;
using NothingCanGoWrong.Abilities;
using UnityEngine;

public enum AttackType
{
    Ranged,
    Melee
}
public class EnemyAttack : MonoBehaviour
{
    // Start is called before the first frame update
    public AttackType type;
    public float rangeForAttack;
    public float damage;
    public float timeBetweenAttacks;

    private float lastAttackTime;
    private Rigidbody2D playerRb;
    private Effects playerEffect;
    private Rigidbody2D rb;
    
    private NoneDetail nd = new NoneDetail();

    [Serializable]
    public class RangedDetails
    {
        public float bulletSpeed;
        public float bulletRange;
        public float distanceFromBody;
        public GameObject bulletPrefab;
    }
    public RangedDetails rangedDetails;
    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerRb = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>();
        playerEffect = GameObject.FindGameObjectWithTag("Player").GetComponent<Effects>();
        lastAttackTime=Time.time;
        nd.Range=rangedDetails.bulletRange;
        nd.Speed=rangedDetails.bulletSpeed;
        nd.Damage=damage;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - lastAttackTime > timeBetweenAttacks && (playerRb.position - rb.position).magnitude <= rangeForAttack)
        {
            lastAttackTime=Time.time;
            if (type == AttackType.Melee)
            {
                playerEffect.ApplyDamage(damage);
            }
            else
            {
                var direction = (playerRb.position - rb.position).normalized;
                var bulletInstance=Instantiate(rangedDetails.bulletPrefab, rb.position + direction * rangedDetails.distanceFromBody, Quaternion.identity);
                bulletInstance.GetComponent<Bullet>().SetupBulletEnemy(direction, nd);
            }
        }

        if((playerRb.position - rb.position).magnitude <= rangeForAttack)
        {
            animator.SetBool("Attacking", true);
            if (rb.position.x-playerRb.position.x > 0)
            {
                rb.transform.localScale = new Vector3(1, 1, 1);
            }
            else if (rb.velocity.x-playerRb.position.x < 0)
            {
                rb.transform.localScale = new Vector3(-1, 1, 1);
            }
        }
        else
        {
            animator.SetBool("Attacking", false);
            if (rb.position.x-playerRb.position.x > 0)
            {
                rb.transform.localScale = new Vector3(1, 1, 1);
            }
            else if (rb.velocity.x-playerRb.position.x < 0)
            {
                rb.transform.localScale = new Vector3(-1, 1, 1);
            }
        }
    }
}
