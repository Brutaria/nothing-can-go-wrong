using System;
using UnityEngine;
namespace NothingCanGoWrong.Abilities
{

    public enum Effect
    {
        NONE,
        HEAL,
        SPEED,
        FREEZE,
        POISON,
        IMMUNITY
    }
    [System.Serializable]
    public class EffectDetails
    {
        public NoneDetail None;
        public HealDetail Heal;
        public SpeedDetail Speed;
        public PoisonDetail Poison;
        public FreezeDetail Freeze;
        public EffectDetail Immunity;
    }
    [System.Serializable]
    public class EffectDetail
    {
        public float EffectDuration;
    }
    [Serializable]
    public class NoneDetail
    {
        public float Damage;
        public float Speed;
        public float Range;
    }
    [System.Serializable]
    public class HealDetail: EffectDetail
    {
        public float HealPerTick;
        public int nrTicks;
    }
    [System.Serializable]
    public class SpeedDetail: EffectDetail
    {
        public float multiplier;
    }
    [System.Serializable]
    public class FreezeDetail: EffectDetail
    {
        public float multiplier;
    }
    [System.Serializable]
    public class PoisonDetail: EffectDetail
    {
        public float DamagePerTick;
        public int nrTicks;
    }


    [System.Serializable]
    public class EffectBullet
    {
        public Effect Type;
        public GameObject Bullet;
        public GameObject ExplosionBullet;
        public GameObject ShotgunBullet;
        public GameObject ExplosionShotgunBullet;
    }

    [System.Serializable]
    public class AbilityDetails
    {
        public bool Enable;
    }

    [System.Serializable]
    public class RandomDamageDetails : AbilityDetails
    {
        public float MinDamage;
        public float MaxDamage;
    }

    [System.Serializable]
    public class ExplosionDetails : AbilityDetails
    {
        public float Radius;
    }
    

    [System.Serializable]
    public class DamageAreaDetails : AbilityDetails
    {
        public float Radius;
        public float PlayerDamage;
        public float EnemyDamage;
        public float Duration;
    }

    [System.Serializable]
    public class RingDetails : AbilityDetails
    {
        public float Radius;
        public float Speed;
        public float TimeOut;
    }
    [System.Serializable]
    public class ShotGunDetails : AbilityDetails
    {
        public float Range;
        public float Multiplier;
        public float NrProjectiles;
        public float Angle;
    }

    [System.Serializable]
    public class Upgrades
    {
        public AbilityDetails Two = new AbilityDetails();
        public RandomDamageDetails RandomDamage = new RandomDamageDetails();
        public ExplosionDetails Explosion = new ExplosionDetails();
        public AbilityDetails RandomEffects = new AbilityDetails();
        public DamageAreaDetails DamageArea = new DamageAreaDetails();
        public RingDetails Ring = new RingDetails();
        public AbilityDetails Penetration = new AbilityDetails();
        public ShotGunDetails ShotGun = new ShotGunDetails();
    }
}