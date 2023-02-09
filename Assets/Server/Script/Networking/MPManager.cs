using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using Photon.Pun;
using Photon.Realtime;
using Unity.VisualScripting;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.Burst.CompilerServices;
using UnityEngine.UI;
using ExitGames.Client.Photon;
using static K_Player;
using UnityEditor;

public class MPManager : MonoBehaviourPunCallbacks
{
    public string gameVersion;

    public TextMeshProUGUI connectionState;
    public TextMeshProUGUI UI_roomID;

    public Button buttonFindMatch;
    public Button buttonAcceptMatch;
    public Button buttonDeclinetMatch;
    public Button buttonLeaveRoom;
    public Button buttonStopFind;

    public PlayFabAuth auth;

    public GameObject[] disableOnConnected;
    public GameObject[] enableOnConnected;
    public GameObject[] disableOnJoinRoom;

    //List<PlayerFindMatch> listPlayerFindMatch = new List<PlayerFindMatch>();
    List<RoomInfo> roomInfos = new List<RoomInfo>();


    //state properties
    private bool ConfirmStateRed = false;
    private bool ConfirmStateBlue = false;

    //button clicked check
    private bool buttonAcceptClicked;
    private bool buttonDeclineClicked;

    [Header("Matching Setting")]
    public int limitTimeout;
    public int eloRangesuitable;


    ExitGames.Client.Photon.Hashtable _myPlayerCustomProperties = new ExitGames.Client.Photon.Hashtable();
    ExitGames.Client.Photon.Hashtable _myRoomCustomProperties = new ExitGames.Client.Photon.Hashtable();


    // Start is called before the first frame update
    void Start()
    {

    }

    public void testFunction()
    {
        Debug.Log(PhotonNetwork.CurrentRoom.IsOpen);
        //PhotonNetwork.CurrentRoom.IsOpen = !PhotonNetwork.CurrentRoom.IsOpen;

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

        PhotonNetwork.JoinLobby();
        Debug.Log("OnConnectedToServer");

    }

    private void FixedUpdate()
    {
        //update connection state every fixupdate
        connectionState.text = PhotonNetwork.NetworkClientState.ToString();
    }

    #region Button Function

    //button find call this function
    //Ranked match start when 2 player have elo in suiable range
    public void OnClickFindRankedMatch()
    {
        Debug.Log("\n==========================================");
        Debug.Log("OnClickFindRankedMatch()");

        //get elo form PlayFab and run this action with parameter Elo
        auth.GetUserData("Elo", GetDataPlayerFindMatch);

        StartCoroutine(FindRankedRoom());

    }

    public void OnClickAcceptMatch()
    {
        Debug.Log("\n==========================================");
        Debug.Log("OnClickAcceptMatch()");

        if (PhotonNetwork.IsMasterClient)
        {
            Debug.Log("IsMasterClient Accept");

            //sysn to current room,because _myroomCustomProperties is local variable
            _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

            _myRoomCustomProperties[K_Player.K_PlayerSide.Blue] = K_Player.K_ConfirmState.AcceptMatch;
            PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);

            PhotonNetwork.LocalPlayer.CustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Blue;
        }
        else
        {
            Debug.Log("Accept");
            //sysn to current room,because _myroomCustomProperties is local variable
            _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

            _myRoomCustomProperties[K_Player.K_PlayerSide.Red] = K_Player.K_ConfirmState.AcceptMatch;
            PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);

