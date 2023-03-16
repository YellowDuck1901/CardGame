using Assets.GameComponent.UI.CreateDeck.UI.Script;
using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using WebSocketSharp;

public class GameData : MonoBehaviour
{
    public static GameData instance;

    [Header("Manager Data")]
    //list monster data form resource
    public List<MonsterData> listMonsterDataInGame = new List<MonsterData>();

    ///list card id of user, get it form playfab
    public List<string> listCard = new List<string>();

    //list deck of user, get in form playfab
    public List<MonsterData> listMonsterDataUser = new List<MonsterData>();

    public ListDeck listDeck;

    public List<CardItem> listCardItem = new List<CardItem>(); 
    public List<DeckItem> listDeckItem = new List<DeckItem>();
    public List<PackItem> listPackItem= new List<PackItem>(); //list object
    public List<Data_Pack> listPackData = new List<Data_Pack>(); //list instance


    public List<CardInInventory> listCardInInventory = new List<CardInInventory>();
    public List<CardInDeckPack> listCardInDeckPack = new List<CardInDeckPack>();

    public DeckItem selectDeck;

    public int virtualMoneyData;
    public int elo;
    private bool triggerLoadingGameProcess = false;

    [Header("Prefab")]
    [SerializeField] GameObject MonsterCardPrefFab;
    [SerializeField] GameObject DeckItemPrefFab;
    [SerializeField] GameObject CardItemPrefab;
    [SerializeField] GameObject CardInInventoryPrefab;
    [SerializeField] GameObject cardInDeckPackPrefab;
    [SerializeField] GameObject packPrefab;

    [Header("State")]
    [HideInInspector] public bool dataSend = false;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (instance != null && instance != this)
        {
            Debug.LogError("MonsterDataManager have 2");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
    }


