using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class DeckItem: MonoBehaviour
{
    public TextMeshProUGUI text_DeckName;

     Data_Deck data;

    public void setData(Data_Deck data)
    {
        this.data = data;
        text_DeckName.text = this.data.deckName;
    }
}

[Serializable]
public class Data_Deck
{
    //field save in server
    public string deckCode;
    public string deckName;
    //

    private string[] listCardID;

    public string[] ListCardID
    {
        get { return listCardID; }
        set { listCardID = value;}
    }
    public void setListCardItem()
    {
        string[] listCardID = deckCode.Split('_');
    }

    public Data_Deck(string deckCode, string deckName)
    {
        this.deckCode = deckCode;
        this.deckName = deckName;
    }

}

[Serializable]
public class ListDeck
{
    public Data_Deck[] listDeck;
}