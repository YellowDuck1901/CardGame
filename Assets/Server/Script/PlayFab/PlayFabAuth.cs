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
    public void SetUserData(string key, string value)
    {
        if(GameData.instance!=null)
        GameData.instance.dataSend = false;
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
                if (GameData.instance != null)
                    GameData.instance.dataSend = true;
            },
        error =>
        {
            Debug.Log("Got error setting user data Ancestor to Arthur");
            Debug.Log(error.GenerateErrorReport());
        });
    }

    public void GetUserData(string key, Action<string> action)
    {
        if (GameData.instance != null)
            GameData.instance.dataSend = false;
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
            if (GameData.instance != null)
                GameData.instance.dataSend = true;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

    }
    #endregion

    #region Set-Get Data In Inventory
    public IEnumerator GetCards()
    {

        bool flag = false;
        GetUserInventoryRequest request = new GetUserInventoryRequest();
        //List<ItemInstance> itemList = new List<ItemInstance>();
        List<string> listCard = new List<string>();
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
                //print("INVENTORY MONEY: " + result.VirtualCurrency["MC"]);
            foreach (var item in result.Inventory)
            {
                //Debug.Log(item.DisplayName + ":" + item.CatalogVersion);
                if (item.CatalogVersion == "Card" && item.ItemClass == "Card")
                {
                    //itemList.Add(item);
                    int numberCard = (int)item.RemainingUses;
                    listCard.Add(item.ItemId + ":" + numberCard);
                }
            }
            flag = true;

        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        while (true)
        {
            if (flag)
            {
                GameData.instance.listCard = listCard;
                break;
            }
            yield return null;
        }

        yield return null;
    }

    public void GetElo(Action<int> action)
    {
        GetUserInventoryRequest request = new GetUserInventoryRequest() { };
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            ItemInstance item = result.Inventory.Single(a => a.CatalogVersion == "Reward" && a.ItemClass == "Elo");
            int elo = (int)item.RemainingUses;
            action(elo);
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
    }


    public void GetUserInventory(Action<List<ItemInstance>> action)
    {
        GetUserInventoryRequest request = new GetUserInventoryRequest();
        List<ItemInstance> itemList = new List<ItemInstance>();
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            foreach (var item in result.Inventory)
            {
                //Debug.Log(item.DisplayName + ": ITEM INSTANCE ID: " + item.ItemInstanceId);
                itemList.Add(item);
            }
            action(itemList);

        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
    }

    public IEnumerator GetVirtualCurrency()
    {
        bool flag = false;
        GetUserInventoryRequest request = new GetUserInventoryRequest();
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            print("INVENTORY MONEY: " + result.VirtualCurrency["MC"]);
            GameData.instance.virtualMoneyData = result.VirtualCurrency["MC"];
            flag = true;

        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        while (true)
        {
            if (flag)
            {
                break;
            }
            yield return null;
        }

        yield return null;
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
    public void template()
    {
        GetStoreItemsRequest request = new GetStoreItemsRequest();
        
        PlayFabClientAPI.GetStoreItems(request, result =>
        {
                      
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
    }

    public IEnumerator GetStores(string cataLog, string storeId)
    {
        Debug.Log("START GET STORE");
        List<PlayFab.ClientModels.StoreItem> storeItems = new();
        bool flag = false;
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
            flag = true;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });


        while (true)
        {
            if (flag)
            {
                break;
            }
            yield return null;
        }
        Debug.Log("END GET STORE");
        yield return null;
    }

    private IEnumerator StartPurchases(string catalog, string storeId, List<ItemPurchaseRequest> itemPurchases, string currency)
    {
        bool flag = false;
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
            flag = true;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
        while (true)
        {
            if (flag)
            {

                yield return StartCoroutine(DefinePayment(orderID, currency, providerName));

                break;
            }
            yield return null;
        }
    }

    private IEnumerator DefinePayment(string orderID, string currency, string providerName)
    {
        bool flag = false;
        var request2 = new PayForPurchaseRequest()
        {
            OrderId = orderID,
            Currency = currency,
            ProviderName = providerName
        };
        PlayFabClientAPI.PayForPurchase(request2, result =>
        {
            Debug.Log("PURCHASE STATUS: " + result.Status);
            flag = true;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
        while (true)
        {
            if (flag)
            {
                yield return StartCoroutine(FinishPurchase(orderID));
                break;
            }
            yield return null;
        }
        yield return null;
    }

    private IEnumerator FinishPurchase(string orderID)
    {
        bool flag = false;
        var request3 = new ConfirmPurchaseRequest() { OrderId = orderID };
        PlayFabClientAPI.ConfirmPurchase(request3, result =>
        {
            //result.Items.ForEach(x => Debug.Log("NAME PACK: " + x.DisplayName));
            //get pack item id
            StartCoroutine(GameData.instance.LoadVirtualMoney());
            flag = true;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        while(true)
        {
            if(flag)
            {
                print("FINISH ");
                yield return new WaitForSeconds(2f);
                yield return StartCoroutine(GetCards());
                yield return StartCoroutine(GameData.instance.LoadingCardItemInInventory());
                break;
            }
            yield return null;
        } 
        yield return null;
    }
    public IEnumerator BuyPacks(string catalog, string storeId, List<ItemPurchaseRequest> itemPurchases, string currency)
    {
        yield return StartPurchases(catalog, storeId, itemPurchases, currency);
        yield return null;

    }

    //public IEnumerator GetItemBundle()
    //{
    //    var request = new GetCatalogItemsRequest(){ CatalogVersion = "Card" };
    //    PlayFabClientAPI.GetCatalogItems

    //        yield return null;
    //}

}

