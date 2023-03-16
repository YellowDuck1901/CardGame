using Photon.Pun;
using Photon.Realtime;
using PlayFab.ClientModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static K_Player;


public enum GameMode
{
    Normal, Rank
}
public class FindMatchSystem : MonoBehaviourPunCallbacks
{
    public string gameVersion;

    public PlayFabAuth auth;

    //List<PlayerFindMatch> listPlayerFindMatch = new List<PlayerFindMatch>();
    List<RoomInfo> roomRankedInfos = new List<RoomInfo>();
    List<RoomInfo> roomNormalInfos = new List<RoomInfo>();

    //state properties
    private bool ConfirmStateRed = false;
    private bool ConfirmStateBlue = false;

    //gamemode
    public static GameMode gameMode;

    [Header("Matching Setting")]
    public int limitTimeout;
    public int eloRangesuitable;


    ExitGames.Client.Photon.Hashtable _myPlayerCustomProperties = new ExitGames.Client.Photon.Hashtable();
    ExitGames.Client.Photon.Hashtable _myRoomCustomProperties = new ExitGames.Client.Photon.Hashtable();

    private void Start()
    {
        if (PhotonNetwork.IsConnected)
        {
            print("ISCONNECT");
        }

        if (PhotonNetwork.InLobby)
        {
            print("InLobby");
        }

        PhotonNetwork.JoinLobby();

        UIManager.instance.Button_NormalMode.onClick.AddListener(() => OnClickNormalMode());
        UIManager.instance.Button_RankedMode.onClick.AddListener(() => OnClickRankedMode());
        UIManager.instance.Button_FindMatch.onClick.AddListener(() => OnClickFindMatch());
        UIManager.instance.Button_AcceptMatch.onClick.AddListener(() => OnClickAcceptMatch());
        UIManager.instance.Button_DelineMatch.onClick.AddListener(() => OnClickDeclineMatch());
        UIManager.instance.Button_StopFind.onClick.AddListener(() => OnClickStopFindMatch());

        OnClickNormalMode();
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(UIManager.instance.Button_NormalMode.gameObject);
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

        PhotonNetwork.JoinLobby();
        Debug.Log("OnConnectedToServer");
    }


    #region Button Function
    //GameData.instance.selectDeck.Data.deckCode


    //button find call this function
    //Ranked match start when 2 player have elo in suiable range
    void OnClickRankedMode()
    {
        print("OnClickRankedMode");
        if (gameMode != GameMode.Rank)
            gameMode = GameMode.Rank;
    }

    //button find call this function
    void OnClickNormalMode()
    {
        print("OnClickNormalMode");

        if (gameMode != GameMode.Normal)
            gameMode = GameMode.Normal;
    }


    void OnClickFindMatch()
    {

        if (GameData.instance.selectDeck != null)
        {
            

            switch (gameMode)
            {
                case GameMode.Normal:
                    StartCoroutine(FindRoom(false));
                    print("Find Normal");
                    break;
                case GameMode.Rank:
                    StartCoroutine(FindRoom(true));
                    print("Find Rank");
                    break;
            }
        }
        else
        {
            ///trigger UI
           StartCoroutine(UIManager.instance.TurnOutline(UIManager.instance.SeletedDeckOutline,0.5F,2));
            UIManager.instance.UI_FindMatch(true);
        }
        
     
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
            _myRoomCustomProperties[K_Player.DeckBlue] = GameData.instance.selectDeck.Data.deckCode;


            PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);

