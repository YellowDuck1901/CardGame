using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public enum SceneType
{
    Home, Loading, Play, Store,  Collection, CollectionDecks, CollectionCards, CreateDeck
}

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("Scene")]
    [SerializeField] private List<GameObject> HomeScene;
    [SerializeField] private List<GameObject> LoadingScene;
    [SerializeField] private List<GameObject> PlayScene;
    [SerializeField] private List<GameObject> CollectionScene;
    [SerializeField] private List<GameObject> Collection_DecksScene;
    [SerializeField] private List<GameObject> Collection_CardsScene;
    [SerializeField] private List<GameObject> StoreScene;
    [SerializeField] private List<GameObject> CreateDeckScene;


    [Header("Parent Tranform")]
    [SerializeField] GameObject CollectionDeck;
    [SerializeField] GameObject CollectionCard;
    [SerializeField] GameObject DeckPack;
    [SerializeField] GameObject CardInventory;

    public bool isHome, isLoading, isPlay, isCollection, isCollection_Decks, isCollection_Cards, isStore, isCreateDeck;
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

        isHome = isLoading = isPlay = isCollection = isCollection_Decks = isCollection_Cards = isStore = isCreateDeck = false;
    }

    #region Onclick Function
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
        StartCoroutine(GameData.instance.LoadDeckItem(CollectionDeck));
    }

    public void TurnOnCollectionCardScene()
    {
        TurnOn(SceneType.CollectionCards, true);
        StartCoroutine(GameData.instance.LoadCardInInventory(CollectionCard));
    }
    public void TurnOnCreateDeckScene()
    {
        TurnOn(SceneType.CreateDeck, true);
        StartCoroutine(GameData.instance.LoadCardInInventory(CardInventory));

    }

    public void TurnOnStoreScene()
    {
        TurnOn(SceneType.Store, true);
    }

    #endregion
    public void TurnOn(SceneType type, bool turn)
    {
        print(type + ": " + turn);

        switch (type)
        {
            case SceneType.Home:
                if (!isHome)
                {
                    if (turn)
                        TurnOffSceneAlreadyShow();

                }

                isHome = turn;
                foreach (GameObject obj in HomeScene)
                {
                    obj.SetActive(turn);
                }

                break;
            case SceneType.Loading:
                if (!isLoading)
                {
                    if (turn)
                        TurnOffSceneAlreadyShow();
                }

                isLoading = turn;
                foreach (GameObject obj in LoadingScene)
                {
                    obj.SetActive(turn);
                }
                break;
            case SceneType.Play:
                if (!isPlay)
                {
                    if (turn)
                        TurnOffSceneAlreadyShow();
                }
                isPlay = turn;
                foreach (GameObject obj in PlayScene)
                {
                    obj.SetActive(turn);
                }

                break;
            case SceneType.Collection:
                if (!isCollection)
                {
                    if (turn)
                        TurnOffSceneAlreadyShow();
                }
                isCollection = turn;
                foreach (GameObject obj in CollectionScene)
                {
                    obj.SetActive(turn);
                }

                break;
            case SceneType.CollectionDecks:
                if (!isCollection_Decks)
                {
                    if (turn)
                        TurnOffSceneAlreadyShow();
                }
                isCollection_Decks = turn;
                foreach (GameObject obj in Collection_DecksScene)
                {
                    obj.SetActive(turn);
                }
                break;
            case SceneType.CollectionCards:
                if (!isCollection_Cards)
                {
                    if (turn)
                        TurnOffSceneAlreadyShow();
                }
                isCollection_Cards = turn;
                foreach (GameObject obj in Collection_CardsScene)
                {
                    obj.SetActive(turn);
                }
              
                break;
            case SceneType.Store:
                if (!isStore)
                {
                    if (turn)
                        TurnOffSceneAlreadyShow();
                }
                isStore = turn;
                foreach (GameObject obj in StoreScene)
                {
                    obj.SetActive(turn);
                }
               
                break;
            case SceneType.CreateDeck:
                if (!isCreateDeck)
                {
                    if (turn)
                        TurnOffSceneAlreadyShow();
                }
                isCreateDeck = turn;
                foreach (GameObject obj in CreateDeckScene)
                {
                    obj.SetActive(turn);
                }
                break;
            default:
                Debug.LogError("Can't find Scene");
                break;
            
        }
    }

    public void TurnOffSceneAlreadyShow()
    {
        if (isLoading)
        {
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
}
