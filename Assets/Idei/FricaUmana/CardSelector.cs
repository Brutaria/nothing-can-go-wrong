using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CardSelector : CardClass
{
    public GameObject Card1;
    public GameObject Card2;
    public GameObject Card3;
    public GameObject[] CardText;
    public GameObject[] Type;

    int Card1Index, Card2Index, Card3Index, Type1Index, Type2Index, Type3Index;
    string Card1Text, Card2Text, Card3Text;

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

    string ShowText(int TypeIndex, int CardIndex, int TextIndex)
    {
        if(TypeIndex == 0)
        {
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeAttack[CardIndex];
            return TypeAttack[CardIndex];
        } else if (TypeIndex == 1)
        {
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeMovement[CardIndex];
            return TypeMovement[CardIndex];
        } else
        {
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeDumb[CardIndex];
            return TypeDumb[CardIndex];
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

    void Readd(int TypeIndex, int CardIndex, string Text)
    {
        if(TypeIndex == 0)
        {
            TypeAttack.Insert(CardIndex, Text);
        } else if (TypeIndex == 1)
        {
            TypeMovement.Insert(CardIndex, Text);
        } else
        {
            TypeDumb.Insert(CardIndex, Text);
        }
    }

    void Start()
    {
        //MAI E NEVOIE DE IMPLEMENTAT:
        //LINK UP CATRE SCRIPTUL CARE SPAWNEAZA ASTA
        //CHIAR SA DEA ENABLE CHESTIILE ALESE

        Type1Index = SelectType();
        if(Type1Index != 4)
        {
            Card1Index = SelectCard(Type1Index);
            Card1Text = ShowText(Type1Index, Card1Index, 0);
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
            Card2Text = ShowText(Type2Index, Card2Index, 1);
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
            Card3Text = ShowText(Type3Index, Card3Index, 2);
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
				if(hit.transform.name == "Card1")
                {
                    Readd(Type2Index, Card2Index, Card2Text);
                    Readd(Type3Index, Card3Index, Card3Text);
                }
                if(hit.transform.name == "Card2")
                {
                    Readd(Type1Index, Card1Index, Card1Text);
                    Readd(Type3Index, Card3Index, Card3Text);
                }
                if(hit.transform.name == "Card3")
                {
                    Readd(Type1Index, Card1Index, Card1Text);
                    Readd(Type2Index, Card2Index, Card2Text);
                }
            }
		}
    }
}
