using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PlayFabRanking : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Lose_SendLeader()
    {
        SendLeaderBoard(-15);
        yield return new WaitForSeconds(1);
    }

    public void Lose_RunSendleaderBoard()
    {
        StartCoroutine(Lose_SendLeader());
    }
    IEnumerator Win_SendLeader()
    {
        SendLeaderBoard(20);
        yield return new WaitForSeconds(1);
    }

    public void Win_RunSendleaderBoard()
    {
        StartCoroutine(Win_SendLeader());
    }

    public void SendLeaderBoard(int elo)
    {
        Debug.Log("Da chay vao ham SendLeaderBoard");

        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate> { new StatisticUpdate
            {
                StatisticName = "Rank",
                Value = elo
            } }
        };
        PlayFabClientAPI.UpdatePlayerStatistics(request, OnLeaderBoardUpdate, OnLeaderBoardErorr);
    }

    void OnLeaderBoardErorr(PlayFabError error)
    {
        Debug.Log("error");  
        Debug.Log(error.GenerateErrorReport());
    }

    void OnLeaderBoardUpdate(UpdatePlayerStatisticsResult result)
    {
        Debug.Log("Leaderboard Successfull");
    }

    public void GetLeaderboard()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "Rank",
            StartPosition = 0,
            MaxResultsCount= 10,
        };
        PlayFabClientAPI.GetLeaderboard(request, OnLeaderboardGet, OnLeaderBoardErorr);    
    }

    void OnLeaderboardGet(GetLeaderboardResult result)
    {
        foreach(var item in result.Leaderboard)
        {
            Debug.Log(item.Position + " " + item.PlayFabId + " " + item.StatValue); ;
        }
    }

    IEnumerator IE_GetLeaderboardGet()
    {
        GetLeaderboard();
        yield return new WaitForSeconds(5);
    }

    public void Run_GetLeaderboardGet()
    {
        StartCoroutine(IE_GetLeaderboardGet());
    }

    /*
     elo la so elo cua nguoi choi
     partRank la so muc do trong 1 khung rank
     eloToUpLevelRank la so khoang cach giua 2 muc rank 
     */

    string[] rank = { "Topaz", "Spinel", "Aquamarine", "Emerald", "Ruby", "Sapphire", "Diamond" };
    void CalRank(int elo, int partRank, int eloToUpLevelRank)
    {
        int rankIndex = elo / (eloToUpLevelRank * partRank);
        int levelIndex = (elo % eloToUpLevelRank) / (eloToUpLevelRank / partRank) + 1;

        Debug.Log(rank[rankIndex]);
        Debug.Log("Level " + levelIndex);
    }
    IEnumerator IE_GetRank()
    {
        CalRank(777,4,100);
        yield return new WaitForSeconds(1);
    }

    public void Run_GetRank()
    {
        StartCoroutine(IE_GetRank());
    }
}
