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
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeAttack[CardIndex];
        } else if (TypeIndex == 1)
        {
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeMovement[CardIndex];
        } else
        {
            CardText[TextIndex].GetComponent<TextMeshPro>().text = TypeDumb[CardIndex];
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

    void Start()
    {
        //MAI E NEVOIE DE IMPLEMENTAT:
        //REMOVE DIN LISTA LA CARTILE ALESE
        //SA NU APARA ACELEASI CARTI
        //CAND UN TIP DE CARTE A FOST GOLIT SA CAUTE ALTUL

        int Type1Index = SelectType();
        if(Type1Index != 4)
        {
            int Card1Index = SelectCard(Type1Index);
            ShowText(Type1Index, Card1Index, 0);
            CardRemove(Type1Index, Card1Index);
        }
        int Type2Index = SelectType();
        if(Type2Index != 4)
        {
            int Card2Index = SelectCard(Type2Index);
            ShowText(Type2Index, Card2Index, 1);
            CardRemove(Type2Index, Card2Index);
        }
        int Type3Index = SelectType();
        if(Type3Index != 4)
        {
            int Card3Index = SelectCard(Type3Index);
            ShowText(Type3Index, Card3Index, 2);
            CardRemove(Type3Index, Card3Index);
        }
        
        Card1.GetComponent<SpriteRenderer>().sprite = Type[Type1Index].GetComponent<SpriteRenderer>().sprite;
        Card2.GetComponent<SpriteRenderer>().sprite = Type[Type2Index].GetComponent<SpriteRenderer>().sprite;
        Card3.GetComponent<SpriteRenderer>().sprite = Type[Type3Index].GetComponent<SpriteRenderer>().sprite;
    }

}
