using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine.UI;
using TMPro;
using System;
using System.Linq;
using PlayFab.ServerModels;
using static UnityEngine.Rendering.DebugUI;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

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
    //public Button loginButton;
    //public Button registerButton;
    //public Button Recovery;
    private bool isAuthented = false;
    [Space(10f)]
    public MPManager mPManager;

    private void Awake()
    {
        Application.wantsToQuit += wait;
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
                StartCoroutine(CheckIfSessionIsStillValid(DeviceUniqueIdentifier));



            },
            error =>
            {
                Debug.Log(error.GenerateErrorReport());
                isAuthenticated = false;
                LoginMessage.text = error.ErrorMessage;
                //   loginButton.interactable = true;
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
                //  registerButton.interactable = true; ;
                RegMessage.text = error.ErrorMessage;
            });

    }

    // new 
    public void RecoverUser()
    {
        SendAccountRecoveryEmailRequest request = new SendAccountRecoveryEmailRequest
        {
            Email = RecoverEmail.text,
            TitleId = "63D1C"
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
        PlayFabClientAPI.UpdateUserData(new PlayFab.ClientModels.UpdateUserDataRequest()
        {
            Data = new Dictionary<string, string>() {
            {key, value},
        },
            Permission = PlayFab.ClientModels.UserDataPermission.Public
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
        PlayFabClientAPI.GetUserData(new PlayFab.ClientModels.GetUserDataRequest()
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

        PlayFab.ClientModels.GetUserInventoryRequest request = new PlayFab.ClientModels.GetUserInventoryRequest();
        List<string> listCard = new List<string>();
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            print("Inventory Count: " + result.Inventory.Count());
            foreach (var item in result.Inventory)
            {
                print(this.debug("Item in Inventory:", new
                {
                    item.DisplayName,
                    item.CatalogVersion,
                    item.ItemClass,
                    item.RemainingUses,
                    item.ItemId,
                }));
                print("CATALOG VER: " + item.CatalogVersion + " ITEM CLASS: " + item.ItemClass);

                if (item.CatalogVersion == "Card" && item.ItemClass == "Card")
                {
                    print("catolog and item card: CARD");
                    if (item.RemainingUses != null)
                    {
                        int numberCard = (int)item.RemainingUses;
                        listCard.Add(item.ItemId + ":" + numberCard);
                    }
                    else
                    {
                        print("remaining use is null");
                    }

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
        PlayFab.ClientModels.GetUserInventoryRequest request = new PlayFab.ClientModels.GetUserInventoryRequest() { };
        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            PlayFab.ClientModels.ItemInstance item = result.Inventory.Single(a => a.CatalogVersion == "Reward" && a.ItemClass == "Elo");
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
        PlayFab.ClientModels.GetUserInventoryRequest request = new PlayFab.ClientModels.GetUserInventoryRequest();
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

    void OnExecuteSuccess(PlayFab.ClientModels.ExecuteCloudScriptResult result)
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
        List<PlayFab.ClientModels.StoreItem> storeItems = new();
        List<Data_Pack> packs = new List<Data_Pack>();

        List<(string id, string name)> cards = new List<(string id, string name)>();

        //GetStoreItemsRequest request = new GetStoreItemsRequest()
        // {
        //    CatalogVersion = "Card",
        //    StoreId = "BS1"
        //};
        //test
        PlayFabClientAPI.GetCatalogItems(new PlayFab.ClientModels.GetCatalogItemsRequest() { CatalogVersion = "Card" }, result =>
        {
            var catalogItem = result.Catalog;
            foreach (var item in catalogItem)
            {

                if (item.ItemClass == "Card")
                {
                    cards.Add((item.ItemId, item.DisplayName));
                }
                else if (item.ItemClass == "Bundle")
                {
                    //debug
                    //if (item.Bundle != null)
                    //{
                    //    print(string.Join("=", new string[30]));
                    //    item.Bundle.BundledItems.ForEach((x) => print($"BundledItems({item.Bundle.BundledItems.IndexOf(x)}): {x}"));
                    //    item.Bundle.BundledResultTables.ForEach((x) => print($"BundledResultTables({item.Bundle.BundledResultTables.IndexOf(x)}): {x}"));
                    //    print(string.Join("=", new string[30]));
                    //}

                    var pack = new Data_Pack(item.ItemId);
                    //bundles.Add(new Data_Pack(item.ItemId));
                    if (item.Bundle != null)
                    {
                        print($"Bundle name: {item.DisplayName}");
                        //sell pack (random card) -> droptables
                        if (item.Bundle.BundledResultTables != null)
                        {
                            foreach (var x in item.Bundle.BundledResultTables)
                            {
                                pack.dropTableId.Add(x);
                                var dropTable = result.Catalog.FirstOrDefault(item => item.ItemId == x);
                                //catalogItem.ForEach((x) => print($"catalogItem({catalogItem.IndexOf(x)}): {x.DisplayName ?? "null"}, id: {x.ItemId ?? "null"}, {x.Container.ItemContents.Count}"));
                                print("bundle result table data: " + x);
                            }
                        }
                        // sell card item
                        foreach (var x in item.Bundle.BundledItems)
                        {
                            pack.cardItemsId.Add(x);
                            print($"bundle({item.DisplayName}) add item data id : " + x);
                        }
                    }
                    packs.Add(pack);
                }
                // Check if the item is a bundle
            }
            print("number List<Data_Pack>:" + packs.Count);
            GameData.instance.listPackData = packs;
            IsApiExecuting = false;
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        //PlayFabClientAPI.GetStoreItems(request, result =>
        //{
        //    result.Store.ForEach(i =>
        //    {
        //        pack.Add(new Data_Pack(i.ItemId));
        //    });
        //    GameData.instance.listPackData = pack;
        //    IsApiExecuting = false;
        //}, (error) =>
        //{
        //    Debug.Log("Got error retrieving user data:");
        //    Debug.Log(error.GenerateErrorReport());
        //});

        yield return new WaitUntil(() => !IsApiExecuting);

    }

    private IEnumerator StartPurchases(string catalog, string storeId, List<ItemPurchaseRequest> itemPurchases, string currency)
    {
        print("start purchase");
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
        print("start define");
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
        print("start finish");
        bool IsApiExecuting = true;
        var request3 = new ConfirmPurchaseRequest() { OrderId = orderID };
        PlayFabClientAPI.ConfirmPurchase(request3, result =>
        {
            result.Items.ForEach(x => Debug.Log("item name:  " + x.DisplayName));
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
        print("start buy pack");
        yield return StartPurchases(catalog, storeId, itemPurchases, currency);
        yield return null;

    }


    public IEnumerator GetDropTable(List<string> listTableId)
    {
        GameData.instance.dropTableInforList.Clear();
        bool IsApiExecuting = true;
        var request = new GetRandomResultTablesRequest
        {
            TableIDs = listTableId.Distinct().ToList()
        };

        // Call the method asynchronously and handle the result or error
        PlayFabServerAPI.GetRandomResultTables(request, result =>
        {
            var tables = result.Tables;
            foreach (var table in tables)
            {
                Console.WriteLine($"Table name: {table.Key}");
                Console.WriteLine($"Table nodes: {table.Value.Nodes.Count}"); // node = item
                var id = table.Key;
                var items = table.Value.Nodes.ToDictionary(item => item.ResultItem, item => item.Weight);

                GameData.instance.dropTableInforList.Add(new DropTableInfor()
                {
                    id = id,
                    items = items
                });
            }
            IsApiExecuting = false;
            print("GameData.instance.dropTableInforList: " + GameData.instance.dropTableInforList.Count);
            print("GetRandomResultTables Finished");
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
        print("End GetDropTable()");
        yield return new WaitUntil(() => !IsApiExecuting);
    }

    public static string DeviceUniqueIdentifier
    {
        get
        {
            var deviceId = "";
            deviceId = SystemInfo.deviceUniqueIdentifier;
            return deviceId;
        }

    }
    IEnumerator CheckIfSessionIsStillValid(string ID)
    {
        bool IsApiExecuting = true;
        PlayFabClientAPI.GetUserData(new PlayFab.ClientModels.GetUserDataRequest()
        {
        }, result =>
        {
            Debug.Log("Got user data:");
            if (result.Data == null || !result.Data.ContainsKey("DeviceUniqueIdentifier"))
            {
                //true
                StartCoroutine(SetUserData("DeviceUniqueIdentifier", DeviceUniqueIdentifier));

                //account found 
                isAuthenticated = true;

                //connect
                mPManager.ConnectToMaster();
                isAuthented=true;
            }
            else
            {
                string data = result.Data["DeviceUniqueIdentifier"].Value;
                if (data.Equals("Notyet") || data.Equals(ID))
                {
                    //true
                    StartCoroutine(SetUserData("DeviceUniqueIdentifier", DeviceUniqueIdentifier));

                    //account found 
                    isAuthenticated = true;

                    //connect
                    mPManager.ConnectToMaster();
                    isAuthented = true;
                }
                else
                {
                    //false
                }
            }

            IsApiExecuting = false;

        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });

        yield return new WaitUntil(() => !IsApiExecuting);

    }


    bool wait()
    {
        print("wait");
        if (isAuthented)
        {
            StartCoroutine(SetUserData("DeviceUniqueIdentifier", "Notyet"));
            print("SetUserData");
        }
        return true;
    }


}


