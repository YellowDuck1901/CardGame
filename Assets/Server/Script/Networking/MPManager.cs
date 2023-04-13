using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon;
using TMPro;
using Debug = UnityEngine.Debug;
using Photon.Pun;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MPManager : MonoBehaviourPunCallbacks
{
    public string gameVersion;

    public TextMeshProUGUI connectionState;

    public PlayFabAuth auth;

    public GameObject[] disableOnConnected;
    public GameObject[] enableOnConnected;
    public GameObject[] disableOnJoinRoom;

    public Button loginButton;
    public Button registerButton;
    public Button recoverButton;
    private void Start()
    {
        loginButton.onClick.AddListener(() => OnClickLogin());
        registerButton.onClick.AddListener(() => OnClickRegister());
        recoverButton.onClick.AddListener(()=> OnClickButtonRecover());

    }

    public void OnClickLogin()
    {
        PlayFabAuth.instance.Login();
        loginButton.interactable = false;
    }

    public void OnClickRegister()
    {
        PlayFabAuth.instance.Register();
        registerButton.interactable = false;
    }
    public void OnClickButtonRecover()
    {
        Debug.Log("abcds");
        PlayFabAuth.instance.RecoverUser();
        recoverButton.interactable = false;
    }
    
    public void ConnectToMaster()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.GameVersion = gameVersion;

        PhotonNetwork.ConnectUsingSettings();
    }

    //run after PhotonNetwork.ConnectUsingSettings();
    public override void OnConnectedToMaster()
    {
        //base.OnConnectedToMaster();
        foreach (GameObject obj in enableOnConnected)
        {
            obj.SetActive(true);
        }

        foreach (GameObject obj in disableOnConnected)
        {
            obj.SetActive(false);
        }

        SceneManager.LoadScene("Home");
        //PhotonNetwork.JoinLobby();
        Debug.Log("OnConnectedToServer");

    }

    //public override void OnJoinedLobby()
    //{
    //    SceneManager.LoadScene("Home");
    //}

    private void FixedUpdate()
    {
        //update connection state every fixupdate
        connectionState.text = PhotonNetwork.NetworkClientState.ToString();
    }

}