            PhotonNetwork.LocalPlayer.CustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Blue;
        }
        else
        {
            Debug.Log("Accept");
            //sysn to current room,because _myroomCustomProperties is local variable
            _myRoomCustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;
            _myRoomCustomProperties[K_Player.K_PlayerSide.Red] = K_Player.K_ConfirmState.AcceptMatch;
            _myRoomCustomProperties[K_Player.DeckRed] = GameData.instance.selectDeck.Data.deckCode;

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
    private void SetDataPlayerFindMatch(int elo)
    {
        Debug.Log("GetDataPlayerFindMatch()");

        _myPlayerCustomProperties[K_Player.Elo] = elo;
        _myPlayerCustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Unknow;
        PhotonNetwork.LocalPlayer.SetCustomProperties(_myPlayerCustomProperties);
        GameData.instance.elo = elo;
        UIManager.instance.Elo = elo.ToString();
    }


    void CreateRoomMatch(string elo, bool isRanked)
    {
        Debug.Log("CreateRankedRoom()");
        int eloInt = Int32.Parse(elo);
        int minElo = eloInt - eloRangesuitable / 2;
        int maxElo = eloInt + eloRangesuitable / 2;

        _myRoomCustomProperties[K_Room.EloRange] = minElo + "|" + maxElo;
        _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.Waiting;
        _myRoomCustomProperties[K_Player.K_PlayerSide.Red] = K_Player.K_ConfirmState.Waiting;
        _myRoomCustomProperties[K_Player.K_PlayerSide.Blue] = K_Player.K_ConfirmState.Waiting;
        _myRoomCustomProperties[K_Player.DeckBlue] = "";
        _myRoomCustomProperties[K_Player.DeckRed] = "";
        _myRoomCustomProperties["Ranked"] = isRanked.ToString();


        string[] listProperties = { K_Room.EloRange, K_Room.K_RoomState.key, K_Player.K_PlayerSide.Red, K_Player.K_PlayerSide.Blue, K_Player.DeckBlue, K_Player.DeckRed, "Ranked" };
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
        int eloInt = Int32.Parse(elo);
        int minElo = eloInt - eloRangesuitable / 2;
        int maxElo = eloInt + eloRangesuitable / 2;

        _myRoomCustomProperties[K_Room.EloRange] = minElo + "|" + maxElo;
        _myRoomCustomProperties[K_Room.K_RoomState.key] = K_Room.K_RoomState.Waiting;
        _myRoomCustomProperties[K_Player.K_PlayerSide.Red] = K_Player.K_ConfirmState.Waiting;
        _myRoomCustomProperties[K_Player.K_PlayerSide.Blue] = K_Player.K_ConfirmState.Waiting;
        _myRoomCustomProperties[K_Player.DeckBlue] = "";
        _myRoomCustomProperties[K_Player.DeckRed] = "";
        _myRoomCustomProperties["Ranked"] = "";
        PhotonNetwork.CurrentRoom.SetCustomProperties(_myRoomCustomProperties);
    }

    void resetPlayerProperties()
    {
        _myPlayerCustomProperties = PhotonNetwork.LocalPlayer.CustomProperties;

        _myPlayerCustomProperties[K_Player.K_PlayerSide.key] = K_Player.K_PlayerSide.Unknow;

        PhotonNetwork.LocalPlayer.SetCustomProperties(_myPlayerCustomProperties);
    }

    IEnumerator FindRoom(bool isRanked)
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
                print(elo);
                RoomInfo room = null;

                if (isRanked)
                {
                    if (roomRankedInfos.Count > 0)
                    {
                        room = roomNormalInfos.FirstOrDefault(r => isEloInRange(r.CustomProperties[K_Room.EloRange].ToString(), elo));
                    }
                }
                else
                {
                    if (roomNormalInfos.Count > 0)
                    {
                        room = NearestEloRangeInListRoom(elo, roomNormalInfos);

                    }
                }
               

                if (room != null && room.CustomProperties[K_Room.K_RoomState.key].ToString().Equals(K_Room.K_RoomState.Waiting))
                {
                    Debug.Log("FoundRoom: " + room.Name);
                    PhotonNetwork.JoinRoom(room.Name);
                    StartCoroutine(PlayerOrtherJoinRoom());
                    break;
                }
                else
                {
                    Debug.Log("NotFound");
                    CreateRoomMatch(elo,isRanked);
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
            if (PhotonNetwork.InRoom)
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
                UIManager.instance.UI_WaitingOppenent(true);
            }
            else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].ToString() == K_Room.K_RoomState.Ready)
            {
                Debug.Log("UI READY");
                UIManager.instance.UI_FindMatch(false);
                UIManager.instance.UI_ConfirmMatchmaking(true);
                UIManager.instance.UI_WaitingOppenent(false);

            }
            else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].ToString() == K_Room.K_RoomState.StartMatch)
            {
                Debug.Log("UI START");
                UIManager.instance.UI_StartMatch(true);
                UIManager.instance.UI_ConfirmMatchmaking(false);

            }
            else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].ToString() == K_Room.K_RoomState.CancelMatch)
            {
                Debug.Log("UI CANCLE");
                UIManager.instance.UI_ConfirmMatchmaking(false);
                UIManager.instance.UI_WaitingOppenent(false);

            }
        }
    }


    void ConfirmState()
    {

        if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].Equals(K_Room.K_RoomState.Ready))
        {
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
            if (PhotonNetwork.CurrentRoom.IsOpen && PhotonNetwork.CurrentRoom.IsVisible)
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    Debug.Log("CLose Room");
                    PhotonNetwork.CurrentRoom.IsOpen = false;
                    PhotonNetwork.CurrentRoom.IsVisible = false;
                }
                else
                {
                    switch (gameMode)
                    {
                        case GameMode.Normal:
                            roomNormalInfos.Remove(PhotonNetwork.CurrentRoom);
                            break;
                        case GameMode.Rank:
                            roomRankedInfos.Remove(PhotonNetwork.CurrentRoom);
                            break;
                    }
                   
                }
            }
            else
            {
                Debug.Log("Leave");
                PhotonNetwork.LeaveRoom();
            }
        }
        else if (PhotonNetwork.CurrentRoom.CustomProperties[K_Room.K_RoomState.key].Equals(K_Room.K_RoomState.StartMatch))
        {
            if(PhotonNetwork.IsMasterClient)
                    PhotonNetwork.LoadLevel("Match");
            //SceneManager.LoadScene("Match");
        }
        //Debug.Log("RoomID: " + PhotonNetwork.CurrentRoom.Name + "\n Openn: " + PhotonNetwork.CurrentRoom.IsOpen + "\n Isvisiable: " + PhotonNetwork.CurrentRoom.IsVisible);

        //leave room when room close

    }

    #region Orther
    private bool isEloInRange(string eloRange, string elo)
    {
        List<string> strings = eloRange.Trim().Split('|').ToList();

        if (strings.Count == 2)
        {
            int minElo = Int32.Parse(strings[0]);
            int maxElo = Int32.Parse(strings[1]);

            int eloInt = Int32.Parse(elo);

            Debug.Log(minElo + "-" + maxElo + "VS " + elo);

            return eloInt >= minElo && eloInt <= maxElo;
        }
        else
        {
            Debug.LogError("Split Elo is ERORR");
            return false;
        }
    }

    private RoomInfo NearestEloRangeInListRoom(string elo, List<RoomInfo> roomInfos)
    {
        print("NearestEloRangeInListRoom");
        int eloInt = Int32.Parse(elo);
        string[] array = roomInfos.Select(a => a.CustomProperties[K_Room.EloRange].ToString()).ToArray();
        int[] elos = new int[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            print("|"+ array[i].Split(',')[0] + "|");
            // Note that this is assuming valid input
            // If you want to check then add a try/catch 
            // and another index for the numbers if to continue adding the others (see below)
            elos[i] = Int16.Parse(array[i].Split('|')[0].Trim());
        }

        int indexRoom = CommonFunction.FindIndexClosestNumber(elos, eloInt);
        return roomInfos[indexRoom];
    }


    #endregion

    #region CallBack

    //Room
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (RoomInfo a in roomList)
        {
            if (roomNormalInfos.Count > 0)
            {
                string idRoom = a.Name;
                RoomInfo room = roomNormalInfos.Find(a => a.Name.Equals(idRoom));
                if (room != null )
                {
                    int index = roomNormalInfos.IndexOf(room);
                    roomNormalInfos.RemoveAt(index);
                }

                //remove room have been remove form list
            }

            if (!a.RemovedFromList && a.CustomProperties["Ranked"].ToString().Equals("False"))
                roomNormalInfos.Add(a);
        }

        //sort list room
        roomNormalInfos.OrderBy(a => Int32.Parse(a.CustomProperties[K_Room.EloRange].ToString()));

        ///////////////////////////////////////////////
        ///
        foreach (RoomInfo a in roomList)
        {
            if (roomRankedInfos.Count > 0)
            {
                string idRoom = a.Name;
                RoomInfo room = roomRankedInfos.Find(a => a.Name.Equals(idRoom));
                if (room != null )
                {
                    int index = roomRankedInfos.IndexOf(room);
                    roomRankedInfos.RemoveAt(index);
                }

                //remove room have been remove form list
            }

            if (!a.RemovedFromList && a.CustomProperties["Ranked"].ToString().Equals("True"))
                roomRankedInfos.Add(a);
        }

        //sort list room
        roomRankedInfos.OrderBy(a => Int32.Parse(a.CustomProperties[K_Room.EloRange].ToString()));
        print("Room Normal: "+roomNormalInfos.Count);
        print("Room Ranked: " + roomRankedInfos.Count);
    }


    public override void OnCreatedRoom()
    {
        Debug.Log("OnCreatedRoom()");
        UIManager.instance.UI_WaitingOppenent(true);
    }

    public override void OnJoinedRoom()
    {
        //UI_roomID.text = PhotonNetwork.CurrentRoom.Name;
        Debug.Log("JoinRoom");
    }

    public override void OnLeftRoom()
    {
        //UI_roomID.text = "";
        Debug.Log("LeftRoom");
        
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("JoinedLobby");
        //PlayFabAuth.instance.GetUserData("Elo", GetDataPlayerFindMatch);
        PlayFabAuth.instance.GetElo(SetDataPlayerFindMatch);
        UIManager.instance.UI_WaitingOppenent(false);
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

    public static readonly string DeckRed = "DECKRED";
    public static readonly string DeckBlue = "DECKBLUE";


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
