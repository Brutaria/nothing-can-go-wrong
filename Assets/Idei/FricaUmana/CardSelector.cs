using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using NothingCanGoWrong.Abilities;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Timeline;

public class CardSelector : CardClass
{
    private UpgradeChooser UC;
    private PlayerShooter PS;
    private PlayerMovement PM;
    private FreezeBoard FB;
    private DamageToHeal DTH;
    private KillAll KA;
    public GameObject Card1;
    public GameObject Card2;
    public GameObject Card3;
    public GameObject[] CardText;
    public GameObject[] Type;
    public AttackCard[] CardAttack;
    public MovementCard[] CardMovement;
    public DumbCard[] CardDumb;

    int Card1Index, Card2Index, Card3Index, Type1Index, Type2Index, Type3Index;

    //Imi cer scuze pentru urmatoarele functii
    int SelectType()
    {
        int CardType;
        if(TypeAttack.Count > 0)
        {
            if(TypeMovement.Count > 0)
            {
                if(TypeDumb.Count > 0)
                {
                    CardType = Random.Range(0,3);
                }
                else
                {
                    CardType = Random.Range(0,2);
                }
            }
            else
            {
                if(TypeDumb.Count > 0)
                {
                    CardType = Random.Range(0,3);
                    while(CardType == 1)
                    {
                        CardType = Random.Range(0,3);
                    }
                }
                else
                {
                    CardType = 0;
                }
            }
        }
        else
        {
            if(TypeMovement.Count > 0)
            {
                if(TypeDumb.Count > 0)
                {
                    CardType = Random.Range(1,3);
                }
                else
                {
                    CardType = 1;
                }
            }
            else
            {
                if(TypeDumb.Count > 0)
                {
                    CardType = 2;
                }
                else
                {
                    CardType = 4;
                }
            }
        }
        return CardType;
    }

    int SelectCard(int TypeIndex)
    {
        int CardIndex;
        if(TypeIndex == 0)
        {
            CardIndex = Random.Range(0, TypeAttack.Count);
        } else if (TypeIndex == 1)
        {
            CardIndex = Random.Range(0, TypeMovement.Count);
        } else
        {
            CardIndex = Random.Range(0, TypeDumb.Count);
        }
        return CardIndex;
    }

    void ShowText(int TypeIndex, int CardIndex, int TextIndex)
    {
        if(TypeIndex == 0)
        {
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeAttack[CardIndex].text;
        } else if (TypeIndex == 1)
        {
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeMovement[CardIndex].text;
        } else
        {
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeDumb[CardIndex].text;
        }
    }

    void CardRemove(int Type, int Card)
    {
        if(Type == 0)
        {
            TypeAttack.RemoveAt(Card);
        } else if (Type == 1)
        {
            TypeMovement.RemoveAt(Card);
        } else
        {
            TypeDumb.RemoveAt(Card);
        }
    }

    void Readd(int TypeIndex, int Upgrade)
    {
        if(TypeIndex == 0)
        {
            TypeAttack.Add(CardAttack[Upgrade]);
        } else if (TypeIndex == 1)
        {
            TypeMovement.Add(CardMovement[Upgrade]);
        } else
        {
            TypeDumb.Add(CardDumb[Upgrade]);
        }
    }

    void SaveCard(int Type, int Card, int Upgrade)
    {
        if(Type == 0)
        {
            CardAttack[Upgrade] = TypeAttack[Card];
        } else if (Type == 1)
        {
            CardMovement[Upgrade] = TypeMovement[Card];
        } else
        {
            CardDumb[Upgrade] = TypeDumb[Card];
        }
    }

