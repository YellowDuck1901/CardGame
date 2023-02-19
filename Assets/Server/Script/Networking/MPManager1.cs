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

public class MPManager1 : MonoBehaviourPunCallbacks
{
    public string gameVersion;

    public TextMeshProUGUI connectionState;
    public TextMeshProUGUI UI_roomID;

    public Button buttonFindMatch;
    public Button buttonAcceptMatch;
    public Button buttonDeclinetMatch;
    public Button buttonLeaveRoom;

    public PlayFabAuth auth;

    public GameObject[] disableOnConnected;
    public GameObject[] enableOnConnected;
    public GameObject[] disableOnJoinRoom;

    //List<PlayerFindMatch> listPlayerFindMatch = new List<PlayerFindMatch>();
    List<RoomInfo> roomInfos= new List<RoomInfo>();
    ExitGames.Client.Photon.Hashtable _myCustomProperties = new ExitGames.Client.Photon.Hashtable();
    bool isConnected = false;
    bool isWaiting, isAccept, isDecline;

    [Header("Matching Setting")]
    public int limitTimeout;
    public int eloRangesuitable;


    // Start is called before the first frame update
    void Start()
    {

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

    public override void OnJoinedLobby()
    {
        Debug.Log("OnJoinedLobby");
        isConnected = true;
    }


    private void FixedUpdate()
    {
        //update connection state every fixupdate
        connectionState.text = PhotonNetwork.NetworkClientState.ToString();
        
        //user should see this
        //connectionState.text = PhotonNetwork.connectionState.ToString();

    }

    #region Find Match Procedure

    /// <summary>
    /// Button Find Match Clicked
    /// ==> OnFindMatch ==> OnJoinedRoom ==> GetUserData() ==> initPlayerFindMatch() -set custom properties- ==> OnPlayerPropertiesUpdate()  ==> FindMatchQueue()
    ///
    /// 
    /// </summary>
    public void OnFindMatch()
    {
        RoomInfo room = roomInfos.FirstOrDefault(r => r.Name == "Queue");
        if (room != null) //room queue already created
        {
            JoinRoomQueue();
        }
        else //create room queue
        {
            CreateRoomQueue();
        }
    }

    /// <summary>
    /// Player Find Match Init
    /// </summary>
    public void initPlayerFindMatch(string elo)
    {

        Debug.Log("initPlayerFindMatch");
        _myCustomProperties["Elo"] = elo;
        _myCustomProperties["RoomID"] = "Queue";

        PhotonNetwork.SetPlayerCustomProperties(_myCustomProperties);

    }

    IEnumerator IE_FindMatchQueue(int limitTimeout, int eloRangesuitable)
    {
        Debug.Log("FindMatchQueue");
        int timer = 0;
        bool foundMatch = false;
        //player join room queue
       

        while (!foundMatch)
        {
            Photon.Realtime.Player player = PhotonNetwork.LocalPlayer;

            //Joinned Room && Room is Room queue
            if (PhotonNetwork.CurrentRoom != null && player.CustomProperties["RoomID"].Equals("Queue"))
            {
                List<Photon.Realtime.Player> listPlayer = PhotonNetwork.PlayerList.ToList();
                Debug.Log("Timer: " + timer + " |" + listPlayer.Count + " || Find...");

                //queue have more than two player and 
                if (listPlayer.Count >= 2)
                {
                    // Find opponents instantly 
                    if (timer >= limitTimeout)
                    {
                        Debug.Log("Find instantly");
                        List<Photon.Realtime.Player> listSorted = listPlayer.OrderBy(x => Int32.Parse(x.CustomProperties["Elo"].ToString())).ToList();

                        int index = listSorted.FindIndex(a => a == player);

                        int indexOpponent;

                        if (index == 0) indexOpponent = index + 1; //case index is first element
                        else if (index == listPlayer.Count - 1) indexOpponent = index - 1; //case index is last element
                        else if (Int32.Parse(listSorted[index].CustomProperties["Elo"].ToString()) - Int32.Parse(listSorted[index - 1].CustomProperties["Elo"].ToString())
                                    > Int32.Parse(listSorted[index + 1].CustomProperties["Elo"].ToString()) - Int32.Parse(listSorted[index].CustomProperties["Elo"].ToString())) //orther case, compare before element or after element is closest element elo
                        {
                            indexOpponent = index + 1;
                        }
                        else indexOpponent = index - 1;

                         FoundOpponent(player, listSorted[indexOpponent]);
                        foundMatch = true;
                        break;
                    }
                    else
                    {
                        Debug.Log("Find Normal");
                        int eloPlayer = Int32.Parse(PhotonNetwork.LocalPlayer.CustomProperties["Elo"].ToString());
                        Debug.Log((eloPlayer - eloRangesuitable) + " - " + (eloPlayer + eloRangesuitable));

                        if (PhotonNetwork.PlayerListOthers.Length > 0)
                        {
                            foreach (Photon.Realtime.Player playerOpponent in PhotonNetwork.PlayerListOthers)
                            {
                                int elo = Int32.Parse(playerOpponent.CustomProperties["Elo"].ToString());
                                Debug.Log("Elo: " + elo);

                                if (Enumerable.Range(eloPlayer - eloRangesuitable, eloRangesuitable * 2).Contains(elo))
                                {
                                    FoundOpponent(player, playerOpponent);
                                    foundMatch = true;
                                    break;
                                }
                                else
                                {
                                    Debug.Log("Not in range");
                                }
                            }
                        }
                    }
                }
            }

            yield return new WaitForSeconds(1f);
            timer++;
        }

        
    }

    public void ButtonOnclick_Accept()
    {
        if (isWaiting)
        {
            isWaiting = !isWaiting;

            AcceptMatch();
        }
    }

    public void ButtonOnclick_Decline()
    {
        if (isWaiting)
        {
            isWaiting = !isWaiting;
            DeclineMatch();
            
        }
    }




    void FoundOpponent(Photon.Realtime.Player p1, Photon.Realtime.Player p2)
    {
        ExitGames.Client.Photon.Hashtable _LocalPlayerCustomProperties = new ExitGames.Client.Photon.Hashtable();
        ExitGames.Client.Photon.Hashtable _OrtherPlayerCustomProperties = new ExitGames.Client.Photon.Hashtable();

        _LocalPlayerCustomProperties["StatusMatchMaking"] = "Waiting";
        _OrtherPlayerCustomProperties["StatusMatchMaking"] = "Waiting";

        PhotonNetwork.SetPlayerCustomProperties(_LocalPlayerCustomProperties);
        p2.SetCustomProperties(_OrtherPlayerCustomProperties);


      
    }

    IEnumerator IE_WaitingAcceptOrDecline()
    {
        string roomId = PhotonNetwork.LocalPlayer.CustomProperties["RoomID"].ToString();
        List<Photon.Realtime.Player> listPlayer = PhotonNetwork.PlayerList.ToList();

        Photon.Realtime.Player playerOpponent = listPlayer.Find(a => a.CustomProperties["RoomID"].ToString().Equals(roomId));

        Debug.Log("Waiting Accept or Decline Match");
        while (true)
        {
            Debug.Log("Waiting...");
            string localStatusMatchMaking = PhotonNetwork.LocalPlayer.CustomProperties["StatusMatchMaking"].ToString();
            string opponentStatusMatchMaking = PhotonNetwork.LocalPlayer.CustomProperties["StatusMatchMaking"].ToString();

            ////////////check here
            if (localStatusMatchMaking.Equals("Accept") && opponentStatusMatchMaking.Equals("Accept"))
            {
                Debug.Log("Accept Match");
                InitMatch(PhotonNetwork.LocalPlayer, playerOpponent);
                isAccept = !isAccept;
                break;
            }
            else if(localStatusMatchMaking.Equals("Decline") || opponentStatusMatchMaking.Equals("Decline"))
            {
                Debug.Log("Decline");
                    isDecline = !isDecline;
                    break;
            }

            //if (isAccept)
            //{
            //    Debug.Log("Accept");
            //    InitMatch(PhotonNetwork.LocalPlayer, playerOpponent);
            //    isAccept = !isAccept;
            //    break;
            //}
            //else if (isDecline)
            //{
            //    Debug.Log("Decline");
            //    isDecline = !isDecline;
            //    break;
            //}

            yield return null;
        }
    }

    void AcceptMatch()
    {
        ExitGames.Client.Photon.Hashtable _LocalPlayerCustomProperties = new ExitGames.Client.Photon.Hashtable();
        _LocalPlayerCustomProperties["StatusMatchMaking"] = "Accept";
        PhotonNetwork.SetPlayerCustomProperties(_LocalPlayerCustomProperties);
    }

    void DeclineMatch()
    {
        ExitGames.Client.Photon.Hashtable _LocalPlayerCustomProperties = new ExitGames.Client.Photon.Hashtable();
        _LocalPlayerCustomProperties["StatusMatchMaking"] = "Decline";
        PhotonNetwork.SetPlayerCustomProperties(_LocalPlayerCustomProperties);
    }

    void InitMatch(Photon.Realtime.Player p1, Photon.Realtime.Player p2)
    {
        Debug.Log("Found");

        ExitGames.Client.Photon.Hashtable _LocalPlayerCustomProperties = new ExitGames.Client.Photon.Hashtable();
        ExitGames.Client.Photon.Hashtable _OrtherPlayerCustomProperties = new ExitGames.Client.Photon.Hashtable();

        string roomID = CommonFunction.getNewId();

        //p1
        _LocalPlayerCustomProperties["RoomID"] = roomID;
        _LocalPlayerCustomProperties["HostRoom"] = "True";

        PhotonNetwork.SetPlayerCustomProperties(_LocalPlayerCustomProperties);

        //p2
        _OrtherPlayerCustomProperties["RoomID"] = roomID;
        _OrtherPlayerCustomProperties["HostRoom"] = "False";
        p2.SetCustomProperties(_OrtherPlayerCustomProperties);
    }

    #endregion


    //ROOM
    //public void CreateORJoin()
    //{
    //    PhotonNetwork.JoinRandomRoom();
    //}

    //public override void OnJoinRandomFailed(short returnCode, string message)
    //{
    //    Debug.Log("Failed Join Random Room");
    //    RoomOptions roomOptions = new RoomOptions
    //    {
    //        MaxPlayers = 4,
    //        IsVisible = true
    //    };
    //    int roomID = UnityEngine.Random.Range(0, 3000);
    //    PhotonNetwork.CreateRoom("Room " + roomID, roomOptions, TypedLobby.Default);
    //    Debug.Log("Create Room");
    //}
    //public override void OnJoinedRoom()
    //{

    //    foreach (GameObject obj in disableOnJoinRoom)
    //    {
    //        obj.SetActive(false);
    //    }

    //    //khoi tao player voi ten prefab 
    //    this.PostEvent(EventID.OnJoinRoom);

    //}

    //===============================================================
    public string CreateRoomMatch(string roomID)
    {
        Debug.Log("Create Room");
        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = 2,
            IsVisible = true
        };
        PhotonNetwork.CreateRoom(roomID, roomOptions, TypedLobby.Default);
        return roomID;
    }

