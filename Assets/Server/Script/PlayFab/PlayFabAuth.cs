using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;
using System;
using PlayFab.EconomyModels;
using Unity.VisualScripting;
using System.Linq;
using System.Data;
using UnityEngine.Rendering.Universal;
using Assets.GameComponent.UI.CreateDeck.UI.Script;
using UnityEditor.VersionControl;
using UnityEngine.SceneManagement;
using System.Net.Mail;
using UnityEditor.PackageManager.Requests;
using Photon.Pun.Demo.PunBasics;

public class PlayFabAuth : MonoBehaviour
{
    public static PlayFabAuth instance;
  

    [Header("Login")]
    [SerializeField] private TMP_InputField loginUsername;
    [SerializeField] private TMP_InputField LoginPassword;
    [SerializeField] private TextMeshProUGUI LoginMessage;
    private bool isAuthenticated = false;

    [Space(10f)]
    [Header("Register")]
    [SerializeField] private TMP_InputField RegUsername;
    [SerializeField] private TMP_InputField RegPassword;
    [SerializeField] private TMP_InputField RegEmail;
    [SerializeField] private TextMeshProUGUI RegMessage;

    [Header("Recover")]
    [SerializeField] private TMP_InputField RecoverEmail;
    public Button loginButton;
    public Button registerButton;
    public Button Recovery;

