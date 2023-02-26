using Newtonsoft.Json.Linq;
using Photon.Realtime;
using PlayFab.ClientModels;
using PlayFab.Json;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class CollectionManager : MonoBehaviour
{
    //[Header("Manager Data")]
    //[SerializeField] List<CardItem> gameCard = new List<CardItem>(); //all of card in the game

    ////UI
    //[SerializeField] List<CardInInventory> inventory = new List<CardInInventory>();
    //[SerializeField] List<CardInDeckPack> deck= new List<CardInDeckPack>();

    [Header("Prefab")]
    [SerializeField] GameObject CardItemPrefab;
    [SerializeField] GameObject CardInInventoryPrefab;
    [SerializeField] GameObject cardInDeckPackPrefab;


    [Header("Parent Tranform")]
    [SerializeField] GameObject gameObjetDeck;
    [SerializeField] GameObject gameObjectInventory;

    void Start()
    {
        this.RegisterListener(EventID.OnPutCardInDeck, (param) => PutCardInDeck((string) param));
        this.RegisterListener(EventID.OnRemoveCardInDeck, (param) => RemoveCardInDeck((string)param));
    }

    //public void loadData(string json)
    //{
    //    ///list Deck 
       

    //    //gen cardItem in game
    //    foreach (MonsterData monsterData in GameData.instance.listMonsterDataInGame)
    //    {
    //        CardItem item = GameObject.Instantiate(CardItemPrefab,Vector3.zero,Quaternion.identity).GetComponent<CardItem>();
    //        item.transform.parent = this.transform;

    //        item.MonsterCardData = monsterData; 
    //        gameCard.Add(item);
    //    }

    //    //load amount of card in inventory player 
    //    foreach (MonsterData monsterData in GameData.instance.listMonsterDataUser)
    //    {
    //        print(monsterData.id);

    //        CardItem item = gameCard.Single(a => a.MonsterCardData.id.Equals(monsterData.id));
    //        item.amount++;
    //    }

    //    //gen cardInventory form cardItem above
    //    foreach (CardItem cardItem in gameCard)
    //    {
    //        GameObject item = GameObject.Instantiate(CardInInventoryPrefab,Vector3.zero,Quaternion.identity);
    //        CardInInventory card = item.GetComponent<CardInInventory>();
    //        card.CardItem = cardItem;
    //        card.transform.parent = gameObjectInventory.transform;
    //        card.transform.localScale = new Vector3(1f, 1f, 1f);
    //        inventory.Add(card);
    //    }
    //}

    public void PutCardInDeck(string cardDataID)
    {
        CardItem cardItem = GameData.instance.listCardItem.First(a => a.MonsterCardData.id.Equals(cardDataID));

        if(cardItem != null)
        {
            print("Select :" + cardItem.MonsterCardData.id);
            GameObject item = GameObject.Instantiate( cardInDeckPackPrefab, Vector3.zero,Quaternion.identity);
            CardInDeckPack card = item.GetComponent<CardInDeckPack>();
            card.CardItem = cardItem;
            card.transform.parent = gameObjetDeck.transform;
            card.transform.localScale = new Vector3(1f, 1f, 1f);
            GameData.instance.listCardInDeckPack.Add(card);
        }
    }

    public void RemoveCardInDeck(string cardDataID)
    {
        CardInDeckPack cardItemInDeck = GameData.instance.listCardInDeckPack.First(a => a.CardItem.MonsterCardData.id.Equals(cardDataID));
        GameData.instance.listCardInDeckPack.Remove(cardItemInDeck);
        Destroy(cardItemInDeck.gameObject);
    }

    public void CreateDeck()
    {
        string deckCode = "";
        foreach(CardInDeckPack card in GameData.instance.listCardInDeckPack)
        {
            deckCode += card.CardItem.MonsterCardData.id + "_";
        }
        deckCode = deckCode.Substring(0, deckCode.Length-1);

        //create deck item
        Data_Deck newDeck = new Data_Deck(deckCode,"deckName");

        List<Data_Deck> listNewDeck = GameData.instance.listDeck.listDeck.ToList();
        listNewDeck.Add(newDeck);

        string json = JsonHelper.ToJson(listNewDeck.ToArray()).Replace("Items", "listDeck");
        PlayFabAuth.SetUserData("Decks", json);
    }
}