    public void CreateRoomQueue()
    {
        Debug.Log("Create Room Queue");
        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = 0,
            BroadcastPropsChangeToAll = true,
            PublishUserId= true,
            IsVisible = true
        };
        PhotonNetwork.CreateRoom("Queue", roomOptions,null);
    }

    public void JoinRoomMatch(string roomID)
    {
        Debug.Log("Join Room Match ID: "+roomID);

        PhotonNetwork.JoinRoom(roomID);
    }

    public void JoinRoomQueue()
    {
        Debug.Log("Join Room Queue");

        PhotonNetwork.JoinRoom("Queue");
    }

    IEnumerator IE_JoinRoomMatch(string id)
    {
        bool isLeaving = false;
        while (true)
        {
            if(PhotonNetwork.CurrentRoom != null && !isLeaving)
            {
                isLeaving = true;
               PhotonNetwork.LeaveRoom();
            }
            else if(PhotonNetwork.CurrentRoom == null && isConnected && PhotonNetwork.IsConnectedAndReady) 
            {
                RoomInfo room = roomInfos.FirstOrDefault(r => r.Name == PhotonNetwork.LocalPlayer.CustomProperties["RoomID"].ToString());
                if (room != null) //room queue already created
                {
                    JoinRoomMatch(id);
                    break;
                }
            }
            yield return null;
        }
    }

    IEnumerator IE_CreateRoomMatch(string id)
    {
        bool isLeaving = false;
        while (true)
        {
            if (PhotonNetwork.CurrentRoom != null && !isLeaving)
            {
                isLeaving = true;
                PhotonNetwork.LeaveRoom();
            }
            else if (PhotonNetwork.CurrentRoom == null && isConnected && PhotonNetwork.IsConnectedAndReady)
            {
                CreateRoomMatch(id);
                break;
            }
            yield return null;
        }
    }



    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.Log("Failed Join Room");

        //RoomInfo room = roomInfos.FirstOrDefault(r => r.Name == PhotonNetwork.LocalPlayer.CustomProperties["RoomID"].ToString());
        //if (room != null) //room queue already created
        //{
        //    Debug.Log("Room Match Exits");
        //    JoinRoom(PhotonNetwork.LocalPlayer.CustomProperties["RoomID"].ToString());
        //}
        //else //create room queue
        //{
        //    Debug.Log("Room Match not exits");
        //    CreateRoom(PhotonNetwork.LocalPlayer.CustomProperties["RoomID"].ToString());
        //}

    }

    public override void OnJoinedRoom()
    {
        Debug.Log("On Join Room");

        if (PhotonNetwork.CurrentRoom.Name.Equals("Queue"))
        {
            Debug.Log(" Join Queue Room");
            foreach (GameObject obj in disableOnJoinRoom)
            {
                obj.SetActive(false);
            }

            PlayFabAuth.GetUserData("Elo", initPlayerFindMatch);
        }
        else
        {
            Debug.Log("Join Match Room");
            UI_roomID.text = PhotonNetwork.CurrentRoom.Name;
        }
        //khoi tao player voi ten prefab 
    }

    public override void OnLeftRoom()
    {
        isConnected = false;
        Debug.Log("Leave Room ");
    }


    public override void OnPlayerPropertiesUpdate(Photon.Realtime.Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        Debug.Log("OnPlayerPropertiesUpdate");
        if(targetPlayer!= null && targetPlayer == PhotonNetwork.LocalPlayer)
        {
            if (changedProps.ContainsKey("RoomID") )
            {
                string roomID = targetPlayer.CustomProperties["RoomID"].ToString();
                Debug.Log("New RoomID: "+ roomID);

                if (roomID.Equals("Queue")) //room id present is Queue
                {
                    StartCoroutine(IE_FindMatchQueue(limitTimeout, eloRangesuitable));
                }
                else if(!roomID.Equals("Queue") && changedProps.ContainsKey("HostRoom"))
                {
                    string host = targetPlayer.CustomProperties["HostRoom"].ToString();

                    if (host.Equals("True"))
                    {
                        StartCoroutine(IE_CreateRoomMatch(roomID));
                    }
                    else
                    {
                        StartCoroutine(IE_JoinRoomMatch(roomID));
                    }
                }
            }

            if (changedProps.ContainsKey("FoundMatch"))
            {
                string foundMatchStatus = targetPlayer.CustomProperties["StatusMatchMaking"].ToString();
                if (foundMatchStatus.Equals("Waiting"))
                {
                    buttonAcceptMatch.gameObject.SetActive(true);
                    buttonDeclinetMatch.gameObject.SetActive(true);
                    buttonLeaveRoom.gameObject.SetActive(false);
                    buttonFindMatch.gameObject.SetActive(false);

                    isWaiting = true;

                    Debug.Log("OnUpdate: Waiting");

                }
                else 
                {
                    buttonAcceptMatch.gameObject.SetActive(false);
                    buttonDeclinetMatch.gameObject.SetActive(false);
                    buttonLeaveRoom.gameObject.SetActive(true);
                    buttonFindMatch.gameObject.SetActive(false);

                    Debug.Log("OnUpdate: Orther Status");

                    StartCoroutine(IE_WaitingAcceptOrDecline());

                    if (foundMatchStatus.Equals("Accept"))
                    {
                        isAccept = true;
                        Debug.Log("OnUpdate: Accept");

                    }
                    else if (foundMatchStatus.Equals("Decline"))
                    {
                        isDecline = true;
                        Debug.Log("OnUpdate: Decline");

                    }
                }
            }
        }
        else
        {
            Debug.Log("Changed");
        }
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        Debug.Log("List Room Update");
        base.OnRoomListUpdate(roomList);
        roomInfos = roomList;

    }
}

//public class PlayerFindMatch
//{
//    public string id { get; set; }
//    public int elo { get; set; }
//    public int time { get; set; }

//    public string roomID { get; set; }


//    public PlayerFindMatch opponent
//    {
//        get { return opponent; }
//        set
//        {
//            if (opponent == null)
//            {
//                opponent = value;
//                value.opponent = this;
//            }
//        }
//    } 

//}
