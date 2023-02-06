using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ManagerPlayer : MonoBehaviour
{
    public static ManagerPlayer Instance { get; private set; }

    public List<CardPlayer> listPlayer = new List<CardPlayer>();

    public CardPlayer cardPlayer;

    public Vector3 positionBlue;
    public Vector3 rotationBlue;

    public Vector3 positionRed;
    public Vector3 rotationRed;

    private void Start()
    {
        this.RegisterListener(EventID.OnJoinRoom, (param) => PlayerInit());
    }

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        else
        {
            Instance = this;
        }
    }

    private void PlayerInit()
    {

        Debug.Log("EventID OnJoinRoom: ManagerPlayer -- PlayerInit()");
        GameObject player;
        if (listPlayer.Count == 0) //Player Blue
        {
            player = PhotonNetwork.Instantiate(cardPlayer.name, positionBlue, Quaternion.EulerRotation(rotationBlue), 0);
            listPlayer.Add(player.GetComponent<CardPlayer>());
        }
        else if(listPlayer.Count == 1) //Player Red
        {
            player = PhotonNetwork.Instantiate(cardPlayer.name, positionRed, Quaternion.EulerRotation(rotationRed), 0);
            listPlayer.Add(player.GetComponent<CardPlayer>());
        }
        else
        {
            Debug.LogError("Have More than two player");
        }
        
        this.PostEvent(EventID.OnPlayerInit);
    }




}
