using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WebSocketSharp;

public class GameData : MonoBehaviour
{
    public static GameData instance;

    [Header("Manager Data")]
    //list monster data form resource
    public List<MonsterData> listMonsterDataInGame = new List<MonsterData>();

    ///list card id of user, get it form playfab
    public List<string> listCardId = new List<string>();

    //list deck of user, get in form playfab
    public List<MonsterData> listMonsterDataUser = new List<MonsterData>();

    public ListDeck listDeck;

    public List<CardItem> listCardItem = new List<CardItem>(); //all of card in the game
    public List<DeckItem> listDeckItem = new List<DeckItem>(); //all of card in the game

    public List<CardInInventory> listCardInInventory = new List<CardInInventory>();
    public List<CardInDeckPack> listCardInDeckPack = new List<CardInDeckPack>();

    [Header("Prefab")]
    [SerializeField] GameObject MonsterCardPrefFab;
    [SerializeField] GameObject DeckItemPrefFab;
    [SerializeField] GameObject CardItemPrefab;
    [SerializeField] GameObject CardInInventoryPrefab;
    [SerializeField] GameObject cardInDeckPackPrefab;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (instance != null && instance != this)
        {
            Debug.LogError("MonsterDataManager have 2");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
        StartCoroutine(LoadingGameProcess());


    }
    IEnumerator LoadingGameProcess()
    {
        UIManager.instance.TurnOn(SceneType.Loading, true);

        #region Get Data
        //list deck 
        PlayFabAuth.GetUserData("Decks", GetListDeck);

        //load monster card data of game || listMonsterDataInGame
        yield return StartCoroutine(GetMonsterDatasFormResoure());

        //load list card id of player || listCardId
        yield return StartCoroutine(PlayFabAuth.GetCards("Card"));

        //load user monster data
        yield return StartCoroutine(GetMonsterDataPlayer());
        #endregion

        #region Init GameObject

        //Init GameObject Deck Item
        yield return StartCoroutine(InitDeckItem());


        //Init GameObject Card Item
        yield return StartCoroutine(InitCardItemInGame());

        //Load Cards of user to Inventory
        yield return StartCoroutine(LoadingCardItemInInventory());

        //Init GameObject Card In Inventory
        yield return StartCoroutine(InitCardInventory());
        #endregion

        UIManager.instance.TurnOn(SceneType.Home, true);

    }

    #region Load Data Function
    IEnumerator GetMonsterDatasFormResoure()
    {
        //MonsterData[] MonsterDatas = Resources.FindObjectsOfTypeAll(typeof(MonsterData)) as MonsterData[];
        Debug.Log("LoadMonsterDatas");

        MonsterData[] MonsterDatas = Resources.LoadAll<MonsterData>("CardsData");
        while (true)
        {
            if (MonsterDatas.Length > 0)
            {
                foreach (MonsterData MonsterData in MonsterDatas)
                {
                    listMonsterDataInGame.Add(MonsterData);
                }
                break;
            }
            yield return null;
        }
    }

    IEnumerator GetMonsterDataPlayer()
    {
        foreach (string id in listCardId)
        {
            print("ID " + id);
            MonsterData data = listMonsterDataInGame.First(a => a.id.Equals(id));
            if (data != null) listMonsterDataUser.Add(data);
        }

        yield return null;
    }

    void GetListDeck(string json)
    {
        listDeck = JsonUtility.FromJson<ListDeck>(json);
        print("Number Desk: " + listDeck.listDeck.Length);
        foreach (Data_Deck data in listDeck.listDeck)
        {
            data.setListCardItem();
        }
    }
    IEnumerator LoadingCardItemInInventory()
    {
        foreach (MonsterData monsterData in listMonsterDataUser)
        {
            CardItem item = listCardItem.Single(a => a.MonsterCardData.id.Equals(monsterData.id));
            item.amount++;
        }
        yield return null;
    }
    #endregion

    #region Inint Function
    IEnumerator InitDeckItem()
    {
        print("LoadingGameObjectDeck");

        foreach (Data_Deck data in listDeck.listDeck)
        {
            DeckItem deckItem = GameObject.Instantiate(DeckItemPrefFab, Vector3.zero, Quaternion.identity).GetComponent<DeckItem>();
            deckItem.gameObject.SetActive(false);
            deckItem.setData(data);
            listDeckItem.Add(deckItem);
        }
        yield return null;
    }

    IEnumerator InitCardItemInGame()
    {
        foreach (MonsterData monsterData in GameData.instance.listMonsterDataInGame)
        {
            CardItem cardItem = GameObject.Instantiate(CardItemPrefab, Vector3.zero, Quaternion.identity).GetComponent<CardItem>();
            cardItem.gameObject.SetActive(false);
            cardItem.MonsterCardData = monsterData;
            listCardItem.Add(cardItem);
        }
        yield return null;
    }

    IEnumerator InitCardInventory()
    {
        foreach (CardItem cardItem in listCardItem)
        {
            CardInInventory card = GameObject.Instantiate(CardInInventoryPrefab, Vector3.zero, Quaternion.identity).GetComponent<CardInInventory>();
            card.gameObject.SetActive(false);
            card.CardItem = cardItem;
            listCardInInventory.Add(card);
        }
        yield return null;
    }
    #endregion

    #region Load Data to UI
    public IEnumerator LoadDeckItem(GameObject parent)
    {
        foreach (DeckItem deckItem in listDeckItem)
        {
            deckItem.gameObject.SetActive(true);
            deckItem.transform.parent = parent.transform;
            deckItem.transform.localScale = new Vector3(1f, 1f, 1f);
        }
        yield return null;
    }

    //public IEnumerator LoadCardItem(GameObject parent)
    //{
    //    foreach (CardItem cardItem in listCardItem)
    //    {
    //        cardItem.gameObject.SetActive(true);
    //        cardItem.transform.parent = parent.transform;
    //        cardItem.transform.localScale = new Vector3(1f, 1f, 1f);
    //    }
    //    yield return null;
    //}

    public IEnumerator LoadCardInInventory(GameObject parent)
    {
        foreach (CardInInventory card in listCardInInventory)
        {
            card.gameObject.SetActive(true);
            card.transform.parent = parent.transform;
            card.transform.localScale = new Vector3(1f, 1f, 1f);
        }
        yield return null;
    }
    #endregion

}
