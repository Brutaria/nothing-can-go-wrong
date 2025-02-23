using UnityEngine;
using TMPro;

public class ClassSelector : CardClass
{
    private UpgradeChooser UC;
    int Card1Index, Card2Index, Card3Index;
    public GameObject[] CardText;
    public ClassCard[] CardClass;
    private PlayerShooter PS;
    private PlayerMovement PM;
    private Health H;

    int SelectCard()
    {
        int CardIndex = Random.Range(0, TypeClass.Count);
        return CardIndex;
    }
    void ShowText(int CardIndex, int TextIndex)
    {
        CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeClass[CardIndex].text;
    }

    void CardRemove(int Card)
    {
        TypeClass.RemoveAt(Card);
    }

    void SaveCard(int Card, int Upgrade)
    {
        CardClass[Upgrade] = TypeClass[Card];
    }

    void ApplyCard(int Index)
    {
        switch(CardClass[Index].classes){
            case ClassUpgrade.GLASS_CANON :{
                if(H.health >= H.maxHealth/2)
                {
                    H.health = H.maxHealth/2;
                }
                H.maxHealth = H.maxHealth/2;
                PS.EffectDetails.None.Damage += PS.EffectDetails.None.Damage/5;
                PS.Upgrade.RandomDamage.MaxDamage = 25f;
                PS.EffectDetails.Poison.DamagePerTick = 4;
                break;
            }
            case ClassUpgrade.TANK :{
                H.maxHealth += H.maxHealth/10;
                H.health = H.maxHealth;
                PS.EffectDetails.None.Damage -= PS.EffectDetails.None.Damage/3;
                break;
            }
            case ClassUpgrade.HEALER :{
                PS.EffectDetails.None.Damage = -5;
                break;
            }
            case ClassUpgrade.SPEEDY :{
                if(H.health >= H.maxHealth/2)
                {
                    H.health = H.maxHealth/2;
                }
                H.maxHealth = H.maxHealth/2;
                PS.EffectDetails.None.Damage -= PS.EffectDetails.None.Damage/10;
                PM.maxSpeed = 800;
                PM.acceleration.acceleration = 20;
                break;
            }
            case ClassUpgrade.ALL_ROUNDED :{
                Debug.Log("What an all-rounded player!");
                break;
            }
            default :{
                Debug.Log("NUNUNUNUN");
                break;
            }
        }
    }

    void Start()
    {
        UC = GameObject.Find("player").GetComponent<UpgradeChooser>();
        PS = GameObject.FindWithTag("Player").GetComponent<PlayerShooter>();
        PM = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        H = GameObject.FindWithTag("Player").GetComponent<Health>();

        Card1Index = SelectCard();
        ShowText(Card1Index, 0);
        SaveCard(Card1Index, 0);
        CardRemove(Card1Index);
        Card2Index = SelectCard();
        ShowText(Card2Index, 1);
        SaveCard(Card2Index, 1);
        CardRemove(Card2Index);
        Card3Index = SelectCard();
        ShowText(Card3Index, 2);
        SaveCard(Card3Index, 2);
        CardRemove(Card3Index);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) {
			RaycastHit hit;
			var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			
			if (Physics.Raycast(ray, out hit)) {
				if(hit.transform.name == "Card1")
                {
                    ApplyCard(0);
                    UC.ChosedClass();
                }
                if(hit.transform.name == "Card2")
                {
                    ApplyCard(1);
                    UC.ChosedClass();
                }
                if(hit.transform.name == "Card3")
                {
                    ApplyCard(2);
                    UC.ChosedClass();
                }
            }
		}
    }
}
