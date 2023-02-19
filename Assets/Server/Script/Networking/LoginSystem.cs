using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoginSystem : MonoBehaviourPunCallbacks
{
    public string gameVersion;

    public TextMeshProUGUI connectionState;

    public GameObject[] disableOnConnected;
    public GameObject[] enableOnConnected;
    public GameObject[] disableOnJoinRoom;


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

        PhotonNetwork.JoinLobby();
        Debug.Log("OnConnectedToServer");

    }

    public override void OnJoinedLobby()
    {
        SceneManager.LoadScene("Match");
    }

    private void FixedUpdate()
    {
        //update connection state every fixupdate
        connectionState.text = PhotonNetwork.NetworkClientState.ToString();
    }
}
