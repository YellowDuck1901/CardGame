using ExitGames.Client.Photon;
using JetBrains.Annotations;
using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static K_Player;
using static MatchManager;

public class MatchManager : MonoBehaviourPun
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
    public static string turnPresent = "";
    public static bool rightAttackBlueSide;
    public static bool rightAttackRedSide;
    public static bool rightDefenseBlueSide;
    public static bool rightDefenseRedSide;
    public static bool blueTriggerAttack;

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
    public List<FightZone> fightZonesRed;
    public List<SummonZone> summonZonesRed;

    [Space(20f)]
    [Header("Blue Side")]
    public FightZone.FieldType typeActionBlue;
    public List<FightZone> fightZonesBlue;
    public List<SummonZone> summonZonesBlue;
    #endregion


    //use for find game object side in editor
    public static string blueSideGameObjectName;
    public static string redSideGameObjectName;
    
    //defind what side of local client side
    public static string localPlayerSide;



    bool isBlueSkip = false;
    bool isRedSkip = false;

    private void Start()
    {
        UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnClickSkipRound());

        blueSideGameObjectName = blueSide.name;
        redSideGameObjectName = redSide.name;

        StartCoroutine(InitalGameProcess());
    }


    IEnumerator InitalGameProcess()
    {
        yield return StartCoroutine(BeginMatch());
        yield return StartCoroutine(MiddleMatch());
        yield return StartCoroutine(EndMatch());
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

                yield return StartCoroutine(bluePlayer.deck.getCardDataInDeck(deckBlue));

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
            }
            yield return null;
        }

        while (true)
        {

            if (!bluePlayer.deck.monsterCards.Any(a => a.MonsterData == null)
                && !redPlayer.deck.monsterCards.Any(a => a.MonsterData == null))
            {
                //finish load monster card
                break;
            }
            
            yield return null;
        }

        //provide initial resource
        yield return StartCoroutine(ProvideHP(initialHP,bluePlayer));
        yield return StartCoroutine(ProvideHP(initialHP, redPlayer));
        yield return StartCoroutine(ProvideMP(initialMana, bluePlayer));
        yield return StartCoroutine(ProvideMP(initialMana, redPlayer));


        //draw amout of card when start match
        if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
        {
            yield return StartCoroutine(DrawPhase(5, bluePlayer));

        }
        else if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
        {
            yield return StartCoroutine(DrawPhase(5, redPlayer));
        }
    }

    IEnumerator MiddleMatch()
    {
        while (true)
        {
            print("MiddleMatch");
            yield return StartCoroutine(BeginRound());
            yield return StartCoroutine(MiddleRound());
            yield return StartCoroutine(EndRound());
        }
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
        yield return StartCoroutine(ProvideMP( 1, bluePlayer));
        yield return StartCoroutine(ProvideMP( 1, redPlayer));
    }

    IEnumerator MiddleRound()
    {
        print("MiddleRound");

        SwitchTurn();
        SetRightToAttack();
        //get frist turn 
        yield return StartCoroutine(TurnProcess());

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
        print("TurnProcess");
        while (true)
        {
            if (isBlueSkip && isRedSkip)
            {
                print("Break");
                isBlueSkip = false;
                isRedSkip = false;
                break;
            }
            yield return 0;
        }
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

    IEnumerator CalculatingDamagePhase()
    {
        print("CalculatingDamagePhase");
        ClearAttackField(localPlayerSide);
        SwitchTurn();
        yield return null;
    }


    /// <summary>
    /// Provide Resource include Mana and HP equal to setting match
    /// </summary>
    /// <returns></returns>
    IEnumerator ProvideHP(int amount, CardPlayer cardPlayer)
    {
        //Provide HP Step
        cardPlayer.hp.Limit += amount;
        yield return null;
    }

    IEnumerator ProvideMP(int amount, CardPlayer cardPlayer)
    {
        //Provide HP Step
        cardPlayer.mana.Limit += amount;
        yield return null;
    }


    #endregion

    #region Set Up Match Function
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
            summonZone.matchManager = this;
        }

        foreach (FightZone fightZone in fightZonesBlue)
        {
            fightZone.player = bluePlayer;
            fightZone.matchManager = this;
        }
        
        foreach (SummonZone summonZone in summonZonesRed)
        {
            summonZone.player = redPlayer;
            summonZone.matchManager = this;
        }

        foreach (FightZone fightZone in fightZonesRed)
        {
            fightZone.player = redPlayer;
            fightZone.matchManager = this;
        }
    }
    #endregion

    #region Raise Event
    private void OnEnable()
    {
        PhotonNetwork.NetworkingClient.EventReceived += NetworkingClient_EventReceived;
    }

    private void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= NetworkingClient_EventReceived;
    }

    private void NetworkingClient_EventReceived(EventData obj)
    {
        if (obj.Code == RaiseEvent.SKIP_ROUND)
        {
            print("Raise Event: SKIP_ROUND");
            object[] datas = (object[])obj.CustomData;
            string playerSide = (string)datas[0];
            SkipRound(playerSide);
        }
        else if(obj.Code == RaiseEvent.SWITCH_TURN)
        {
            SwitchTurn();
        }
        else if (obj.Code == RaiseEvent.MOVE_FIGHTZONE)
        {
            if (isRightToDefense(localPlayerSide))
            {
                print("defense");

                UIMatchManager.instance.GetACT_SkipTurn.onClick.RemoveAllListeners();
                UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnclickDefense());
                UIMatchManager.instance.TextButton_ACT_SkipTurn = "Defense";
            }
            else
            {
                print("Attack");
                UIMatchManager.instance.GetACT_SkipTurn.onClick.RemoveAllListeners();
                UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnclickAttack());
                UIMatchManager.instance.TextButton_ACT_SkipTurn = "Attack";
            }

        }
        else if(obj.Code == RaiseEvent.MOVE_SUMMONZONE)
        {
            print("Raise Event: MOVE_SUMMONZONE");

            object[] datas = (object[])obj.CustomData;
            //int fightZoneID = (int)datas[0];
            //int summonZoneID = (int)datas[1];
            //int cardID = (int)datas[2];
            string playerSide = (string)datas[3];

            if (playerSide.Equals(K_PlayerSide.Blue))
            {
                int count = fightZonesBlue.FindAll(a => a.monsterCard != null).Count;

                if (count == 1)
                {
                    UIMatchManager.instance.GetACT_SkipTurn.onClick.RemoveAllListeners();
                    UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnClickSkipRound());
                    UIMatchManager.instance.TextButton_ACT_SkipTurn = "Skip";
                    print("Skip");
                }
            }
            else if (playerSide.Equals(K_PlayerSide.Red))
            {
                int count = fightZonesRed.FindAll(a => a.monsterCard != null).Count;

                if (count == 1)
                {
                    UIMatchManager.instance.GetACT_SkipTurn.onClick.RemoveAllListeners();
                    UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnClickSkipRound());
                    UIMatchManager.instance.TextButton_ACT_SkipTurn = "Skip";
                    print("Skip");
                }
            }
        }
        else if(obj.Code == RaiseEvent.ATTACK)
        {
            object[] datas = (object[])obj.CustomData;
            string playerSide = (string)datas[0];
            if (playerSide.Equals(K_PlayerSide.Blue))
            {
                rightAttackBlueSide = false;
                rightDefenseRedSide = true;
            }
            else if (playerSide.Equals(K_PlayerSide.Red))
            {
                rightAttackRedSide = false;
                rightDefenseBlueSide = true;
            }
        }else if(obj.Code == RaiseEvent.DEFENSE)
        {
            object[] datas = (object[])obj.CustomData;
            string playerSide = (string)datas[0];
            if (playerSide.Equals(K_PlayerSide.Blue))
            {
                rightDefenseBlueSide = false;
               
            }
            else if (playerSide.Equals(K_PlayerSide.Red))
            {
                rightDefenseRedSide = false;
            }

            StartCoroutine(CalculatingDamagePhase());
        }
    }
    #endregion

    #region OnclickFunction
    public static void OnClickSwitchTurn()
    {
        object[] datas = new object[] { };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent(RaiseEvent.SWITCH_TURN, datas, raiseEventOptions, SendOptions.SendUnreliable);
    }

    public void OnClickSkipRound()
    {
        print("OnclickSkipRound");
        object[] datas = new object[] { localPlayerSide };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent(RaiseEvent.SKIP_ROUND, datas, raiseEventOptions, SendOptions.SendUnreliable);
    }

    public void OnclickAttack()
    {
        print("OnclickAttack");
        object[] datas = new object[] { localPlayerSide };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent(RaiseEvent.ATTACK, datas, raiseEventOptions, SendOptions.SendUnreliable);

        OnClickSwitchTurn();

        //code raise event
    }


    public void OnclickDefense()
    {
        print("OnclickDefense");

        object[] datas = new object[] { localPlayerSide };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent(RaiseEvent.DEFENSE, datas, raiseEventOptions, SendOptions.SendUnreliable);

        //Caculate damge
    }
    #endregion

    #region Check State
    public static bool isPlayerTurn(string playerSide)
    {
        if (turnPresent.Equals(playerSide))
        {
            return true;
        }
        else return false;
    }

    public static bool isRightToAttack(string playerSide)
    {
        if (playerSide.Equals(K_PlayerSide.Blue))
        {
            return rightAttackBlueSide;
        }
        else if (playerSide.Equals(K_PlayerSide.Red))
        {
            return rightAttackRedSide;
        }

        return false;
    }

    public static bool isRightToDefense(string playerSide)
    {
        if (playerSide.Equals(K_PlayerSide.Blue))
        {
            return rightDefenseBlueSide;
        }
        else if (playerSide.Equals(K_PlayerSide.Red))
        {
            return rightDefenseRedSide;
        }

        return false;
    }
    #endregion

    #region Function

    void ChangeActionField(List<FightZone> actionFields, FightZone.FieldType fieldType)
    {
        if (fightZonesRed[0].type != fieldType)
        {
            foreach (FightZone actionField in actionFields)
            {
                actionField.type = fieldType;
            }
        }
    }

    public void SwitchTurn()
    {
        //turn off all skip turn
        isBlueSkip = false;
        isRedSkip = false;

        //switch turn first time
        if (turnPresent.Equals(""))
        {
            if (round % 2 == 0)
            {
                turnPresent = K_PlayerSide.Red;
            }
            else
            {
                turnPresent = K_PlayerSide.Blue;
            }
        }
        else
        {
            if (turnPresent.Equals(K_PlayerSide.Red))
            {
                print("Switch Blue Turn");
                turnPresent = K_PlayerSide.Blue;

            }
            else if (turnPresent.Equals(K_PlayerSide.Blue))
            {
                print("Switch Red Turn");
                turnPresent = K_PlayerSide.Red;
            }
        }

        UIMatchManager.instance.Turn = turnPresent;
    }

    void SetRightToAttack()
    {
        rightAttackBlueSide = false;
        rightAttackRedSide = false;

        if (turnPresent.Equals(K_PlayerSide.Red))
        {
            rightAttackRedSide = true;
        }
        else if (turnPresent.Equals(K_PlayerSide.Blue))
        {
            rightAttackBlueSide = true;
        }

        //update UI
        if (rightAttackBlueSide)
        {
            UIMatchManager.instance.RightAttack = "Blue Attack";
        }
        else if (rightAttackRedSide)
        {
            UIMatchManager.instance.RightAttack = "Red Attack";
        }
    }

    void SkipRound(string playerSide)
    {
        print("SkipRound");
        if (playerSide.Equals(K_PlayerSide.Blue))
        {
            print("Skip Blue");
            isBlueSkip = true;
        }
        else if (playerSide.Equals(K_PlayerSide.Red))
        {
            print("Skip Red");
            isRedSkip = true;
        }
    }

    void ClearAttackField(string playerSide)
    {
        if (playerSide.Equals(K_PlayerSide.Blue))
        {
            foreach (FightZone fightZone in fightZonesBlue)
            {
                if (fightZone.monsterCard != null)
                {
                    int indexFightZone = fightZonesBlue.IndexOf(fightZone);
                    int indexSummonZone = indexFightZone;
                    SummonZone summonZone = summonZonesBlue.ElementAt(indexSummonZone);
                    summonZone.RaiseMoveCardFromAttackFieldToSummonField(fightZone,fightZone.monsterCard);

                    //fightZone.monsterCard.MoveToSummonZone(fightZone,summonZonesBlue.ElementAt(indexSummonZone));
                }
            }
        }
        else if (playerSide.Equals(K_PlayerSide.Red))
        {
            foreach(FightZone fightZone in fightZonesRed)
            {
                if (fightZone.monsterCard != null)
                {
                    int indexFightZone = fightZonesRed.IndexOf(fightZone);
                    int indexSummonZone = indexFightZone;
                    SummonZone summonZone = summonZonesRed.ElementAt(indexSummonZone);
                    summonZone.RaiseMoveCardFromAttackFieldToSummonField(fightZone, fightZone.monsterCard);
                }
            }
        }
    }
    #endregion
}
