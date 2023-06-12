using PlayFab;
using PlayFab.ClientModels;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class PlayFabFriends : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void DisplayPlayFabError(PlayFabError error) { Debug.Log(error.GenerateErrorReport()); }
    void DisplayError(string error) { Debug.LogError(error); }
    //[SerializeField]
    //Transform friendScrollView;
    //List<PlayFab.ClientModels.FriendInfo> myFriends;
    //void DisplayFriends(List<PlayFab.ClientModels.FriendInfo> friendsCache)
    //{
    //    foreach (PlayFab.ClientModels.FriendInfo fr in friendsCache)
    //    {
    //        bool isFound = false;
    //        if(myFriends != null)
    //        {
    //            foreach (PlayFab.ClientModels.FriendInfo myf in friendsCache)
    //            {
    //                if (myf.FriendPlayFabId == fr.FriendPlayFabId)
    //                {
    //                    isFound = true;
    //                }
    //            }
    //        }

    //        if (!isFound)
    //        {
    //            GameObject list = Instantiate(listingPrefab, friendScrollView);
    //            ListingPrefab temp = list.GetComponent<ListingPrefab>();
    //            //Debug.Log(temp.playerNameText);
    //            //Debug.Log(fr.TitleDisplayName);
    //            temp.playerNameText.text = fr.TitleDisplayName;
    //            //temp.playerLevelText.text = fr.PlayerLevel.ToString();
    //            //temp.playerRankText.text = fr.PlayerRank.ToString();
    //        }
    //    }
    //    myFriends = friendsCache;
    //}


    IEnumerator WaitForFriend()
    {
        GetFriends();
        yield return new WaitForSeconds(5);
    }

    //đây là hàm chạy list friends
    public void RunWaitFunction()
    {
        StartCoroutine(WaitForFriend());
    }

    List<PlayFab.ClientModels.FriendInfo> _friends = null;
    void GetFriends()
    {
        PlayFabClientAPI.GetFriendsList(new PlayFab.ClientModels.GetFriendsListRequest
        {
            IncludeSteamFriends = false,
            IncludeFacebookFriends = false,
            XboxToken = null
        }, result => {
            _friends = result.Friends;
            foreach(var friend in _friends)
            {
                Debug.Log(friend.Username);
                Debug.Log(friend.FriendPlayFabId);
            }
            /*DisplayFriends(_friends);*/ // triggers your UI
        }, DisplayPlayFabError);
    }

    enum FriendIdType { PlayFabId, Username ,DisplayName };

    void AddFriend(FriendIdType idType, string friendId)
    {
        var request = new PlayFab.ClientModels.AddFriendRequest();
        switch (idType)
        {
            case FriendIdType.PlayFabId:
                request.FriendPlayFabId = friendId;
                break;
            case FriendIdType.Username:
                request.FriendUsername = friendId;
                break;
            case FriendIdType.DisplayName:
                request.FriendTitleDisplayName = friendId;
                break;
        }
        // Execute request and update friends when we are done
        PlayFabClientAPI.AddFriend(request, result => {
            Debug.Log("Friend added successfully!");
        }, DisplayPlayFabError);
    }


    //đây là hàm chạy add friend
    public void SubmitFrReq()
    {
        AddFriend(FriendIdType.Username, "tumy19");
    }

    void RemoveFriend(FriendInfo friendInfo)
    {
        Debug.Log("remove" + friendInfo.FriendPlayFabId);
        PlayFabClientAPI.RemoveFriend(new RemoveFriendRequest
        {
            FriendPlayFabId = friendInfo.FriendPlayFabId
        }, result =>
        {
            _friends.Remove(friendInfo);
            Debug.Log("Friend remove successfully!");
        }, DisplayPlayFabError);
    }

    IEnumerator RemoveFriends()
    {
        yield return StartCoroutine(WaitForFriend());
        string playFabId = "783226D757A49054";
        FriendInfo selectedFriend = _friends.Find(friend => friend.FriendPlayFabId == playFabId);
        Debug.Log("remove void" + selectedFriend.Username);
        RemoveFriend(selectedFriend);
    }

    //hàm delete friends
    public void DeleteFriend()
    {
        StartCoroutine(RemoveFriends());
    }
}