    void ApplyCard(int Type, int Index)
    {
        if(Type == 0)
        {
            switch(CardAttack[Index].attack){
                case AttackUpgrade.TWO :{
                    PS.Upgrade.Two.Enable = true;
                    break;
                }
                case AttackUpgrade.EXPLOSION :{
                    PS.Upgrade.Explosion.Enable = true;
                    break;
                }
                case AttackUpgrade.DAMAGE_AREA :{
                    PS.Upgrade.DamageArea.Enable = true;
                    break;
                }
                case AttackUpgrade.PENETRATION :{
                    PS.Upgrade.Penetration.Enable = true;
                    break;
                }
                case AttackUpgrade.PROJECTILE_SPEED :{
                    PS.EffectDetails.None.Speed *= 2f;
                    break;
                }
                case AttackUpgrade.RANDOM_DAMAGE :{
                    PS.Upgrade.RandomDamage.Enable = true;
                    break;
                }
                case AttackUpgrade.RANDOM_EFFECTS :{
                    PS.Upgrade.RandomEffects.Enable = true;
                    break;
                }
                case AttackUpgrade.RING :{
                    PS.Upgrade.Ring.Enable = true;
                    break;
                }
                case AttackUpgrade.SHOTGUN :{
                    PS.Upgrade.ShotGun.Enable = true;
                    break;
                }
                default:{
                    Debug.Log("NUNUNU");
                    break;
                }
            }
        } else if (Type == 1)
        {
            switch(CardMovement[Index].movement){
                case MovementUpgrade.ACCELERATION :{
                    PM.acceleration.enable = true;
                    break;
                }
                case MovementUpgrade.RANDOM_SPEED :{
                    PM.randomSpeed = true;
                    break;
                }
                case MovementUpgrade.SLIDE :{
                    PM.acceleration.enable = true;
                    PM.acceleration.deceleration = 0;
                    break;
                }
                default:{
                    Debug.Log("NUNUNU");
                    break;
                }
            }
        } else
        {
            switch(CardDumb[Index].dumb){
                case DumbUpgrade.FREEZE_BOARD :{
                    FB.Enable = true;
                    break;
                }
                case DumbUpgrade.FURTHER_PROJECTILES :{
                    Debug.Log("WOW!!11");
                    break;
                }
                case DumbUpgrade.H_TO_HEAL :{
                    DTH.Enable = true;
                    break;
                }
                case DumbUpgrade.KILL_ALL :{
                    KA.Enable = true;
                    break;
                }
                case DumbUpgrade.KILL_LAST_BOSS :{
                    //Debug.Log("Kill last boss xddd");
                    break;
                }
                case DumbUpgrade.LUCKY :{
                    //Debug.Log("What a lucky player!");
                    break;
                }
                case DumbUpgrade.SEE_FURTHER :
                {
                    Camera.main.orthographicSize *= 1.1f;
                    break;
                }
                case DumbUpgrade.SEE_UPGRADES :{
                    //Debug.Log("U already see the upgrades");
                    break;
                }
                default:{
                    Debug.Log("NUNUNU");
                    break;
                }
            }
        }
    }

    void Start()
    {
        //MAI E NEVOIE DE IMPLEMENTAT:
        //Unele upgradeuri nu exista

        UC = GameObject.Find("player").GetComponent<UpgradeChooser>();
        PS = GameObject.Find("player").GetComponent<PlayerShooter>();
        PM = GameObject.Find("player").GetComponent<PlayerMovement>();
        FB = GameObject.Find("player").GetComponent<FreezeBoard>();
        DTH = GameObject.Find("player").GetComponent<DamageToHeal>();
        KA = GameObject.Find("player").GetComponent<KillAll>();

        Type1Index = SelectType();
        if(Type1Index != 4)
        {
            Card1Index = SelectCard(Type1Index);
            ShowText(Type1Index, Card1Index, 0);
            SaveCard(Type1Index, Card1Index, 0);
            CardRemove(Type1Index, Card1Index);
        }
        else
        {
            CardText[0].GetComponent<TextMeshPro>().text = "";
        }
        Type2Index = SelectType();
        if(Type2Index != 4)
        {
            Card2Index = SelectCard(Type2Index);
            ShowText(Type2Index, Card2Index, 1);
            SaveCard(Type2Index, Card2Index, 1);
            CardRemove(Type2Index, Card2Index);
        }
        else
        {
            CardText[1].GetComponent<TextMeshPro>().text = "";
        }
        Type3Index = SelectType();
        if(Type3Index != 4)
        {
            Card3Index = SelectCard(Type3Index);
            ShowText(Type3Index, Card3Index, 2);
            SaveCard(Type3Index, Card3Index, 2);
            CardRemove(Type3Index, Card3Index);
        }
        else
        {
            CardText[2].GetComponent<TextMeshPro>().text = "";
        }

        Card1.GetComponent<SpriteRenderer>().sprite = Type[Type1Index].GetComponent<SpriteRenderer>().sprite;
        Card2.GetComponent<SpriteRenderer>().sprite = Type[Type2Index].GetComponent<SpriteRenderer>().sprite;
        Card3.GetComponent<SpriteRenderer>().sprite = Type[Type3Index].GetComponent<SpriteRenderer>().sprite;
    }

    void Update()
    {
		if (Input.GetMouseButtonDown(0)) {
			RaycastHit hit;
			var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			
			if (Physics.Raycast(ray, out hit)) {
				if(hit.transform.name == "Card1" && Type1Index != 4)
                {
                    ApplyCard(Type1Index, 0);
                    if(Type2Index != 4)
                        Readd(Type2Index, 1);
                    if(Type3Index != 4)
                        Readd(Type3Index, 2);
                    UC.ChosedCard();
                }
                if(hit.transform.name == "Card2" && Type2Index != 4)
                {
                    ApplyCard(Type2Index, 1);
                    if(Type1Index != 4)
                        Readd(Type1Index, 0);
                    if(Type3Index != 4)
                        Readd(Type3Index, 2);
                    UC.ChosedCard();
                }
                if(hit.transform.name == "Card3" && Type3Index != 4)
                {
                    ApplyCard(Type3Index, 2);
                    if(Type1Index != 4)
                        Readd(Type1Index, 0);
                    if(Type2Index != 4)
                        Readd(Type2Index, 1);
                    UC.ChosedCard();
                }
            }
		}
    }
}