            PhotonNetwork.LocalPlayer.CustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Red;
        }
    }

    public void OnClickDeclineMatch()
    {
        Debug.Log("\n==========================================");
        Debug.Log("OnClickDeclineMatch()");

        if (PhotonNetwork.IsMasterClient)
        {
            Debug.Log("IsMasterClient Decline");
            //sysn to current room,because _myroomCustomProperties is local variable
            _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

            _myRoomCustomProperties[K_Player.K_PlayerSide.Blue] = K_Player.K_ConfirmState.DeclineMatch;
            PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);

            PhotonNetwork.LocalPlayer.CustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Blue;

            //PhotonNetwork.LeaveRoom();
        }
        else
        {
            Debug.Log("Decline");
            //sysn to current room,because _myroomCustomProperties is local variable
            _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

            _myRoomCustomProperties[K_Player.K_PlayerSide.Red] = K_Player.K_ConfirmState.DeclineMatch;
            PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);

            PhotonNetwork.LocalPlayer.CustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Red;
            //PhotonNetwork.LeaveRoom();
        }
    }

    //button find call this function
    public void OnClickFindNormalMatch()
    {
        Debug.Log("\n==========================================");
        //get elo form PlayFab and run this action with parameter Elo
        auth.GetUserData("Elo", GetDataPlayerFindMatch);

    }

    public void OnClickStopFindMatch()
    {
        Debug.Log("\n==========================================");
        //get elo form PlayFab and run this action with parameter Elo
        resetPlayerProperties();
        _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;
        _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.CloseRoom;
        PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);

    }
    #endregion

    //GetUserData call this after get Data
    private void GetDataPlayerFindMatch(string elo)
    {
        Debug.Log("GetDataPlayerFindMatch()");

        _myPlayerCustomProperties[K_Player.Elo] = elo;
        _myPlayerCustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Unknow;

        PhotonNetwork.LocalPlayer.SetCustomProperties(_myPlayerCustomProperties);
    }

 
    void CreateRankedRoom(string elo)
    {
        Debug.Log("CreateRankedRoom()");
        int eloInt = Int16.Parse(elo);
        int minElo = eloInt - eloRangesuitable / 2;
        int maxElo = eloInt + eloRangesuitable / 2;

        _myRoomCustomProperties[K_Room.EloRange] = minElo+"|"+maxElo;
        _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.Waiting;
        _myRoomCustomProperties[K_Player.K_PlayerSide.Red] = K_Player.K_ConfirmState.Waiting;
        _myRoomCustomProperties[K_Player.K_PlayerSide.Blue] = K_Player.K_ConfirmState.Waiting;

        string[] listProperties = { K_Room.EloRange, K_Room.K_RoomState.key, K_Player.K_PlayerSide.Red, K_Player.K_PlayerSide.Blue };
        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = 2,
            IsVisible = true,
            BroadcastPropsChangeToAll = true,
            CustomRoomPropertiesForLobby = listProperties,
            CustomRoomProperties = _myRoomCustomProperties,
            PlayerTtl = 30, //time player disconnect, can connect again
            EmptyRoomTtl = 1 //time room empty life
        };      
        PhotonNetwork.CreateRoom(CommonFunction.getNewId(), roomOptions, TypedLobby.Default);
    }

    void resetPropertiesRoom()
    {
        string elo = PhotonNetwork.LocalPlayer.CustomProperties[K_Player.Elo].ToString();
        int eloInt = Int16.Parse(elo);
        int minElo = eloInt - eloRangesuitable / 2;
        int maxElo = eloInt + eloRangesuitable / 2;

        _myRoomCustomProperties[K_Room.EloRange] = minElo + "|" + maxElo;
        _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.Waiting;
        _myRoomCustomProperties[K_Player.K_PlayerSide.Red] = K_Player.K_ConfirmState.Waiting;
        _myRoomCustomProperties[K_Player.K_PlayerSide.Blue] = K_Player.K_ConfirmState.Waiting;

        PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);
    }

    void resetPlayerProperties()
    {
        _myPlayerCustomProperties = PhotonNetwork.LocalPlayer.CustomProperties;

        _myPlayerCustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Unknow;

        PhotonNetwork.LocalPlayer.SetCustomProperties(_myPlayerCustomProperties);
    }

    IEnumerator FindRankedRoom()
    {
        //reset confirm state
        ConfirmStateRed = false;
        ConfirmStateBlue = false;

        while (true)
        {
            //wait properties "Elo" update 

            if (PhotonNetwork.LocalPlayer.CustomProperties[K_Player.Elo] != null)
            {
                Debug.Log("FindRankedRoom()");
                string elo = PhotonNetwork.LocalPlayer.CustomProperties[K_Player.Elo].ToString();

                RoomInfo room = null;
                Debug.Log(roomInfos.Count);

                if (roomInfos.Count > 0)
                    room = roomInfos.FirstOrDefault(r => isEloInRange(r.CustomProperties[K_Room.EloRange].ToString(), elo));

                if (room != null && room.CustomProperties[K_Room.K_RoomState.key].ToString().Equals(K_Room.K_RoomState.Waiting))
                {
                    Debug.Log("FoundRoom: "+room.Name);
                    PhotonNetwork.JoinRoom(room.Name);
                    StartCoroutine(PlayerOrtherJoinRoom());
                    break;
                }
                else
                {
                    Debug.Log("NotFound");
                    CreateRankedRoom(elo);
                    //StartCoroutine(ConfirmMatch());
                    break;
                }
            }
            yield return null;
        }
    }

    IEnumerator PlayerOrtherJoinRoom()
    {
        while (true)
        {
            if(PhotonNetwork.InRoom)
            {
                //sysn to current room,because _myroomCustomProperties is local variable
                _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

                _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.Ready;
                PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);
                Debug.Log("Player Join Room -> Ready");
                break;
            }
            yield return null;
        }
    }

   

    void UIConfirmMatch()
    {
        if (PhotonNetwork.InRoom)
        {
            if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].ToString() == K_Room.K_RoomState.Waiting)
            {
                Debug.Log("UI Waiting");
                UI_WaitingOppenent(true);
            }
            else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].ToString() == K_Room.K_RoomState.Ready)
            {
                Debug.Log("UI READY");
                UI_FindMatch(false);
                UI_ConfirmMatchmaking(true);
                UI_WaitingOppenent(false);

            }
            else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].ToString() == K_Room.K_RoomState.StartMatch)
            {
                Debug.Log("UI START");
                UI_StartMatch(true);
                UI_ConfirmMatchmaking(false);
                //buttonFindMatch.interactable = true;

            }
            else if ( PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].ToString() == K_Room.K_RoomState.CancelMatch)
            {
                Debug.Log("UI CANCLE");
                UI_ConfirmMatchmaking(false);
                UI_WaitingOppenent(false);

            }
        }
    }

    void UI_FindMatch(bool enable)
    {
        if (enable)
        {
            buttonFindMatch.gameObject.SetActive(true);
            buttonFindMatch.interactable = true;
        }
        else
        {
            buttonFindMatch.gameObject.SetActive(false);
            buttonFindMatch.interactable = false;
        }
    }

    void UI_WaitingOppenent(bool enable)
    {
        if (enable)
        {
            buttonStopFind.gameObject.SetActive(true);
            buttonStopFind.interactable = true;

        }
        else
        {
            buttonStopFind.gameObject.SetActive(false);
            buttonStopFind.interactable = false;

        }
    }

    void UI_ConfirmMatchmaking(bool enable)
    {
        if (enable)
        {
            buttonAcceptMatch.gameObject.SetActive(true);
            buttonDeclinetMatch.gameObject.SetActive(true);
        }
        else
        {
            buttonAcceptMatch.gameObject.SetActive(false);
            buttonDeclinetMatch.gameObject.SetActive(false);
        }
    }

    void UI_StartMatch(bool enable)
    {
        ///////////
    }

    void ConfirmState()
    {

        if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].Equals(K_Room.K_RoomState.Ready)){
            Debug.Log("Room Ready");

            if (!PhotonNetwork.CurrentRoom.CustomProperties[K_Player.K_PlayerSide.Blue].Equals(K_Player.K_ConfirmState.Waiting)
               && !PhotonNetwork.CurrentRoom.CustomProperties[K_Player.K_PlayerSide.Red].Equals(K_Player.K_ConfirmState.Waiting))
            {

                if (PhotonNetwork.CurrentRoom.CustomProperties[K_Player.K_PlayerSide.Blue].Equals(K_Player.K_ConfirmState.AcceptMatch))
                {
                    //master client
                    ConfirmStateBlue = true;
                }
                else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Player.K_PlayerSide.Blue].Equals(K_Player.K_ConfirmState.DeclineMatch))
                {
                    ConfirmStateBlue = false;
                }

                if (PhotonNetwork.CurrentRoom.CustomProperties[K_Player.K_PlayerSide.Red].Equals(K_Player.K_ConfirmState.AcceptMatch))
                {
                    ConfirmStateRed = true;
                }
                else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Player.K_PlayerSide.Red].Equals(K_Player.K_ConfirmState.DeclineMatch))
                {
                    ConfirmStateRed = false;
                }

                if (!ConfirmStateBlue && ConfirmStateRed)
                {
                    if (!PhotonNetwork.IsMasterClient)
                    {
                        //sysn to current room,because _myroomCustomProperties is local variable
                        _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

                        _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.CancelMatch;

                        PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);
                    }
                  
                }
                else if (ConfirmStateBlue && !ConfirmStateRed)
                {
                    if (PhotonNetwork.IsMasterClient)
                    {
                        //sysn to current room,because _myroomCustomProperties is local variable
                        _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

                        _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.CancelMatch;
                
                        PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);
                    }

                }
                else if (!ConfirmStateBlue && !ConfirmStateRed)
                {
                    if (PhotonNetwork.IsMasterClient)
                    {
                        //sysn to current room,because _myroomCustomProperties is local variable
                        _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

                        _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.CancelMatch;

                        PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);
                    }

                }
                else if (ConfirmStateBlue && ConfirmStateRed)
                {
                    //sysn to current room,because _myroomCustomProperties is local variable
                    _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;

                    _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.StartMatch;
                    PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);
                }

            }
        }
        else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].Equals(K_Room.K_RoomState.CancelMatch))
        {

            Debug.Log("Room Cancel");
            if (ConfirmStateBlue && !ConfirmStateRed)
            {
                Debug.Log("Cancel Match Red");
                if (PhotonNetwork.LocalPlayer.CustomProperties[K_PlayerSide.key].ToString().Equals(K_PlayerSide.Red))
                {
                    resetPlayerProperties();
                    PhotonNetwork.LeaveRoom();
                }
                else if (PhotonNetwork.LocalPlayer.CustomProperties[K_PlayerSide.key].ToString().Equals(K_PlayerSide.Blue))
                {
                    resetPlayerProperties();
                    resetPropertiesRoom();
                }
            }
            else if (!ConfirmStateBlue && ConfirmStateRed)
            {
                Debug.Log("Cancel Match Blue");
                if (PhotonNetwork.LocalPlayer.CustomProperties[K_PlayerSide.key].ToString().Equals(K_PlayerSide.Blue))
                {
                    resetPlayerProperties();
                    PhotonNetwork.LeaveRoom();
                }
                else if (PhotonNetwork.LocalPlayer.CustomProperties[K_PlayerSide.key].ToString().Equals(K_PlayerSide.Red))
                {
                    resetPlayerProperties();
                    resetPropertiesRoom();
                }
            }
            else if (!ConfirmStateBlue && !ConfirmStateRed)
            {
                Debug.Log("Cancel Match Red, blue");
                if (PhotonNetwork.LocalPlayer.CustomProperties[K_PlayerSide.key].ToString().Equals(K_PlayerSide.Blue))
                {
                   
                    resetPlayerProperties();
                    _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;
                    _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.CloseRoom;
                    PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);
                    //PhotonNetwork.LeaveRoom();

                }
                else if (PhotonNetwork.LocalPlayer.CustomProperties[K_PlayerSide.key].ToString().Equals(K_PlayerSide.Red))
                {
                    resetPlayerProperties();
                }
            }
        }
        else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].Equals(K_Room.K_RoomState.CloseRoom))
        {
            if(PhotonNetwork.CurrentRoom.IsOpen && PhotonNetwork.CurrentRoom.IsVisible)
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    Debug.Log("CLose Room");
                    PhotonNetwork.CurrentRoom.IsOpen = false;
                    PhotonNetwork.CurrentRoom.IsVisible = false;
                }else
                {
                    roomInfos.Remove(PhotonNetwork.CurrentRoom);
                }
            }
            else
            {
                Debug.Log("Leave");
                PhotonNetwork.LeaveRoom();
            }
        }
        //Debug.Log("RoomID: " + PhotonNetwork.CurrentRoom.Name + "\n Openn: " + PhotonNetwork.CurrentRoom.IsOpen + "\n Isvisiable: " + PhotonNetwork.CurrentRoom.IsVisible);

            //leave room when room close

    }

    #region Orther
    private bool isEloInRange(string eloRange, string elo)
    {
        List<string> strings = eloRange.Trim().Split('|').ToList();

        if(strings.Count == 2)
        {
            int minElo = Int16.Parse(strings[0]);
            int maxElo = Int16.Parse(strings[1]);

            int eloInt = Int16.Parse(elo);

            Debug.Log(minElo +"-" + maxElo + "VS " + elo);

            return eloInt>= minElo && eloInt<= maxElo;
        }
        else
        {
            Debug.LogError("Split Elo is ERORR");
            return false;
        }
    }

    #endregion

    #region CallBack

    //Room
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        Debug.Log("OnRoomListUpdate()");
        Debug.Log("Before in roomInfos");
        foreach (RoomInfo a in roomInfos)
        {
            Debug.Log("=================\nRoomID: " + a.Name + "RemovedFromList :" + a.RemovedFromList + "========\n");
        }
        Debug.Log("roomList");
        foreach (RoomInfo a in roomList)
        {
            Debug.Log("=================\nRoomID: " + a.Name + "RemovedFromList :" + a.RemovedFromList + "========\n");
            if (roomInfos.Count > 0)
            {
                string idRoom = a.Name;
                RoomInfo room = roomInfos.Find(a => a.Name.Equals(idRoom));
                if (room != null)
                {
                    Debug.Log("Find Room already exi");
                    int index = roomInfos.IndexOf(room);
                    roomInfos.RemoveAt(index);
                }
               
                //remove room have been remove form list
            }

            if (!a.RemovedFromList)
                roomInfos.Add(a);
        }


        
        Debug.Log("Room in roomInfos");
        foreach (RoomInfo a in roomInfos)
        {
            Debug.Log("=================\nRoomID: " + a.Name + "RemovedFromList :" + a.RemovedFromList + "========\n");
        }

    }


    public override void OnCreatedRoom()
    {
        Debug.Log("OnCreatedRoom()");
        UI_WaitingOppenent(true);
    }

    public override void OnJoinedRoom()
    {
        UI_roomID.text = PhotonNetwork.CurrentRoom.Name;
        Debug.Log("JoinRoom");
    }

    public override void OnLeftRoom()
    {
        UI_roomID.text = "";
        Debug.Log("LeftRoom");
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("JoinedLobby");
        UI_FindMatch(true);
        UI_WaitingOppenent(false);
    }

    public override void OnLeftLobby()
    {
        Debug.Log("LeftLobby");
    }
    ///
    public override void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable propertiesThatChanged)
    {
        Debug.Log("OnRoomPropertiesUpdate()");

        UIConfirmMatch();
        ConfirmState();


    }


    public override void OnPlayerPropertiesUpdate(Photon.Realtime.Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        Debug.Log("OnPlayerPropertiesUpdate()");
    }
    #endregion
}

public static class K_Room
{
    public static readonly string Key = "ROOM";
    public static readonly string EloRange = "EloRange";
    public static class K_RoomState
    {
        public static readonly string key = "ROOMSTATE";
        public static readonly string Waiting = "WAITING";
        public static readonly string Ready = "READY";
        public static readonly string StartMatch = "STARTMATCH";
        public static readonly string CancelMatch = "CANCELMATCH";
        public static readonly string CloseRoom = "CLOSEMATCH";

    }
}


public static class K_Player
{
    public static readonly string Elo = "ELO";

    public static class K_PlayerSide
    {
        public static readonly string key = "PLAYERSIDE";
        public static readonly string Unknow = "UNKNOW";

        public static readonly string Red = "RED";
        public static readonly string Blue = "BLUE";
    }

    public static class K_ConfirmState
    {
        public static readonly string Key = "CONFIRMSTATE";
        public static readonly string Waiting = "WAITING";
        public static readonly string AcceptMatch = "ACCEPT";
        public static readonly string DeclineMatch = "DECLINE";
    }

}