    [Space(10f)]
    public MPManager mPManager;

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

    }

    #region orther
 
    #endregion

    #region Login-Register
    public void Login()
    {
        Debug.Log("Click LOGIn");
        LoginWithPlayFabRequest loginRequest = new LoginWithPlayFabRequest();
        loginRequest.Username = loginUsername.text;
        loginRequest.Password = LoginPassword.text;
        PlayFabClientAPI.LoginWithPlayFab(loginRequest,
            result =>
            {
                //account found 
                isAuthenticated = true;

                //connect
                mPManager.ConnectToMaster();
            },
            error =>
            {
                Debug.Log(error.GenerateErrorReport());
                isAuthenticated = false;
                LoginMessage.text = error.ErrorMessage;
                loginButton.interactable = true;
            }, null);
    
    }
    
      

    public void Register()
    {
        RegisterPlayFabUserRequest registerRequest = new RegisterPlayFabUserRequest();

        registerRequest.RequireBothUsernameAndEmail = true;

        registerRequest.Email = RegEmail.text;
        registerRequest.Username = RegUsername.text;
        registerRequest.Password = RegPassword.text;

        Debug.Log(registerRequest.Username);
        Debug.Log(registerRequest.Password);
        Debug.Log(registerRequest.Email);

        PlayFabClientAPI.RegisterPlayFabUser(registerRequest,
            result =>
            {
                RegMessage.text = "Register Success";
            },
            error =>
            {
                Debug.Log(error.GenerateErrorReport());
                registerButton.interactable = true; ;
                RegMessage.text = error.ErrorMessage;
            });
       
    }

    // new 
      public void RecoverUser()
    {
       SendAccountRecoveryEmailRequest request = new SendAccountRecoveryEmailRequest
        {
          Email= RecoverEmail.text,
          TitleId ="63D1C"
        };
        PlayFabClientAPI.SendAccountRecoveryEmail(request,
            result =>
            {
                RegMessage.text = "Send mail success";
            },
            error =>
            {
                Debug.Log(error.GenerateErrorReport());
                RegMessage.text = error.ErrorMessage;
            });
    }    
      

    #endregion

    #region Set-Get Player Data (Title)
    public IEnumerator SetUserData(string key, string value)
    {
        bool IsApiExecuting = true;
        PlayFabClientAPI.UpdateUserData(new UpdateUserDataRequest()
        {
            Data = new Dictionary<string, string>() {
            {key, value},
        },
            Permission = UserDataPermission.Public
        },
        result =>
            {
                Debug.Log("Successfully updated user data");
                IsApiExecuting = false;
            },
        error =>
        {
            Debug.Log("Got error setting user data Ancestor to Arthur");
            Debug.Log(error.GenerateErrorReport());
        });

        yield return new WaitUntil(() => !IsApiExecuting);

    }

    public IEnumerator GetUserData(string key, Action<string> action)
    {
        bool IsApiExecuting = true;
        PlayFabClientAPI.GetUserData(new GetUserDataRequest()
        {
        }, result =>
        {
            Debug.Log("Got user data:");
            if (result.Data == null || !result.Data.ContainsKey(key))
            {
                Debug.Log("No " + key);
            }
            else
            {
                string data = result.Data[key].Value;
                Debug.Log(key + ": " + data);
                action(data);
            }

            IsApiExecuting = false;

        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        yield return new WaitUntil(() => !IsApiExecuting);

    }
    #endregion

    #region Set-Get Data In Inventory
    public IEnumerator GetCards()
    {
        bool IsApiExecuting = true;

        GetUserInventoryRequest request = new GetUserInventoryRequest();
        List<string> listCard = new List<string>();
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            foreach (var item in result.Inventory)
            {
                if (item.CatalogVersion == "Card" && item.ItemClass == "Card")
                {
                    int numberCard = (int)item.RemainingUses;
                    listCard.Add(item.ItemId + ":" + numberCard);
                }
            }
            GameData.instance.listCard = listCard;
            IsApiExecuting = false;

        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        yield return new WaitUntil(() => !IsApiExecuting);
    }

    public IEnumerator GetElo()
    {
        bool IsApiExecuting = true;
        GetUserInventoryRequest request = new GetUserInventoryRequest() { };
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            ItemInstance item = result.Inventory.Single(a => a.CatalogVersion == "Reward" && a.ItemClass == "Elo");
            int elo = (int)item.RemainingUses;
            PlayerHomeScene.instance.Elo = elo;
            IsApiExecuting = false;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        yield return new WaitUntil(() => !IsApiExecuting);
    }

    public IEnumerator GetVirtualCurrency()
    {
        bool IsApiExecuting = true;
        GetUserInventoryRequest request = new GetUserInventoryRequest();
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            print("INVENTORY MONEY: " + result.VirtualCurrency["MC"]);
            PlayerHomeScene.instance.Coin = result.VirtualCurrency["MC"];
            IsApiExecuting = false;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
        yield return new WaitUntil(() => !IsApiExecuting);
    }

    #endregion

    #region Cloud Script

    public void AddItemsForNewPlayer(string playfabId)
    {
        var request = new ExecuteCloudScriptRequest
        {
            FunctionName = "Hello",
            FunctionParameter = new
            {
            }
        };
        PlayFabClientAPI.ExecuteCloudScript(request, OnExecuteSuccess, OnError);
    }

    void OnExecuteSuccess(ExecuteCloudScriptResult result)
    {
        string str = result.FunctionResult.ToString();
    }

    void OnError(PlayFabError error)
    {
        Debug.LogError(error.Error);
    }

    #endregion
 
    public IEnumerator GetStores(string cataLog, string storeId)
    {
        bool IsApiExecuting = true;
        Debug.Log("START GET STORE");
        List<StoreItem> storeItems = new();
        List<Data_Pack> pack = new List<Data_Pack>();
        GetStoreItemsRequest request = new GetStoreItemsRequest()
        {
            CatalogVersion = "Card",
            StoreId = "BS1"
        };
        PlayFabClientAPI.GetStoreItems(request, result =>
        {
            result.Store.ForEach(i =>
            {
                pack.Add(new Data_Pack(i.ItemId));
            });
            GameData.instance.listPackData = pack;
            IsApiExecuting = false;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        yield return new WaitUntil(() => !IsApiExecuting);

    }

    private IEnumerator StartPurchases(string catalog, string storeId, List<ItemPurchaseRequest> itemPurchases, string currency)
    {
        bool IsApiExecuting = true;
        string orderID = default;
        string providerName = default;
        var request = new StartPurchaseRequest()
        {
            CatalogVersion = catalog,
            StoreId = storeId,
            Items = itemPurchases
        };
        PlayFabClientAPI.StartPurchase(request, result =>
        {
            orderID = result.OrderId;
            providerName = result.PaymentOptions[0].ProviderName;
            Debug.Log("PURCHASE PACK: " + orderID);
            IsApiExecuting = false;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
        yield return new WaitUntil(() => !IsApiExecuting);
        yield return StartCoroutine(DefinePayment(orderID, currency, providerName));

    }

    private IEnumerator DefinePayment(string orderID, string currency, string providerName)
    {
        bool IsApiExecuting = true;
        var request2 = new PayForPurchaseRequest()
        {
            OrderId = orderID,
            Currency = currency,
            ProviderName = providerName
        };
        PlayFabClientAPI.PayForPurchase(request2, result =>
        {
            Debug.Log("PURCHASE STATUS: " + result.Status);
            IsApiExecuting = false;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        yield return new WaitUntil(() => !IsApiExecuting);

        yield return StartCoroutine(FinishPurchase(orderID));

    }

    private IEnumerator FinishPurchase(string orderID)
    {
        bool IsApiExecuting = true;
        var request3 = new ConfirmPurchaseRequest() { OrderId = orderID };
        PlayFabClientAPI.ConfirmPurchase(request3, result =>
        {
            //result.Items.ForEach(x => Debug.Log("NAME PACK: " + x.DisplayName));
            //get pack item id
            StartCoroutine(UIManager.instance.LoadVirtualMoney());
            IsApiExecuting = false;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        yield return new WaitUntil(() => !IsApiExecuting);
        yield return new WaitForSeconds(2f);
        yield return StartCoroutine(GameData.instance.LoadCardInInventoryUser());
    }
    public IEnumerator BuyPacks(string catalog, string storeId, List<ItemPurchaseRequest> itemPurchases, string currency)
    {
        yield return StartPurchases(catalog, storeId, itemPurchases, currency);
        yield return null;

    }
}

