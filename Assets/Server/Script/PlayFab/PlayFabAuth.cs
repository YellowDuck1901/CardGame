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

public class PlayFabAuth : MonoBehaviour
{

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


    [Space(10f)]
    public MPManager mPManager;

    public void Login()
    {
        Debug.Log("Click LOGIn");
    LoginWithPlayFabRequest loginRequest = new LoginWithPlayFabRequest();
        loginRequest.Username = loginUsername.text;
        loginRequest.Password = LoginPassword.text;
        PlayFabClientAPI.LoginWithPlayFab(loginRequest,
            result => {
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
            result => {
                RegMessage.text = "Register Success";

                //set data
                SetUserData("Elo","0");
            },
            error =>
            {
                Debug.Log(error.GenerateErrorReport());

                RegMessage.text = error.ErrorMessage;
            });
    }

    #region Set-Get Player Data
    public static void SetUserData(string key, string value)
    {
        PlayFabClientAPI.UpdateUserData(new UpdateUserDataRequest()
        {
            Data = new Dictionary<string, string>() {
            {key, value},
        }, 
            Permission = UserDataPermission.Public
        },
        result => Debug.Log("Successfully updated user data"),
        error => {
            Debug.Log("Got error setting user data Ancestor to Arthur");
            Debug.Log(error.GenerateErrorReport());
        });
    }

    public static void GetUserData(string key,Action<string> action)
    {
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
        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
    }




    //public static string GetUserData(string key)
    //{
    //    string data = "";

    //    PlayFabClientAPI.GetUserData(new GetUserDataRequest()
    //        , result =>
    //        {
    //            Debug.Log("Got user data:");
    //            if (result.Data == null || !result.Data.ContainsKey(key)) Debug.Log("No " + key);
    //            else
    //            {
    //                Debug.Log(key + ": " + result.Data[key].Value);
    //                data =  result.Data[key].Value;
    //            }
    //        }, (error) =>
    //        {

    //            Debug.Log("Got error retrieving user data:");
    //            Debug.Log(error.GenerateErrorReport());
    //        });

    //    return data;
    //}
    #endregion

    public static IEnumerator GetCards(string cataLog)
    {
        bool flag = false;
        GetUserInventoryRequest request = new GetUserInventoryRequest();
        List<ItemInstance> itemList = new List<ItemInstance>();

        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            foreach (var item in result.Inventory)
            {
                //Debug.Log(item.DisplayName + ":" + item.CatalogVersion);
                if (item.CatalogVersion == cataLog)
                {
                    itemList.Add(item);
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
                List<string> listCardId = itemList.Select(a => a.ItemId).ToList();
                GameData.instance.listCardId = listCardId;
                break;
            }
            yield return null;
        }

        yield return null;
    }


    public static void GetUserInventory(Action<List<ItemInstance>> action)
    {
        GetUserInventoryRequest request = new GetUserInventoryRequest();
        List<ItemInstance> itemList = new List<ItemInstance>();

        PlayFabClientAPI.GetUserInventory(request, result =>
        {
            foreach (var item in result.Inventory)
            {
                //Debug.Log(item.DisplayName + ":" + item.CatalogVersion);
                itemList.Add(item);
            }
            action(itemList);

        }, (error) =>
        {
            Debug.Log("Got error retrieving user data:");
            Debug.Log(error.GenerateErrorReport());
        });
    }

}