    public IEnumerator LoadingGameProcess()
    {
        print("Loading Game Process");
        print("=====================================================================");

        UIManager.instance.TurnOnLoadingScene();

        #region Get Data
        //load list deck 
        PlayFabAuth.instance.GetUserData("Decks", GetListDeck);

        //load monster card data of game || listMonsterDataInGame
        yield return StartCoroutine(GetMonsterDatasFormResoure());

        //load list card id of player || listCardId
        yield return StartCoroutine(PlayFabAuth.instance.GetCards());

        //load user monster data
        yield return StartCoroutine(GetMonsterDataPlayer());

        //load store
        yield return StartCoroutine(PlayFabAuth.instance.GetStores(cataLog: "Card", storeId: "BS1"));

        ////order pack
        //yield return StartCoroutine(PlayFabAuth.instance.BuyPacks(catalog: "Card", storeId: "BS1", new List<ItemPurchaseRequest>()
        //{
        //    new ItemPurchaseRequest() {ItemId = "BundleTest", Quantity = 1}
        //}, currency: "MC"));


        #endregion

        #region Init GameObject

        //Init GameObject Deck Item
        yield return StartCoroutine(InitDeckItem());


        //Init GameObject Card Item
        yield return StartCoroutine(InitCardItemInGame());


        //Init GameObject Card In Inventory
        yield return StartCoroutine(InitCardInventory());

        //INIT PACK
        yield return StartCoroutine(InitCardInPack(listPackData));
        #endregion

        //Load Cards of user to Inventory
        yield return StartCoroutine(LoadingCardItemInInventory());

        yield return StartCoroutine(LoadVirtualMoney());
        while (true)
        {
            if (PhotonNetwork.InLobby)
            {
                UIManager.instance.TurnOnLoadingScene();
                UIManager.instance.TurnOnHomeScene();
                break;
            }
            yield return null;
        }
        print("=====================================================================");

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
                listMonsterDataInGame = MonsterDatas.ToList();
                break;
            }
            yield return null;
        }
    }

    IEnumerator GetMonsterDataPlayer()
    {
        listMonsterDataUser.Clear();
        foreach (string card in listCard)
        {
            print(card);
            string id = card.Split(':')[0];
            MonsterData data = listMonsterDataInGame.First(a => a.id.Equals(id));
            if (data != null) listMonsterDataUser.Add(data);
        }

        yield return null;
    }

    public void GetListDeck(string json)
    {
        listDeck = JsonUtility.FromJson<ListDeck>(json);
        print("Number Desk: " + listDeck.listDeck.Length);
        foreach (Data_Deck data in listDeck.listDeck)
        {
            data.setListCardItem();
        }
    }

    public IEnumerator LoadingCardItemInInventory()
    {
        foreach (string str in listCard)
        {
            string[] arr= str.Split(':');
            string id = arr[0];
            int amount = Int32.Parse(arr[1]);
            CardItem item = listCardItem.Single(a => a.MonsterCardData.id.Equals(id));
            CardInInventory card = listCardInInventory.Single(a => a.CardItem.MonsterCardData.id.Equals(id));
            item.amount = amount;
            card.NumberCard = amount;
        }
        print("CARD AMOUNT: " + listCard.Count());

        yield return null;
    }

    public int getNumberCardInDeck()
    {
        int count = 0;
        List<CardInDeckPack> list = GameData.instance.listCardInDeckPack;
        if (list.Count > 0)
        {
            foreach (CardInDeckPack card in GameData.instance.listCardInDeckPack)
            {
                count += card.NumberCard;
            }
        }
        return count;
    }
    #endregion

    #region Inint Function
    public IEnumerator InitDeckItem()
    {
        print("LoadingGameObjectDeck");

        UnLoadListDeckItem();

        foreach (Data_Deck data in listDeck.listDeck)
        {
            DeckItem deckItem = GameObject.Instantiate(DeckItemPrefFab, Vector3.zero, Quaternion.identity).GetComponent<DeckItem>();
            deckItem.gameObject.SetActive(false);
            deckItem.Data = data;
            listDeckItem.Add(deckItem);
        }
        yield return null;
    }


    public IEnumerator InitCardItemInGame()
    {
        UnLoadListCardItem();
        foreach (MonsterData monsterData in GameData.instance.listMonsterDataInGame)
        {
            CardItem cardItem = GameObject.Instantiate(CardItemPrefab, Vector3.zero, Quaternion.identity).GetComponent<CardItem>();
            cardItem.gameObject.SetActive(false);
            cardItem.MonsterCardData = monsterData;
            listCardItem.Add(cardItem);
        }
        yield return null;
    }

    public IEnumerator InitCardInventory()
    {
        UnLoadListCardInventory();
        foreach (CardItem cardItem in listCardItem)
        {
            CardInInventory card = GameObject.Instantiate(CardInInventoryPrefab, Vector3.zero, Quaternion.identity).GetComponent<CardInInventory>();
            card.gameObject.SetActive(false);
            card.CardItem = cardItem;
            listCardInInventory.Add(card);
        }
        yield return null;
    }

    public IEnumerator InitCardInDeckPack(List<string> listCardID)
    {
        foreach (string cardID in listCardID)
        {
            string[] arr = cardID.Split(":");
            string id = arr[0];
            string amount = arr[1];

            CardInDeckPack card = GameObject.Instantiate(cardInDeckPackPrefab, Vector3.zero, Quaternion.identity).GetComponent<CardInDeckPack>();
            card.gameObject.SetActive(false);
            card.CardItem = listCardItem.Single(a => a.MonsterCardData.id.Equals(id));
            card.NumberCard = Int32.Parse(amount);
            listCardInDeckPack.Add(card);
        }
        yield return null;
    }

    public IEnumerator InitCardInPack(List<Data_Pack> packData)
    {
        Debug.Log("START INIT PACK");
        UnLoadListPackItem();
        foreach (Data_Pack item in packData)
        {
            Debug.Log("PACK ITEMS");
            PackItem pack = GameObject.Instantiate(packPrefab, Vector3.zero, Quaternion.identity).GetComponent<PackItem>();
            pack.ID = item.id;
            pack.gameObject.SetActive(false);
            listPackItem.Add(pack);
            Debug.Log("END PACK ITEMS");
        }
        Debug.Log("END INIT PACK");

        yield return null;
    }
    #endregion

    #region Load Data to UI
    public IEnumerator LoadDeckItem(GameObject parent)
    {
        print("LoadDeckItem");
        foreach (DeckItem deckItem in listDeckItem)
        {
            deckItem.gameObject.SetActive(true);
            deckItem.transform.parent = parent.transform;
            deckItem.transform.localScale = new Vector3(1f, 1f, 1f);
        }
        yield return null;
    }

    public IEnumerator LoadCardInInventory(GameObject parent)
    {
        foreach (CardInInventory card in listCardInInventory)
        {
            card.gameObject.SetActive(true);
            card.transform.parent = parent.transform;
            card.transform.localScale = new Vector3(1f, 1f, 1f);

            //number card
            CardInDeckPack cardInDeckPack = listCardInDeckPack.SingleOrDefault(a => a.CardItem == card.CardItem);
            if(cardInDeckPack != null)
            {
                card.NumberCard = card.CardItem.amount - cardInDeckPack.NumberCard;
            }
            else
            {
                card.NumberCard = card.CardItem.amount;
            }

        }
        yield return null;
    }

    public IEnumerator LoadPack(GameObject parent)
    {
        Debug.Log("START LOAD PACK");
        foreach(PackItem item in listPackItem)
        {
            Debug.Log("ITEM ID: " + item.ID);
            if(item.gameObject == null)
            {
                Debug.Log("GAME OBJECT NULL");
            }
            item.gameObject.SetActive(true);
            item.transform.parent = parent.transform;
            item.transform.localScale = new Vector3(1f, 1f, 1f);

        }
        Debug.Log("END LOAD PACK");
        yield return null;
    }

    public IEnumerator LoadCardCollection(GameObject parent)
    {
        foreach (CardInInventory card in listCardInInventory)
        {
            card.gameObject.SetActive(true);
            card.transform.parent = parent.transform;
            card.transform.localScale = new Vector3(1f, 1f, 1f);
            //numer card
            card.NumberCard = card.CardItem.amount;
        }
        yield return null;
    }

    public IEnumerator LoadCardInDeckPack(GameObject parent)
    {
        foreach (CardInDeckPack card in listCardInDeckPack)
        {
            card.gameObject.SetActive(true);
            card.transform.parent = parent.transform;
            card.transform.localScale = new Vector3(1f, 1f, 1f);
        }
        yield return null;
    }
    public IEnumerator LoadVirtualMoney()
    {
        print("LOAD MONEY");
       yield return StartCoroutine(PlayFabAuth.instance.GetVirtualCurrency());
        UIManager.instance.VirtualMoneyHome = this.virtualMoneyData.ToString();
        UIManager.instance.VirtualMoneyStore = this.virtualMoneyData.ToString();
        print("END LOAD MONEY");
        yield return null;
    }

    #endregion

    #region UnLoad Data 
    public void UnLoadListDeckItem()
    {
        if (listDeckItem.Count > 0)
        {
            if (listDeckItem[0] == null)
            {
                listDeckItem.Clear();
            }
            else
            {
                foreach (DeckItem data in listDeckItem)
                {
                    Destroy(data.gameObject);
                }
                listDeckItem.Clear();
            }
        }
    }
    public void UnLoadListCardInventory()
    {
        if (listCardInInventory.Count > 0)
        {

            if (listCardInInventory[0] == null)
            {
                listCardInInventory.Clear();
            }
            else
            {
                foreach (CardInInventory data in listCardInInventory)
                {
                    Destroy(data.gameObject);
                }
                listCardInInventory.Clear();
            }
        }
    }

    public void UnLoadCardInDeckPack()
    {
        if (listCardInDeckPack.Count > 0)
        {
            foreach (CardInDeckPack data in listCardInDeckPack)
            {
                Destroy(data.gameObject);
            }
            listCardInDeckPack.Clear();
        }
    }

    public void UnLoadListCardItem()
    {
        if (listCardItem.Count > 0)
        {

            if (listCardItem[0] == null)
            {
                listCardItem.Clear();
            }
            else
            {
                foreach (CardItem data in listCardItem)
                {
                    Destroy(data.gameObject);
                }
                listCardItem.Clear();
            }
        }
    }

    public void UnLoadListPackItem()
    {
        if (listPackItem.Count > 0)
        {

            if (listPackItem[0] == null)
            {
                listPackItem.Clear();
            }
            else
            {
                foreach (PackItem data in listPackItem)
                {
                    Destroy(data.gameObject);
                }
                listPackItem.Clear();
            }
        }
    }


    #endregion

    #region Scene Manager
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnLoaded;

    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnLoaded;

    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("LoadScene: " + scene.name);
        if (scene.name.Equals("Home"))
        {
            StartCoroutine(LoadingGameProcess());
        }
    }

    void OnSceneUnLoaded(Scene scene)
    {
        Debug.Log("UnScene: " + scene.name);
        if (scene.name.Equals("Match"))
        {
            print("===================DDDDDDDDDDD+++++++++++++++");
            
        }
    }
    #endregion
}
