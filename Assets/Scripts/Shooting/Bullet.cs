using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using NothingCanGoWrong.Abilities;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class Bullet : MonoBehaviour
{
    public Effect effect;

    public Upgrades upgrade;
    public EffectDetails effectDetails;
    public Vector2 movement;
    public CharacterController player;
    private Rigidbody body;
    public GameObject explosion;
    
    public bool isRing;

    public float angle;

    private int nrHit = 0;
    // Start is called before the first frame update
    void Start()
    {
        body = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isRing)
        {
            angle+=upgrade.Ring.Speed*Time.deltaTime;
            if(angle>2*Mathf.PI)angle=angle-2*Mathf.PI;
            var targetLocation=new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * upgrade.Ring.Radius + new Vector2(player.transform.position.x,player.transform.position.y);
            movement=targetLocation;
            body.MovePosition(movement);
        }
        else
        {
            movement = movement.normalized * effectDetails.None.Speed * Time.deltaTime;
            body.MovePosition(body.position + new Vector3(movement.x, movement.y, 0));
        }

        if ((transform.position - player.transform.position).magnitude > effectDetails.None.Range)
        {
            Destroy(gameObject);
        }
    }

    public void SetupBullet(CharacterController player,Vector2 movement, Effect effect, Upgrades upgrade, EffectDetails effectDetails, GameObject explosion, bool isRing)
    {
        this.effect = effect;
        this.movement = movement;
        this.upgrade = upgrade;
        this.effectDetails = effectDetails;
        this.isRing = isRing;
        this.player=player;
        this.explosion = explosion;
    }

    public float GetDamage()
    {
        if (!upgrade.RandomDamage.Enable)
        {
            return effectDetails.None.Damage;
        }
        else
        {
            return Random.Range(upgrade.RandomDamage.MinDamage, upgrade.RandomDamage.MaxDamage);
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (upgrade.Explosion.Enable == false)
        {
            if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Enemies"))
            {
                nrHit++;
                var effectManager = other.gameObject.GetComponent<Effects>();
                switch (effect)
                {
                    case Effect.NONE: effectManager.ApplyDamage(GetDamage()); break;
                    case Effect.HEAL:
                        effectManager.ApplyHeal(effectDetails.Heal.HealPerTick, effectDetails.Heal.nrTicks,
                            effectDetails.Heal.EffectDuration); break;
                    case Effect.SPEED:
                        effectManager.ApplySpeed(effectDetails.Speed.multiplier,
                            effectDetails.Speed.EffectDuration); break;
                    case Effect.FREEZE:
                        effectManager.ApplySpeed(1 / effectDetails.Freeze.multiplier,
                            effectDetails.Freeze.EffectDuration); break;
                    case Effect.POISON:
                        effectManager.ApplyPoison(effectDetails.Poison.DamagePerTick, effectDetails.Poison.nrTicks,
                            effectDetails.Poison.EffectDuration); break;
                    case Effect.IMMUNITY: effectManager.ApplyImmune(effectDetails.Immunity.EffectDuration); break;
                }



                if (!upgrade.Penetration.Enable || nrHit > 1)
                {
                    if (isRing)
                    {
                        player.GetComponent<PlayerShooter>().hasRing = false;
                    }

                    Destroy(this.gameObject);
                }
                else
                {
                    var randomAngle = Random.Range(0, Mathf.PI * 2);
                    movement = new Vector2(Mathf.Sin(randomAngle), Mathf.Cos(randomAngle));
                }
            }
            else
            {
                Destroy(gameObject);
            }
        }
        else
        {
            foreach (var collider in Physics.OverlapSphere(transform.position, upgrade.Explosion.Radius))
            {
                if (collider.gameObject.CompareTag("Player") || collider.gameObject.CompareTag("Enemies"))
                {
                    nrHit++;
                    var effectManager = collider.gameObject.GetComponent<Effects>();
                    switch (effect)
                    {
                        case Effect.NONE: effectManager.ApplyDamage(GetDamage()); break;
                        case Effect.HEAL:
                            effectManager.ApplyHeal(effectDetails.Heal.HealPerTick, effectDetails.Heal.nrTicks,
                                effectDetails.Heal.EffectDuration); break;
                        case Effect.SPEED:
                            effectManager.ApplySpeed(effectDetails.Speed.multiplier,
                                effectDetails.Speed.EffectDuration); break;
                        case Effect.FREEZE:
                            effectManager.ApplySpeed(1 / effectDetails.Freeze.multiplier,
                                effectDetails.Freeze.EffectDuration); break;
                        case Effect.POISON:
                            effectManager.ApplyPoison(effectDetails.Poison.DamagePerTick, effectDetails.Poison.nrTicks,
                                effectDetails.Poison.EffectDuration); break;
                        case Effect.IMMUNITY: effectManager.ApplyImmune(effectDetails.Immunity.EffectDuration); break;
                    }
                }
            }

            Destroy(Instantiate(explosion, transform.position, Quaternion.identity),1);
            Destroy(gameObject);
        }
    }
}
