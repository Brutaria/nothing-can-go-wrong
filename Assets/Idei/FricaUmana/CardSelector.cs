using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CardSelector : CardClass
{
    public GameObject Card1Position;
    public GameObject Card2Position;
    public GameObject Card3Position;
    public GameObject[] CardText;
    public GameObject[] Type;

    //Imi cer scuze pentru urmatoarele functii
    int SelectType()
    {
        int CardType = Random.Range(0,3);
        /*bool check = true;
        while (check)
        {
            check = false;
            while(TypeAttack.Count == 0 && CardType == 0)
            {
                CardType = Random.Range(0,3);
                check = true;
            }
            while(TypeMovement.Count == 0 && CardType == 1)
            {
                CardType = Random.Range(0,3);
                check = true;
            }
            while(TypeDumb.Count == 0 && CardType == 2)
            {
                CardType = Random.Range(0,3);
                check = true;
            }
        }*/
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

    void Start()
    {
        //MAI E NEVOIE DE IMPLEMENTAT:
        //REMOVE DIN LISTA LA CARTILE ALESE
        // SA NU APARA ACELEASI CARTI
        // CAND UN TIP DE CARTE A FOST GOLIT SA CAUTE ALTUL

        int Type1Index = SelectType();
        int Card1Index = SelectCard(Type1Index);
        ShowText(Type1Index, Card1Index, 0);
        int Type2Index = SelectType();
        int Card2Index = SelectCard(Type2Index);
        ShowText(Type2Index, Card2Index, 1);
        int Type3Index = SelectType();
        int Card3Index = SelectCard(Type3Index);
        ShowText(Type3Index, Card3Index, 2);
        Instantiate(Type[Type1Index], Card1Position.transform.position, Quaternion.identity);
        Instantiate(Type[Type2Index], Card2Position.transform.position, Quaternion.identity);
        Instantiate(Type[Type3Index], Card3Position.transform.position, Quaternion.identity);
    }

}
