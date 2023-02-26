using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum CardItemState
{
    inDeck, inInventory
}

[Serializable]
public class CardItem: MonoBehaviour
{
  
    public int amount = 0;

    protected MonsterData monsterCardData;

    #region Properties
    public MonsterData MonsterCardData
    {
        get { return monsterCardData; }
        set { monsterCardData = value; }
    }
    
    public int Amount
    {
        get { return amount; }
        private set
        { 
            amount = value; 
        }
    }

    #endregion

    public void stack()
    {
        amount++;
    }
}

//[Serializable]
//public class DeckItem 
//{r
//    //field save in server
//    public string deckCode;
//    public string deckName;
//    //

//    private string[] listCardID;

//    public string[] ListCardID
//    {
//        get { return listCardID; }
//        set { listCardID = value;}
//    }
//    public void setListCardItem()
//    {
//        string[] listCardID = deckCode.Split('_');
//    }

//    public DeckItem(string deckCode, string deckName)
//    {
//        this.deckCode = deckCode;
//        this.deckName = deckName;
//    }
//}

//[Serializable]
//public class ListDeck
//{
//    public DeckItem[] listDeck;
//}



