using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum AttackUpgrade
{
    TWO, RANDOM_DAMAGE, EXPLOSION, RANDOM_EFFECTS, DAMAGE_AREA, RING, PENETRATION, SHOTGUN, PROJECTILE_SPEED
}
[Serializable]
public enum MovementUpgrade
{
    ACCELERATION, RANDOM_SPEED, SLIDE
}
[Serializable]
public enum DumbUpgrade
{
    SEE_UPGRADES, SEE_FURTHER, LUCKY, FURTHER_PROJECTILES, H_TO_HEAL, FREEZE_BOARD, KILL_ALL, KILL_LAST_BOSS
}
[Serializable]
public enum ClassUpgrade
{
    GLASS_CANON, TANK, HEALER, SPEEDY, ALL_ROUNDED
}
[Serializable]
public class Card{
    public string text;
}
[Serializable]
public class AttackCard : Card{
    public AttackUpgrade attack;
}
[Serializable]
public class MovementCard : Card{
    public MovementUpgrade movement;
}
[Serializable]
public class DumbCard : Card{
    public DumbUpgrade dumb;
}
[Serializable]
public class ClassCard : Card{
    public ClassUpgrade classes;
}
[Serializable]
public class CardClass : MonoBehaviour
{
    public List<AttackCard> TypeAttack = new List<AttackCard>();
    public List<MovementCard> TypeMovement = new List<MovementCard>();
    public List<DumbCard> TypeDumb = new List<DumbCard>();
    public List<ClassCard> TypeClass = new List<ClassCard>();
}
