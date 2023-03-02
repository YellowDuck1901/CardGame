using ExitGames.Client.Photon;
using JetBrains.Annotations;
using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static K_Player;
using static MatchManager;

public class MatchManager : MonoBehaviourPunCallbacks
{

    public CardPlayer redPlayer;
    public CardPlayer bluePlayer;

    public Vector3 positionBlue;
    public Vector3 rotationBlue;

    public Vector3 positionRed;
    public Vector3 rotationRed;

    public GameObject blueSide;
    public GameObject redSide;

    #region Match State
    public int round = 0;
    public static string turn;
    public static bool rightAttackBlueSide;
    public static bool rightAttackRedSide;

    #endregion


    #region Match Setting
    [SerializeField] int numberCardDrawBeginMatch = 1;

    [SerializeField] int minMana = 0;
    [SerializeField] int maxMana = 10;
    [SerializeField] int initialMana = 0;
    [SerializeField] int manaIncreasePerRound = 1;


    [SerializeField] int minHP = 0;
    [SerializeField] int maxHP = 1000;
    [SerializeField] int initialHP = 20;

    [Header("Red Side")]
    public FightZone.FieldType typeActionRed;
    public List<FightZone> FightZonesRed;
    public List<SummonZone> summonZonesRed;

    [Space(20f)]
    [Header("Blue Side")]
    public FightZone.FieldType typeActionBlue;
    public List<FightZone> FightZonesBlue;
    public List<SummonZone> summonZonesBlue;
    #endregion


    //use for find game object side in editor
    public static string blueSideGameObjectName;
    public static string redSideGameObjectName;
    
    //defind what side of local client side
    public static string localPlayerSide;

    private void Start()
    {
        blueSideGameObjectName = blueSide.name;
        redSideGameObjectName = redSide.name;


        //this.RegisterListener(EventID.OnBeginMatch, (parm) => SetPlayerReperence());
        StartCoroutine(InitalGameProcess());
    }


    IEnumerator InitalGameProcess()
    {
        yield return StartCoroutine(BeginMatch());
        //yield return StartCoroutine(MiddleMatch());
        //yield return StartCoroutine(EndMatch());
    }

    #region Match 
    IEnumerator BeginMatch()
    {
        print("BeginMatch");


        //Create player
        yield return StartCoroutine(PlayerInit());

        //wait player finish setup 
        while (true)
        {
            if (redPlayer != null && bluePlayer != null)
            {
                //Set up Field
                SetUpField();

                string deckRed = PhotonNetwork.CurrentRoom.CustomProperties[K_Player.DeckBlue].ToString();
                string deckBlue = PhotonNetwork.CurrentRoom.CustomProperties[K_Player.DeckRed].ToString();

                print("===================Blue==============");
                yield return StartCoroutine(bluePlayer.deck.getCardDataInDeck(deckBlue));

                print("===================REd==============");
                yield return StartCoroutine(redPlayer.deck.getCardDataInDeck(deckRed));
                //create card in deck
                if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
                {
                    yield return StartCoroutine(bluePlayer.deck.CreateMonsterCardsInDeck());
                }
                else if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
                {
                    yield return StartCoroutine(redPlayer.deck.CreateMonsterCardsInDeck());
                }

                break;
                ////wait for monster card of two deck finish set monster data
                //if (redPlayer.deck.monsterCards.Any(a => a.MonsterData == null) || bluePlayer.deck.monsterCards.Any(a=>a.MonsterData ==null))
                //{
                //    break;
                //}
                //yield return new WaitForSeconds(0.1f);
            }
            yield return null;
        }

        //provide initial resource
        yield return StartCoroutine(ProvideHP(initialHP,bluePlayer));
        yield return StartCoroutine(ProvideHP(initialHP, redPlayer));
        yield return StartCoroutine(ProvideMP(initialMana, bluePlayer));
        yield return StartCoroutine(ProvideMP(initialMana, redPlayer));
        //draw amout of card when start match


    }

    IEnumerator MiddleMatch()
    {
        print("MiddleMatch");
        yield return StartCoroutine(BeginRound());
        yield return StartCoroutine(MiddleRound());
        yield return StartCoroutine(EndRound());
    }

