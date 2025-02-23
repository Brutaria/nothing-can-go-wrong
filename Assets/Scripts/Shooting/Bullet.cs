using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using NothingCanGoWrong.Abilities;
using UnityEngine.Assertions.Must;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public enum Allegiance
{
    Player,
    Enemies
}
public class Bullet : MonoBehaviour
{
    //Bullet Details
    private Effect effect;
    private EffectDetails effectDetails;
    private Vector2 movement;
    private Vector2 origin;
    private Rigidbody2D body;
    private bool isRing;
    private float angle;
    private Allegiance allegiance;
    
    //Player Details
    private Upgrades upgrade=new Upgrades();
    private Rigidbody2D playerRb;
    
    private GameObject explosion;
    private bool isSetup=false;

    private int nrHit = 0;
    // Start is called before the first frame update
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        origin = body.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isSetup)return;
        if (isRing)
        {
            angle+=upgrade.Ring.Speed*Time.deltaTime;
            if(angle>2*Mathf.PI)angle=angle-2*Mathf.PI;
            var targetLocation=new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * upgrade.Ring.Radius + playerRb.position;
            movement=targetLocation;
            body.MovePosition(movement);
        }
        else
        {
            body.velocity=movement*Time.fixedDeltaTime;
        }

        if ((body.position - origin).magnitude > GetRange() && !isRing)
        {
            Destroy(gameObject);
        }
    }
    #nullable enable
    public void SetupBulletEnemy(Vector2 movement, NoneDetail nd)
    {
        this.allegiance = Allegiance.Enemies;
        this.effect = Effect.NONE;
        this.movement = movement.normalized * nd.Speed;
        this.upgrade = new Upgrades();
        this.effectDetails = new EffectDetails();
        this.effectDetails.None = nd;
        this.isRing = false;
        isSetup = true;
    }
    public void SetupBulletPlayer(Vector2 movement, Rigidbody2D player, Effect effect, Upgrades upgrade, EffectDetails effectDetails, GameObject explosion, bool isRing)
    {
        this.allegiance=Allegiance.Player;
        this.effect = effect;
        this.movement = movement.normalized * effectDetails.None.Speed;
        this.upgrade = upgrade;
        this.effectDetails = effectDetails;
        this.isRing = isRing;
        this.playerRb=player;
        this.explosion = explosion;
        isSetup = true;
    }

    public float GetDamage()
    {
        if (!upgrade.RandomDamage.Enable && !upgrade.ShotGun.Enable)
        {
            return effectDetails.None.Damage;
            
        }else if (upgrade.ShotGun.Enable && upgrade.RandomDamage.Enable)
        {
            return Random.Range(upgrade.RandomDamage.MinDamage, upgrade.RandomDamage.MaxDamage) /
                   upgrade.ShotGun.Multiplier;
        }
        else if(upgrade.RandomDamage.Enable)
        {
            return Random.Range(upgrade.RandomDamage.MinDamage, upgrade.RandomDamage.MaxDamage);
        }
        else
        {
            return effectDetails.None.Damage / upgrade.ShotGun.Multiplier;
        }
    }

    public float GetRange()
    {
        if (upgrade.ShotGun.Enable)
        {
            return upgrade.ShotGun.Range;
        }
        else
        {
            return effectDetails.None.Range;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (upgrade.Explosion.Enable == false)
        {
            if (other.gameObject.CompareTag("Enemies") && allegiance==Allegiance.Player || other.gameObject.CompareTag("Player") && allegiance == Allegiance.Enemies)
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
                        playerRb.GetComponent<PlayerShooter>().hasRing = false;
                    }

                    Destroy(this.gameObject);
                }
                else
                {
                    var randomAngle = Random.Range(0, Mathf.PI * 2);
                    movement = new Vector2(Mathf.Sin(randomAngle), Mathf.Cos(randomAngle)) * effectDetails.None.Speed;
                }
            }
            else if(!other.gameObject.CompareTag("Bullet") && !other.gameObject.CompareTag("Coin") && !(other.gameObject.CompareTag("Player") && allegiance == Allegiance.Player) && !(other.gameObject.CompareTag("Enemies") && other.gameObject.CompareTag("Enemies")))
            {
                Destroy(gameObject);
            }
        }
        else
        {
            if(other.gameObject.CompareTag("Bullet") || other.gameObject.CompareTag("Coin"))return;
            var results = new List<Collider2D>();
            Physics2D.OverlapCircle(body.position, upgrade.Explosion.Radius, new ContactFilter2D().NoFilter(), results);
            foreach (var collider in results)
            {
                if (collider.gameObject.CompareTag("Player") || collider.gameObject.CompareTag("Enemies"))
                {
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
            if (isRing)
            {
                playerRb.GetComponent<PlayerShooter>().hasRing = false;
            }
            Destroy(gameObject);
        }
    }
}
