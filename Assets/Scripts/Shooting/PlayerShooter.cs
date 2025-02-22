using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NothingCanGoWrong.Abilities;
using UnityEditor;
using UnityEditor.Rendering.Universal;
using Random = UnityEngine.Random;

public class PlayerShooter : MonoBehaviour
{
    private Rigidbody2D rb;
    public Upgrades Upgrade;
    public float Cooldown;
    public EffectBullet[] EffectsBullets;
    public EffectDetails EffectDetails;
    private Camera cam;
    public GameObject explosion;
    private float lastShotTime;
    private float lastRingTime;
    private float lastDotTime;
    public float distanceFromPlayer;
    public GameObject dot;
    private GameObject dotInstance=null;
    public  bool hasRing = false;
    [SerializeField]
    public AudioSource AS;
    [SerializeField]
    public List<AudioClip> AC = new List<AudioClip>();
    
    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        lastShotTime = Time.time;
        lastRingTime = Time.time;
        lastDotTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateDotArea();
        UpdateRing();
        
        if (Input.GetButtonDown("Fire1") && Time.time - lastShotTime > Cooldown)
        {
            AS.clip = AC[Random.Range(0,2)];
            AS.Play();
            lastShotTime = Time.time;
            if (!Upgrade.Two.Enable){
                var target = cam.ScreenToWorldPoint(Input.mousePosition);
                Vector2 direction = (target - transform.position).normalized;
                var effect = 0;
                if (Upgrade.RandomEffects.Enable)
                    effect = Random.Range(0, EffectsBullets.Length);
                ShootProjectile(rb.position, direction,EffectsBullets[effect].Type);
            }
            else
            {
                var randomAngle=Random.Range(0,Mathf.PI*2);
                var target=new Vector2(Mathf.Sin(randomAngle),Mathf.Cos(randomAngle));
                var effect = 0;
                if (Upgrade.RandomEffects.Enable)
                    effect = Random.Range(0, EffectsBullets.Length);
                ShootProjectile(rb.position,target,EffectsBullets[effect].Type);
                randomAngle=Random.Range(0,Mathf.PI*2);
                target = new Vector2(Mathf.Sin(randomAngle),Mathf.Cos(randomAngle));
                effect = 0;
                if (Upgrade.RandomEffects.Enable)
                    effect = Random.Range(0, EffectsBullets.Length);
                ShootProjectile(rb.position,target,EffectsBullets[effect].Type);
            }
        }
    }

    void UpdateDotArea()
    {
        if (dotInstance == null && Upgrade.DamageArea.Enable)
        {
            dotInstance = Instantiate(dot, transform.position, Quaternion.identity);
        }
        else if (dotInstance != null)
        {
            if (!Upgrade.DamageArea.Enable)
                Destroy(dotInstance);
            else
                dotInstance.transform.position = transform.position;
        }

        if (Time.time - lastDotTime > Upgrade.DamageArea.Duration && Upgrade.DamageArea.Enable)
        {
            lastDotTime = Time.time;
            foreach (var other in Physics.OverlapSphere(transform.position, Upgrade.DamageArea.Radius))
            {
                if (other.CompareTag("Player") || other.CompareTag("Enemies"))
                {
                    var effect = other.GetComponent<Effects>();
                    if (other.CompareTag("Player"))
                        effect.ApplyDamage(Upgrade.DamageArea.PlayerDamage);
                    else
                        effect.ApplyDamage(Upgrade.DamageArea.EnemyDamage);
                }
            }
        }
    }
    void UpdateRing(){
        if (Upgrade.Ring.Enable && Time.time - lastRingTime > Upgrade.Ring.TimeOut && hasRing == false)
        {
            lastRingTime = Time.time;
            hasRing = true;
            var effect = 0;
            if (Upgrade.RandomEffects.Enable)
                effect = Random.Range(0, EffectsBullets.Length);
            ShootProjectile(rb.position, Vector2.right*distanceFromPlayer, EffectsBullets[effect].Type, true);
        }
    }
    void ShootProjectile(Vector2 position,Vector2 direction,Effect effect=Effect.NONE,bool isRing=false)
    {
            #nullable enable
            GameObject? currentBullet=null;
            foreach (EffectBullet bullet in EffectsBullets)
            {
                if (bullet.Type == effect)
                {
                    if (!Upgrade.ShotGun.Enable)
                    {
                        if(Upgrade.Explosion.Enable)
                            currentBullet = bullet.ExplosionBullet;
                        else
                            currentBullet = bullet.Bullet;
                    }
                    else
                    {
                        if(Upgrade.Explosion.Enable)
                            currentBullet = bullet.ExplosionShotgunBullet;
                        else
                            currentBullet = bullet.ShotgunBullet;
                    }
                }
            }

            if (currentBullet !=null)
            {
                if (!Upgrade.ShotGun.Enable || isRing)
                {
                    var gameBullet = Instantiate(currentBullet, position + direction.normalized*distanceFromPlayer, Quaternion.identity);
                    var bulletScript = gameBullet.GetComponent<Bullet>();
                    bulletScript.SetupBulletPlayer(direction,rb, effect, Upgrade,
                        EffectDetails, explosion, isRing);
                }
                else
                {
                    var angle = Mathf.Atan2(direction.y,direction.x)-Upgrade.ShotGun.Angle;
                    var diff = 2*Upgrade.ShotGun.Angle / Upgrade.ShotGun.NrProjectiles;
                    for (int i = 0; i < Upgrade.ShotGun.NrProjectiles; i++)
                    {
                        angle += diff;
                        direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                        var gameBullet = Instantiate(currentBullet,
                            position + direction.normalized * distanceFromPlayer, Quaternion.identity);
                        var bulletScript = gameBullet.GetComponent<Bullet>();
                        bulletScript.SetupBulletPlayer(direction,rb, effect, Upgrade,
                            EffectDetails, explosion, false);
                    }
                }
            }
            else
            {
                Debug.LogWarning("No effect bullet found");
            }
    }
    
}
