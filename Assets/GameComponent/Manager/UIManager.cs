using Assets.GameComponent.UI.CreateDeck.UI.Script;
using ExitGames.Client.Photon.StructWrapping;
using PlayFab.ClientModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum SceneType
{
    Home, Loading, Play, Store,  Collection, CollectionDecks, CollectionCards, CreateDeck
}

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    /// <summary>
    /// Each Variable bellow is present to one scene in game.
    /// Data type is List<GameObject> support to store list GameObject in that scene.
    /// </summary>
    [Header("Scene")]
    [Space(5)]
    [SerializeField] private List<GameObject> HomeScene;
    [SerializeField] private List<GameObject> LoadingScene;
    [SerializeField] private List<GameObject> PlayScene;
    [SerializeField] private List<GameObject> CollectionScene;
    [SerializeField] private List<GameObject> Collection_DecksScene;
    [SerializeField] private List<GameObject> Collection_CardsScene;
    [SerializeField] private List<GameObject> StoreScene;
    [SerializeField] private List<GameObject> CreateDeckScene;
    [Space(10)]

    /// <summary>
    /// Parent GameObject is GameObject which store list children GameObject
    /// Variable bellow use for case you need load list gameobject into parent GameObject
    /// EX: Load list Card into CollectionCard
    /// </summary>
    [Header("Parent GameObject")]
    [Space(5)]
    [SerializeField] GameObject CollectionDeck;
    [SerializeField] GameObject CollectionCard;
    [SerializeField] GameObject DeckPack;
    [SerializeField] GameObject CardInventory;
    [SerializeField] GameObject CollectionPack;
    //Play scene
    [SerializeField] GameObject CollectionDeck_PlayScene;
    [SerializeField] GameObject SelectFrame;

    [SerializeField] GameObject PopupPackDetailed;
    [Space(10)]

    /// <summary>
    /// Variables bellow will be updated one or more times in game
    /// </summary>
    [Header("Loading Data")]
    [Space(5)]
    //Create Card Scene
    [SerializeField] TextMeshProUGUI numberCardInDeck;
    [SerializeField] TMP_InputField deckName;
    [SerializeField] TextMeshProUGUI elo;
    [SerializeField] TextMeshProUGUI waitingTime;
    [SerializeField] TextMeshProUGUI virtualMoneyHome;
    [SerializeField] TextMeshProUGUI virtualMoneyStore;

    [Space(10)]

    [Header("Button Event")]
    [Space(5)]
    //switch Scene Button
    [SerializeField] Button home;
    [SerializeField] Button play;
    [SerializeField] Button collection;
    [SerializeField] Button store;
    [SerializeField] Button collectionDecks;
    [SerializeField] Button collectionCards;
    [SerializeField] Button createDeck;
    [SerializeField] Button back;

    //Action Button
    [SerializeField] Button ACT_SaveDeck;
    [SerializeField] Button ACT_DeleteDeck;
    [SerializeField] Button ACT_NormalMode;
    [SerializeField] Button ACT_RankedMode;
    [SerializeField] Button ACT_Play;
    [SerializeField] Button ACT_Buy;
    [SerializeField] Button ACT_Cancel;

    [SerializeField] Button ACT_FindMatch;
    [SerializeField] Button ACT_AcceptMatch;
    [SerializeField] Button ACT_DeclineMatch;
    [SerializeField] Button ACT_LeaveRoom;
    [SerializeField] Button ACT_StopFind;

    [Space(10)]
    [Header("Scene State")]
    [Space(5)]

    /// <summary>
    /// Store state which scene is active
    /// </summary>
    public bool isHome;
    public bool isLoading;
    public bool isPlay;
    public bool isCollection;
    public bool isCollection_Decks;
    public bool isCollection_Cards;
    public bool isStore;
    public bool isCreateDeck;


    [Space(10)]
    [Header("Notification UI")]
    [Space(5)]
    [SerializeField] Outline selectCardOutLine;
    /// <summary>
    /// Store Last Scene Name and Present Scene Name
    /// </summary>
    SceneType lastScence;
    SceneType presentScene;

    private void Awake()
    {
        //DontDestroyOnLoad(gameObject);

        if (instance != null && instance != this)
        {
            Debug.LogError("UIManager have 2");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {

        if (SceneManager.GetActiveScene().name.Equals("Home"))
        {
            isHome = isLoading = isPlay = isCollection = isCollection_Decks = isCollection_Cards = isStore = isCreateDeck = false;

            #region Register Event Load Data
            this.RegisterListener(EventID.OnChangeDeckName, (param) => LoadDeckName());
            this.RegisterListener(EventID.OnChangeNumberCardInDeck, (param) => LoadNumberCardInDeck((int)param));
            #endregion

            #region Add Button Event
            home.onClick.AddListener(() => TurnOnHomeScene());
            play.onClick.AddListener(() => TurnOnPlayScene());
            collection.onClick.AddListener(() => TurnOnCollectionScene());
            store.onClick.AddListener(() => TurnOnStoreScene());
            collectionDecks.onClick.AddListener(() => TurnOnCollectionDeckScene());
            collectionCards.onClick.AddListener(() => TurnOnCollectionCardScene());
            createDeck.onClick.AddListener(() => TurnOnCreateDeckScene());
            back.onClick.AddListener(() => TurnOnBackScene());
            ACT_DeleteDeck.onClick.AddListener(() => StartCoroutine(CollectionManager.instance.DeleteDeck()));
            ACT_Buy.onClick.AddListener(() =>
            {
                print("click to buy");
                StartCoroutine(PlayFabAuth.instance.BuyPacks("Card", "BS1", GameData.instance.itemPurchaseRequests, "MC"));
                PopupPackDetailed.SetActive(false);
            });
            ACT_Cancel.onClick.AddListener(() => PopupPackDetailed.SetActive(false));


            //ACT_NormalMode.onClick.AddListener(() => OnClickNormalMode());
            //ACT_RankedMode.onClick.AddListener(() => OnClickRankedMode());
            //ACT_FindMatch.onClick.AddListener(() => OnClickFindMatch());
            //ACT_AcceptMatch.onClick.AddListener(() => OnClickAcceptMatch());
            //ACT_DeclinetMatch.onClick.AddListener(() => OnClickDeclineMatch());
            //ACT_StopFind.onClick.AddListener(() => OnClickDeclineMatch());

            //OnClickNormalMode();
            //EventSystem.current.SetSelectedGameObject(null);
            //EventSystem.current.SetSelectedGameObject(buttonNormalMode.gameObject);
            #endregion
        }
    }


    /// <summary>
    /// Turn On/Off specific Sence
    /// </summary>
    /// <param name="type"></param>
    /// <param name="turn"></param>
    private void TurnOn(SceneType type, bool turn)
    {
        print("TURNON");
        switch (type)
        {
            case SceneType.Home:
                if(isHome ^ turn)
                {
                    if (turn) {
                        TurnOffSceneAlreadyShow();
                        // LOAD MONEY VIRTUAL
                        
                    } 
                    isHome = turn;
                   
                    foreach (GameObject obj in HomeScene)
                    {
                        obj.SetActive(turn);
                    }
                }

                if (isHome)
                {
                    lastScence = presentScene;
                    presentScene = SceneType.Home;
                }
                break;
            case SceneType.Loading:
                if(isLoading ^ turn)
                {
                    if (turn) TurnOffSceneAlreadyShow();
                    print("loading :" + turn);

                    isLoading = turn;
                    foreach (GameObject obj in LoadingScene)
                    {
                        obj.SetActive(turn);
                    }
                }

                if (isLoading)
                {
                    lastScence = presentScene;
                    presentScene = SceneType.Loading;
                }
                break;
            case SceneType.Play:
                if (isPlay ^ turn)
                {
                    if (turn)
                    {
                        StartCoroutine(GameData.instance.LoadDeckItems(CollectionDeck_PlayScene));
                        GameData.instance.UnLoadCardInDeckPack();
                        TurnOffSceneAlreadyShow();
                    }
                    isPlay = turn;
                    foreach (GameObject obj in PlayScene)
                    {
                        obj.SetActive(turn);
                    }
                }

                if (isPlay)
                {
                    lastScence = presentScene;
                    presentScene = SceneType.Play;
                }
                break;
            case SceneType.Collection:

                if(isCollection ^ turn)
                {
                    if (turn) TurnOffSceneAlreadyShow();
                    isCollection = turn;
                    foreach (GameObject obj in CollectionScene)
                    {
                        obj.SetActive(turn);
                    }
                }

                if (isCollection)
                {
                    lastScence = presentScene;
                    presentScene = SceneType.Collection;
                }
                break;
            case SceneType.CollectionDecks:
                if(isCollection_Decks ^ turn)
                {
                    if (turn)
                    {
                        StartCoroutine(GameData.instance.LoadDeckItems(CollectionDeck));
                        GameData.instance.UnLoadCardInDeckPack();
                        TurnOffSceneAlreadyShow();
                    }
                    isCollection_Decks = turn;
                    foreach (GameObject obj in Collection_DecksScene)
                    {
                        obj.SetActive(turn);
                    }
                }
               
                if (isCollection_Decks)
                {
                    lastScence = presentScene;
                    presentScene = SceneType.CollectionDecks;
                }
                break;
            case SceneType.CollectionCards:

                if(isCollection_Cards ^ turn)
                {
                    if (turn)
                    {
                        StartCoroutine(GameData.instance.LoadCardCollection(CollectionCard));
                        TurnOffSceneAlreadyShow();
                    }
                    isCollection_Cards = turn;
                    foreach (GameObject obj in Collection_CardsScene)
                    {
                        obj.SetActive(turn);
                    }
                }

                if (isCollection_Cards)
                {
                    lastScence = presentScene;
                    presentScene = SceneType.CollectionCards;
                }
                break;
            case SceneType.Store:

                if (isStore ^ turn)
                {
                    if (turn)
                    {
                        StartCoroutine(GameData.instance.LoadPack(CollectionPack));
                        TurnOffSceneAlreadyShow();
                    }
                    isStore = turn;
                    foreach (GameObject obj in StoreScene)
                    {
                        if(obj.name != "Popup_PackDetail")
                        {
                            obj.SetActive(turn);
                        }
                    }
                }
         
                if (isStore)
                {
                    lastScence = presentScene;
                    presentScene = SceneType.Store;
                }
                break;
            case SceneType.CreateDeck:

                if(isCreateDeck ^ turn)
                {
                    if (turn)
                    {
                        //reset deck name
                        LoadDeckName();
                        StartCoroutine(GameData.instance.LoadCardInDeckPack(DeckPack));

                        StartCoroutine(GameData.instance.LoadCardInInventoryUser(CardInventory));
                        LoadNumberCardInDeck(GameData.instance.getNumberCardInDeck());
                        TurnOffSceneAlreadyShow();
                    }
                    isCreateDeck = turn;
                    foreach (GameObject obj in CreateDeckScene)
                    {
                        obj.SetActive(turn);
                    }
                }

                if (isCreateDeck)
                {
                    lastScence = presentScene;
                    presentScene = SceneType.CreateDeck;
                }

                break;
            default:
                Debug.LogError("Can't find Scene");
                break;
            
        }
    }

    /// <summary>
    /// Turn Off Scene already show
    /// </summary>
    private void TurnOffSceneAlreadyShow()
    {
        if (isLoading)
        {
            print("dm true");
            TurnOn(SceneType.Loading, false);
        }

        if (isHome)
        {
            TurnOn(SceneType.Home, false);
        }

        if (isPlay)
        {
            TurnOn(SceneType.Play, false);
        }

        if (isStore)
        {
            TurnOn(SceneType.Store, false);
        }

        if (isCreateDeck)
        {
            TurnOn(SceneType.CreateDeck, false);
        }

        if (isCollection)
        {
            TurnOn(SceneType.Collection, false);
        }

        if (isCollection_Cards)
        {
            TurnOn(SceneType.CollectionCards, false);
        }

        if (isCollection_Decks)
        {
            TurnOn(SceneType.CollectionDecks, false);
        }
    }

    public void ShowPopupPackDetailed(PackItem item)
    {
        GameData.instance.itemPurchaseRequests.Clear();
        GameData.instance.itemPurchaseRequests.Add(new PlayFab.ClientModels.ItemPurchaseRequest()
        {
            ItemId = item.ID, Quantity = 1
        });
        var popup = PopupPackDetailed.GetComponent<popupDetail>();
        PopupPackDetailed.SetActive(true);
        print("show popup");
        print("GameData.instance.listPackData: " + GameData.instance.listPackData.Count);
        var packData = GameData.instance.listPackData.Find(i => i.id == item.ID);
        Dictionary<string, int> dic = new Dictionary<string, int>();
        foreach(var key in packData.dropTableId)
        {
            if (dic.ContainsKey(key))
            {
                dic[key]++;
            }
            else
            {
                dic.Add(key, 1);
            }
        }

        print($"popup dic count: {dic.Count}");
        popup.descriptionPack.text = string.Join("\n", dic.Select(x => $"{x.Key} : {x.Value}x"));
        popup.descriptionPack.text += "\n";

        print("droptableinfor count: " + GameData.instance.dropTableInforList.Count);
        var matchingItems = GameData.instance.dropTableInforList.Where(x => dic.ContainsKey(x.id)); // get the items from the list that have the same id as the keys in dic
        popup.descriptionPack.text += string.Join("\n", matchingItems.Select(item=> $"{item.id}: {item.ItemsToString()}" )); // append the items to the text
        print("pack data items" + packData.cardItemsId.Count);

        print("pack data items" + packData.cardItemsId.Count);
    }

    #region Switch Scene Function
    public void TurnOnBackScene()
    {
        print(lastScence);
        TurnOn(lastScence, true);
    }
    public void TurnOnHomeScene()
    {
        TurnOn(SceneType.Home, true);
    }

    public void TurnOnLoadingScene()
    {
        TurnOn(SceneType.Loading, true);
    }

    public void TurnOnPlayScene()
    {
        TurnOn(SceneType.Play, true);
    }
    public void TurnOnCollectionScene()
    {
        TurnOn(SceneType.Collection, true);
    }
    public void TurnOnCollectionDeckScene()
    {
        TurnOn(SceneType.CollectionDecks, true);
    }

    public void TurnOnCollectionCardScene()
    {
        TurnOn(SceneType.CollectionCards, true);
        
    }
    public void TurnOnCreateDeckScene()
    {
        TurnOn(SceneType.CreateDeck, true);
        ACT_SaveDeck.onClick.RemoveAllListeners();
        ACT_SaveDeck.onClick.AddListener(() => StartCoroutine(CollectionManager.instance.CreateDeck()));
    }
    public void TurnOnUpdateDeckScene()
    {
        TurnOn(SceneType.CreateDeck, true);
        ACT_SaveDeck.onClick.RemoveAllListeners();
        ACT_SaveDeck.onClick.AddListener(() => StartCoroutine(CollectionManager.instance.UpdateDeck()));
       
    }

    public void TurnOnStoreScene()
    {
        TurnOn(SceneType.Store, true);
    }

    #endregion

    #region LoadDataFunction
    public IEnumerator LoadVirtualMoney()
    {
        print("LOAD MONEY");
        yield return StartCoroutine(PlayFabAuth.instance.GetVirtualCurrency());
        VirtualMoneyHome = PlayerHomeScene.instance.Coin.ToString();
        VirtualMoneyStore = PlayerHomeScene.instance.Coin.ToString();
        print("END LOAD MONEY");
        yield return null;
    }

    //public IEnumerator LoadElo()
    //{
    //    yield return StartCoroutine(PlayFabAuth.instance.GetElo());
    //    Elo = PlayerHomeScene.instance.Elo.ToString();
    //    yield return null;
    //}

    public void LoadNumberCardInDeck(int amount)
    {
        numberCardInDeck.text = "Deck: "+ amount + "/" + CollectionManager.instance.LimitNumberCardInDeck;
    }

    public void LoadDeckName()
    {
        if(GameData.instance.selectDeck != null)
        deckName.text = GameData.instance.selectDeck.Data.deckName;
    }

    public void LoadSeletedDeck(Transform deck)
    {
        if (SelectFrame.transform.childCount == 0)
        {
            deck.parent = SelectFrame.transform;
            GameData.instance.selectDeck = deck.gameObject.GetComponent<DeckItem>();
        }
        else if (SelectFrame.transform.childCount == 1)
        {
            //get children form select frame
            DeckItem deckItemChildren = SelectFrame.GetComponentInChildren<DeckItem>();

            //click deckItem in select frame
            if(deckItemChildren.transform == deck.transform) 
            {
                deck.parent = CollectionDeck_PlayScene.transform;
                GameData.instance.selectDeck = null;
            }
            else
            {
                deckItemChildren.transform.parent = CollectionDeck_PlayScene.transform;
                deck.parent = SelectFrame.transform;
                GameData.instance.selectDeck = deck.gameObject.GetComponent<DeckItem>();
            }
        }
    }
    #endregion

    #region Get Set
    public string DeckName
    {
        get { return deckName.text; }
        private set { this.deckName.text = value;}
    }

    string Elo
    {
        get { return elo.text; }
        set { this.elo.text ="Elo: "+ value; }
    }

    public string NumberCardInDeck
    {
        get { return numberCardInDeck.text; }
        private set { this.numberCardInDeck.text = value; }
    }

    string VirtualMoneyHome
    {
        get { return virtualMoneyHome.text;}
         set { this.virtualMoneyHome.text = value;}
    }

     string VirtualMoneyStore
    {
        get { return virtualMoneyStore.text; }
        set { this.virtualMoneyStore.text = value; }
    }
    public Outline SeletedDeckOutline
    {
        get { return selectCardOutLine; }
    }

    //ACT_NormalMode.onClick.AddListener(() => OnClickNormalMode());
    //        ACT_RankedMode.onClick.AddListener(() => OnClickRankedMode());
    //        ACT_FindMatch.onClick.AddListener(() => OnClickFindMatch());
    //        ACT_AcceptMatch.onClick.AddListener(() => OnClickAcceptMatch());
    //        ACT_DeclinetMatch.onClick.AddListener(() => OnClickDeclineMatch());
    //        ACT_StopFind.onClick.AddListener(() => OnClickDeclineMatch());
    public Button Button_NormalMode
    {
        get { return ACT_NormalMode; }
    }

    public Button Button_RankedMode
    {
        get { return ACT_RankedMode; }
    }

    public Button Button_FindMatch
    {
        get { return ACT_FindMatch; }
    }

    public Button Button_AcceptMatch
    {
        get { return ACT_AcceptMatch; }
    }

    public Button Button_DelineMatch
    {
        get { return ACT_DeclineMatch; }
    }

    public Button Button_StopFind
    {
        get { return ACT_StopFind; }
    }
    #endregion

    #region Notification UI Function
    public IEnumerator TurnOutline(Outline outline,float timedelay,float times)
    {
        for(int i = 0; i< times; i++)
        {
            outline.enabled = true;
            yield return new WaitForSeconds(timedelay);
            outline.enabled = false;
            yield return new WaitForSeconds(timedelay);
        }
    }


    public void UI_FindMatch(bool enable)
    {
        if (enable)
        {
            ACT_FindMatch.gameObject.SetActive(true);
            ACT_FindMatch.interactable = true;
        }
        else
        {
            ACT_FindMatch.gameObject.SetActive(false);
            ACT_FindMatch.interactable = false;
        }
    }

    public void UI_WaitingOppenent(bool enable)
    {
        if (enable)
        {
            ACT_StopFind.gameObject.SetActive(true);
            ACT_StopFind.interactable = true;

        }
        else
        {
            ACT_StopFind.gameObject.SetActive(false);
            ACT_StopFind.interactable = false;

        }
    }

    public void UI_ConfirmMatchmaking(bool enable)
    {
        if (enable)
        {
            ACT_AcceptMatch.gameObject.SetActive(true);
            ACT_DeclineMatch.gameObject.SetActive(true);
        }
        else
        {
            ACT_AcceptMatch.gameObject.SetActive(false);
            ACT_DeclineMatch.gameObject.SetActive(false);
        }
    }

    public void UI_StartMatch(bool enable)
    {
        ///////////
    }
    #endregion


}
