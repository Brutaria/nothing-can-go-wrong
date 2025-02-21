using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEditor.Timeline.Actions;

public class ClassSelector : CardClass
{
    private UpgradeChooser UC;
    int Card1Index, Card2Index, Card3Index;
    public GameObject[] CardText;
    public ClassCard[] CardClass;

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
                //-50% viata, +5% damage
                break;
            }
            case ClassUpgrade.TANK :{
                //-30% damage, +10% viata
                break;
            }
            case ClassUpgrade.HEALER :{
                //Your default shots heal
                break;
            }
            case ClassUpgrade.SPEEDY :{
                //-50% viata, -10% damage, +500% viteza
                break;
            }
            case ClassUpgrade.ALL_ROUNDED :{
                //-10% viata, -10% damage, -30%speed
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
