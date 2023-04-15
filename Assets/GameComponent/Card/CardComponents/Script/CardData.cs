using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CardPosition
{
    InDeck, InHand, InFightField, InSummonField, InGraveyard, InPanel
}

public interface  CardData
{
    string id { get; set; }
    string name { get; set; }
    string description { get; set; }
    int cost { get; set; }


    //check condition play card

}