    IEnumerator EndMatch()
    {
        print("EndMatch");
        yield return null;
    }
    #endregion

    #region Round 
    IEnumerator BeginRound()
    {
        print("BeginRound");
        round++;

        //draw phase
        if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
        {
            yield return StartCoroutine(DrawPhase(1, bluePlayer));

        }
        else if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
        {
            yield return StartCoroutine(DrawPhase(1, redPlayer));
        }

        //provide Mana
        yield return StartCoroutine(ProvideMP(1, bluePlayer));
        yield return StartCoroutine(ProvideMP(1, redPlayer));

        yield return null;
    }

    IEnumerator MiddleRound()
    {
        print("MiddleRound");

        //get frist turn 
        turn = GetFirstTurnOfRound();

        yield return StartCoroutine(TurnProcess());

        //summon 
        //atk ( monster in fight field > 0)


        yield return null;
    }
    IEnumerator EndRound()
    {
        print("EndRound");
        yield return null;
    }
    #endregion

    #region Turn

    IEnumerator TurnProcess()
    {
        yield return null;
    }

    #endregion

    #region Phase 
    /// <summary>
    /// Draw amount of card when begin of Match
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="bluePlayer"></param>
    /// <param name="redPlayer"></param>
    /// <returns></returns>
    IEnumerator DrawPhase(int amount, CardPlayer player)
    {
        print("DrawPhase");
        object[] datas = new object[] {amount, player.photonView.ViewID};
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent(RaiseEvent.DRAW_CARD_EVENT, datas, raiseEventOptions, SendOptions.SendUnreliable);
        yield return null;
    }
    /// <summary>
    /// Provide Resource include Mana and HP equal to setting match
    /// </summary>
    /// <returns></returns>
    IEnumerator ProvideHP(int amount, CardPlayer cardPlayer)
    {
        //Provide HP Step
        cardPlayer.hp.Number += amount;
        yield return null;
    }

    IEnumerator ProvideMP(int amount, CardPlayer cardPlayer)
    {
        //Provide HP Step
        cardPlayer.mana.Number += amount;
        yield return null;
    }

    //IEnumerator ProvideResoucePhase()
    //{
    //    print("ProvideResoucePhase");
    //    //Provide HP Step
    //    bluePlayer.hp._HP = initialHP;
    //    bluePlayer.hp._HP = initialHP;
    //    redPlayer.hp._HP = initialHP;
    //    redPlayer.hp._HP = initialHP;
    //    yield return null;
    //}


    #endregion

    /// <summary>
    /// Initial Player, field, deck.
    /// </summary>
    /// <returns></returns>
    IEnumerator PlayerInit()
    {
        Debug.Log("PlayerInit");
        localPlayerSide = PhotonNetwork.LocalPlayer.CustomProperties[K_Player.K_PlayerSide.key].ToString();

        if (localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
        {
            print("Init Blue");
            PhotonNetwork.Instantiate("CardPlayer", positionBlue, Quaternion.Euler(rotationBlue)).GetComponent<CardPlayer>();
        }
        else if (localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
        {
            print("Init Red");
            PhotonNetwork.Instantiate("CardPlayer", positionRed, Quaternion.Euler(rotationRed)).GetComponent<CardPlayer>();
        }
        yield return null;
    }

    void SetUpField()
    {
        print("SetUpField");
        
        foreach (SummonZone summonZone in summonZonesBlue)
        {
            summonZone.player = bluePlayer;
        }

        foreach (FightZone fightZone in FightZonesBlue)
        {

        }
        
        foreach (SummonZone summonZone in summonZonesRed)
        {
            summonZone.player = redPlayer;
        }

        foreach (FightZone fightZone in FightZonesRed)
        {

        }
    }

    string GetFirstTurnOfRound()
    {
        //if round is even first turn is red side
        //if round is odd first turn is blue side
        if (round % 2 == 0)
        {
            return K_PlayerSide.Red;
        }
        else
        {
            return K_PlayerSide.Blue;
        }
    }

    void ChangeActionField(List<FightZone> actionFields, FightZone.FieldType fieldType)
    {
        if (FightZonesRed[0].type != fieldType)
        {
            foreach (FightZone actionField in actionFields)
            {
                actionField.type = fieldType;
            }
        }
    }

  
}
