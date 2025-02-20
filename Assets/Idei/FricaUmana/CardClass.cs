using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[Serializable]
//public enum CardType{Attack, Movement, Dumb, Class};
public class CardClass : MonoBehaviour
{
    public List<string> TypeAttack = new List<string>();
    public List<string> TypeMovement = new List<string>();
    public List<string> TypeDumb = new List<string>();
    public List<string> TypeClass = new List<string>();
}
