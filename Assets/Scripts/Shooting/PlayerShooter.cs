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
    private CharacterController controller;
    public float Range;
    public Upgrades Upgrade;
    public float Cooldown;
    public float Damage;
    public EffectBullet[] EffectsBullets;
    public EffectDetails EffectDetails;
    private Camera cam;
    
    private float lastShotTime;
    private float lastRingTime;

    public  bool hasRing = false;
    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main;
        controller = GetComponent<CharacterController>();
        lastShotTime = Time.time;
        lastRingTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Upgrade.Ring.Enable && Time.time - lastRingTime > Upgrade.Ring.TimeOut && hasRing==false)
        {
            lastRingTime = Time.time;
            hasRing = true;
            var randomEffect= Random.Range(0, EffectsBullets.Length);
            ShootProjectile(transform.position, Vector2.zero,EffectsBullets[randomEffect].Type,true);
        }
        if (Input.GetButtonDown("Fire1") && Time.time - lastShotTime > Cooldown)
        {
            lastShotTime = Time.time;
            if (!Upgrade.Two.Enable){
                var target = cam.ScreenToWorldPoint(Input.mousePosition);
                Vector2 direction = (target - transform.position).normalized;
                var randomEffect = Random.Range(0, EffectsBullets.Length);
                ShootProjectile(transform.position, direction,EffectsBullets[randomEffect].Type);
            }
            else
            {
                var randomAngle=Random.Range(0,Mathf.PI*2);
                var target=new Vector2(Mathf.Sin(randomAngle),Mathf.Cos(randomAngle));
                var randomEffect = Random.Range(0, EffectsBullets.Length);
                ShootProjectile(transform.position,target,EffectsBullets[randomEffect].Type);
                randomAngle=Random.Range(0,Mathf.PI*2);
                target = new Vector2(Mathf.Sin(randomAngle),Mathf.Cos(randomAngle));
                randomEffect = Random.Range(0, EffectsBullets.Length);
                ShootProjectile(transform.position,target,EffectsBullets[randomEffect].Type);
            }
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
                var gameBullet=Instantiate(currentBullet, position+direction.normalized*2, Quaternion.identity);
                var bulletScript = gameBullet.GetComponent<Bullet>();
                bulletScript.SetupBullet(GetComponent<CharacterController>(),direction,effect,Upgrade,EffectDetails,isRing);
            }
            else
            {
                Debug.LogWarning("No effect bullet found");
            }
    }
}
