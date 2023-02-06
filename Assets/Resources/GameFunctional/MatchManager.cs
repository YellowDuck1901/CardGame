using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MatchManager;

public class MatchManager : MonoBehaviour
{
    public enum MatchStatus
    {
        StartMatch, DrawPhase, ResourcePhase, PlayPhase
    }

    CardPlayer playerBule;
    CardPlayer playerRed;

    public static MatchStatus matchStatus;

    #region Match Setting
    [SerializeField] int numberCardStart = 5;

    [Header("Red Player")]
    public ActionField.FieldType typeActionRed;
    public List<ActionField> actionFieldsRed;
    public List<SummonField> summonFieldsRed;

    [Space(20f)]
    [Header("Blue Player")]
    public ActionField.FieldType typeActionBlue;
    public List<ActionField> actionFieldsBlue;
    public List<SummonField> summonFieldsBlue;
    #endregion

    private void Start()
    {
        this.RegisterListener(EventID.OnPlayerInit, (parm) => SetPlayerReperence());
    }

    /// <summary>
    /// Observer Pattern || ID: OnPlayerInit
    /// Call every CardPlay (player) Init
    /// </summary>
    void SetPlayerReperence()
    {
        Debug.Log("EventID OnPlayerInit: MatchManager -- SetPlayerReperence()");
        //new player is last player in list
        if(ManagerPlayer.Instance.listPlayer.Count == 2)
        {
            List<CardPlayer> listPlayer = ManagerPlayer.Instance.listPlayer.ToList();
            playerBule = listPlayer[0].GetComponent<CardPlayer>();
            playerRed = listPlayer[1].GetComponent<CardPlayer>();
            SetField_HandReperence();
        }
      
    }


    void SetField_HandReperence()
    {
        foreach (SummonField field in summonFieldsBlue)
        {
            field.hand = playerBule.hand;
        }

        foreach (SummonField field in summonFieldsRed)
        {
            field.hand = playerRed.hand;
        }
    }

    void ChangeActionField(List<ActionField> actionFields, ActionField.FieldType fieldType)
    {
        if (actionFieldsRed[0].type != fieldType)
        {
            foreach (ActionField actionField in actionFields)
            {
                actionField.type = fieldType;
            }
        }
    }

    IEnumerator Match()
    {
        matchStatus = MatchStatus.StartMatch;

        while (true)
        {
            GameObject[] listPlayer = GameObject.FindGameObjectsWithTag("Player");

            if (listPlayer.Length == 2)
            {
                playerBule = listPlayer[0].GetComponent<CardPlayer>();
                playerRed = listPlayer[1].GetComponent<CardPlayer>();
                break;
            }
            else
            {
                yield return null;
            }
        }


        //wating gen deck
        while (!(playerBule.deck.finishCardDataLoad && playerRed.deck.finishCardDataLoad))
        {
            yield return null;
        }
        yield return new WaitForSeconds(1);

        playerBule.deck.genaratorCardInDeck();
        playerRed.deck.genaratorCardInDeck();

        matchStatus = MatchStatus.DrawPhase;
        DrawPhase(numberCardStart, playerBule);
        DrawPhase(numberCardStart, playerRed);

        matchStatus = MatchStatus.PlayPhase;
    }

    public void Gena()
    {
        
    }

    public void DrawPhase(int amount,CardPlayer player)
    {
        for(int i = 0; i<amount; i++)
        {
            player.hand.drawCard();
        }
    }

    public static void ProvideResourcePhase()
    {
        //provide mana or hp or etc
    }

    //playphase > round > turn
    public static void PlayPhase()
    {
        round();
    }

    public static void round()
    {
        //quy dinh ai di truoc, ai phong thu va ai tan cong
    }

    public static void turn()
    {

    }

}
