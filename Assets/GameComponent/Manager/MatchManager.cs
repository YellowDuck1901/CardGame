using ExitGames.Client.Photon;
using JetBrains.Annotations;
using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using Photon.Realtime;
using PlayFab.ClientModels;
using PlayFab.EconomyModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.ConstrainedExecution;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static Cinemachine.CinemachineTriggerAction.ActionSettings;
using static K_Player;
using static MatchManager;

public enum WinCondition
{
    None, EnemyLoseAllHp
}

public enum Side
{
    You, Opposite
}



public class MatchManager : MonoBehaviourPunCallbacks
{
    public static MatchManager instance;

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
    public string turnPresent = "";
    public bool rightAttackBlueSide;
    public bool rightAttackRedSide;
    public bool rightDefenseBlueSide;
    public bool rightDefenseRedSide;
    public bool blueTriggerAttack;
    public bool redTriggerAttack;
    public bool isBlueSkip = false;
    public bool isRedSkip = false;

    public bool isEndMatch = false;
    public bool isRedWin = false;
    public bool isBlueWin = false;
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
    public ZoneType typeActionRed;
    public List<FightZone> fightZonesRed;
    public List<SummonZone> summonZonesRed;

    [Space(20f)]
    [Header("Blue Side")]
    public ZoneType typeActionBlue;
    public List<FightZone> fightZonesBlue;
    public List<SummonZone> summonZonesBlue;
    #endregion

    //use for find game object side in editor
    public string blueSideGameObjectName;
    public string redSideGameObjectName;

    //defind what side of local client side
    public string localPlayerSide;
    public string oppositePlayerSide;

    public SelectManager select = new SelectManager();
    private void Awake()
    {
        //DontDestroyOnLoad(gameObject);
        if (instance != null && instance != this)
        {
            UnityEngine.Debug.LogError("MatchManager have 2");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
    private void Start()
    {
        UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnClickSkipRound());

        blueSideGameObjectName = blueSide.name;
        redSideGameObjectName = redSide.name;

        //Register Function ObserverPattern
        this.RegisterListener(EventID.OnMoveCardToSummonZone, param => OnMoveCardToSummonZone((string)param));
        this.RegisterListener(EventID.OnMoveCardToFightZone, param => OnMoveCardToFightZone((string)param));


        StartCoroutine(InitalGameProcess());
    }

    public void OnclickLeftRoom()
    {
    }

    public void OnclickSwitchScene()
    {

    }

    IEnumerator InitalGameProcess()
    {
        yield return StartCoroutine(BeginMatch());
        yield return StartCoroutine(MiddleMatch());
        yield return StartCoroutine(EndMatch());


    }

    #region Set Up Match Function
    /// <summary>
    /// Initial Player, field, deck.
    /// </summary>
    /// <returns></returns>
    IEnumerator PlayerInit()
    {
        localPlayerSide = PhotonNetwork.LocalPlayer.CustomProperties[K_Player.K_PlayerSide.key].ToString();

        if (localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
        {
            PhotonNetwork.Instantiate("CardPlayer", positionBlue, Quaternion.Euler(rotationBlue)).GetComponent<CardPlayer>();
            oppositePlayerSide = K_Player.K_PlayerSide.Red;
        }
        else if (localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
        {
            PhotonNetwork.Instantiate("CardPlayer", positionRed, Quaternion.Euler(rotationRed)).GetComponent<CardPlayer>();
            oppositePlayerSide = K_Player.K_PlayerSide.Blue;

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

    #region Match 
    IEnumerator BeginMatch()
    {
        print("BeginMatch");

        UIMatchManager.instance.TurnLoadingScene(true);
        //Create player
        yield return StartCoroutine(PlayerInit());

        //wait player finish setup 
        yield return new WaitUntil(() => redPlayer != null && bluePlayer != null);

        //Set up Field
        SetUpField();
        string deckRed = PhotonNetwork.CurrentRoom.CustomProperties[K_Player.DeckBlue].ToString();
        string deckBlue = PhotonNetwork.CurrentRoom.CustomProperties[K_Player.DeckRed].ToString();

        yield return StartCoroutine(bluePlayer.deck.getCardDataInDeck(deckBlue));

        yield return StartCoroutine(redPlayer.deck.getCardDataInDeck(deckRed));

        //create card in deck
        if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
        {
            yield return StartCoroutine(bluePlayer.deck.CreateMonsterCardsInDeck());
        }
        else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
        {
            yield return StartCoroutine(redPlayer.deck.CreateMonsterCardsInDeck());
        }

        yield return new WaitUntil(() => bluePlayer.deck.monsterCards.Count > 0
             && redPlayer.deck.monsterCards.Count > 0);

        yield return new WaitUntil(() => !bluePlayer.deck.monsterCards.Any(a => a.BaseMonsterData == null)
                && !redPlayer.deck.monsterCards.Any(a => a.BaseMonsterData == null));

        yield return StartCoroutine(UIMatchManager.instance.flipUI());

        //provide initial resource
        yield return StartCoroutine(ProvideHP(initialHP, bluePlayer));
        yield return StartCoroutine(ProvideHP(initialHP, redPlayer));
        yield return StartCoroutine(ProvideMP(initialMana, bluePlayer));
        yield return StartCoroutine(ProvideMP(initialMana, redPlayer));

        //draw amout of card when start match
        if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
        {
            yield return StartCoroutine(DrawPhase(5, bluePlayer));

        }
        else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
        {
            yield return StartCoroutine(DrawPhase(5, redPlayer));
        }
        yield return new WaitForSeconds(3);
        UIMatchManager.instance.TurnLoadingScene(false);
    }

    IEnumerator MiddleMatch()
    {
        while (true)
        {
            print("MiddleMatch");
            yield return StartCoroutine(BeginRound());
            yield return StartCoroutine(MiddleRound());
            yield return StartCoroutine(EndRound());
            if (isEndMatch) break;
        }
        yield return null;
    }

    IEnumerator EndMatch()
    {
        print("EndMatch");
        switch (FindMatchSystem.gameMode)
        {
            case GameMode.Normal:
                yield return StartCoroutine(ProvideReward(false));
                break;
            case GameMode.Rank:
                yield return StartCoroutine(ProvideReward(true));
                break;
        }

        PhotonNetwork.LeaveRoom();
        SceneManager.LoadScene("Home");
        yield return null;
    }
    #endregion

    #region Round 
    IEnumerator BeginRound()
    {
        print("BeginRound");
        round++;

        rightAttackBlueSide = false;
        rightAttackRedSide = false;
        rightDefenseBlueSide = false;
        rightDefenseRedSide = false;
        //draw phase
        if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
        {
            yield return StartCoroutine(DrawPhase(1, bluePlayer));
        }
        else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
        {
            yield return StartCoroutine(DrawPhase(1, redPlayer));
        }

        //provide Mana
        yield return StartCoroutine(ProvideMP(1, bluePlayer));
        yield return StartCoroutine(ProvideMP(1, redPlayer));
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
            if ((isBlueSkip && isRedSkip) || isEndMatch)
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
        object[] datas = new object[] { amount, player.photonView.ViewID };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent(RaiseEvent.DRAW_CARD_EVENT, datas, raiseEventOptions, SendOptions.SendUnreliable);
        yield return null;
    }

    IEnumerator CalculatingDamagePhase()
    {
        print("CalculatingDamagePhase");

        if (blueTriggerAttack)
        {
            blueTriggerAttack = false;
            rightAttackBlueSide = false;
            AttackZoneOpposite(fightZonesBlue, fightZonesRed);

        } else if (redTriggerAttack)
        {
            redTriggerAttack = false;
            rightAttackRedSide = false;
            AttackZoneOpposite(fightZonesRed, fightZonesBlue);
        }

        ClearAttackField(localPlayerSide);

        SwitchTurn();
        SetSkipAction();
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
        object[] datas = null;
        string playerSide = "";
        switch (obj.Code) {
            case RaiseEvent.SKIP_ROUND:
                {
                    print("Raise Event: SKIP_ROUND");
                    datas = (object[])obj.CustomData;
                    playerSide = (string)datas[0];
                    SkipRound(playerSide);
                    SwitchTurn();
                    break;
                }
            case RaiseEvent.SWITCH_TURN:
                {
                    SwitchTurn();
                    break;
                }
            case RaiseEvent.ATTACK:
                {
                    datas = (object[])obj.CustomData;
                    playerSide = (string)datas[0];
                    if (playerSide.Equals(K_PlayerSide.Blue))
                    {
                        blueTriggerAttack = true;
                        rightDefenseRedSide = true;

                    }
                    else if (playerSide.Equals(K_PlayerSide.Red))
                    {
                        redTriggerAttack = true;
                        rightDefenseBlueSide = true;
                    }

                    //player attach is not player local
                    //set dense to local player
                    if (!playerSide.Equals(localPlayerSide))
                    {
                        SetDefenseAction();
                    }
                    break;
                }
            case RaiseEvent.DEFENSE:
                {
                    datas = (object[])obj.CustomData;
                    playerSide = (string)datas[0];
                    if (playerSide.Equals(K_PlayerSide.Blue))
                    {
                        rightDefenseBlueSide = false;

                    }
                    else if (playerSide.Equals(K_PlayerSide.Red))
                    {
                        rightDefenseRedSide = false;
                    }

                    StartCoroutine(CalculatingDamagePhase());
                    break;
                }
        }
    }
    #endregion

    #region OnclickFunction
    public void OnClickSwitchTurn()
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
    public bool isPlayerTurn(string playerSide)
    {
        if (turnPresent.Equals(playerSide))
        {
            return true;
        }
        else return false;
    }

    public bool isRightToAttack(string playerSide)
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

    public bool isRightToDefense(string playerSide)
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
    IEnumerator ProvideReward(bool isRanked)
    {
        string rewardRankedID = "B1";
        string rewardNormalID = "B2";
        string rewardID = "";

        if (isBlueWin)
        {
            if (localPlayerSide.Equals(K_PlayerSide.Blue))
            {
                switch (FindMatchSystem.gameMode)
                {
                    case GameMode.Normal:
                        rewardID = rewardNormalID;
                        break;
                    case GameMode.Rank:
                        rewardID = rewardRankedID;
                        break;
                }
            }
            else if (localPlayerSide.Equals(K_PlayerSide.Red))
            {

            }
        }
        else if (isRedWin)
        {
            if (localPlayerSide.Equals(K_PlayerSide.Blue))
            {

            }
            else if (localPlayerSide.Equals(K_PlayerSide.Red))
            {
                switch (FindMatchSystem.gameMode)
                {
                    case GameMode.Normal:
                        rewardID = rewardNormalID;
                        break;
                    case GameMode.Rank:
                        rewardID = rewardRankedID;
                        break;
                }
            }
        }

        if (rewardID != "")
        {
            StartCoroutine(PlayFabAuth.instance.BuyPacks(catalog: "Reward", storeId: "BS1", new List<ItemPurchaseRequest>()
            {
                new ItemPurchaseRequest() {ItemId = rewardID, Quantity = 1}
            }, currency: "MC"));
        }

        //set UI
        if (localPlayerSide.Equals(K_PlayerSide.Blue))
        {
            yield return StartCoroutine(UIMatchManager.instance.setResultMatch(isBlueWin, isRanked, 2));
        }
        else if (localPlayerSide.Equals(K_PlayerSide.Red))
        {
            yield return StartCoroutine(UIMatchManager.instance.setResultMatch(isRedWin, isRanked, 2));
        }

        yield return null;
    }
    public void ResultMatch(WinCondition winCondition)
    {
        if (!isEndMatch)
        {
            print("Wincondition");
            isEndMatch = true;
            switch (winCondition)
            {
                case WinCondition.EnemyLoseAllHp:
                    if (redPlayer.hp.Number <= 0)
                    {
                        isBlueWin = true;
                        isRedWin = false;
                    }
                    else if (bluePlayer.hp.Number <= 0)
                    {
                        isBlueWin = false;
                        isRedWin = true;
                    }
                    break;
            }
        }
    }
    void ChangeActionField(List<FightZone> actionFields, ZoneType fieldType)
    {
        if (fightZonesRed[0].Type != fieldType)
        {
            foreach (FightZone actionField in actionFields)
            {
                actionField.Type = fieldType;
            }
        }
    }

    public void SwitchTurn()
    {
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

        //set text turn 
        if (localPlayerSide.Equals(turnPresent)) {
            UIMatchManager.instance.Turn = "Your Turn";
            UIMatchManager.instance.GetACT_SkipTurn.interactable = true;
        }
        else
        {
            UIMatchManager.instance.Turn = "Opponent turn";
            UIMatchManager.instance.GetACT_SkipTurn.interactable = false;
        }
    }

    void SetRightToAttack()
    {
        //print("TURNPRESENT: " + turnPresent);

        if (turnPresent.Equals(K_PlayerSide.Red))
        {
            rightAttackRedSide = true;
        }
        else if (turnPresent.Equals(K_PlayerSide.Blue))
        {
            rightAttackBlueSide = true;
        }

        //UI
        if (localPlayerSide.Equals(K_PlayerSide.Blue))
        {
            if (rightAttackBlueSide)
            {
                UIMatchManager.instance.RightAttack = "Your Attack";
            }
            else
            {
                UIMatchManager.instance.RightAttack = "Your Defense";
            }
        }
        else if (localPlayerSide.Equals(K_PlayerSide.Red))
        {
            if (rightAttackRedSide)
            {
                UIMatchManager.instance.RightAttack = "Your Attack";
            }
            else
            {
                UIMatchManager.instance.RightAttack = "Your Defense";
            }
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
                if (fightZone.monsterCard != null && !fightZone.monsterCard.Position.Equals(CardPosition.InGraveyard))
                {
                    int indexFightZone = fightZonesBlue.IndexOf(fightZone);
                    int indexSummonZone = indexFightZone;
                    SummonZone summonZone = summonZonesBlue.ElementAt(indexSummonZone);
                    summonZone.RaiseMoveCardFromAttackFieldToSummonField(fightZone, fightZone.monsterCard);

                    //fightZone.monsterCard.MoveToSummonZone(fightZone,summonZonesBlue.ElementAt(indexSummonZone));
                }
            }
        }
        else if (playerSide.Equals(K_PlayerSide.Red))
        {
            foreach (FightZone fightZone in fightZonesRed)
            {
                if (fightZone.monsterCard != null && !fightZone.monsterCard.Position.Equals(CardPosition.InGraveyard))
                {
                    int indexFightZone = fightZonesRed.IndexOf(fightZone);
                    int indexSummonZone = indexFightZone;
                    SummonZone summonZone = summonZonesRed.ElementAt(indexSummonZone);
                    summonZone.RaiseMoveCardFromAttackFieldToSummonField(fightZone, fightZone.monsterCard);
                }
            }
        }
    }

    void AttackZoneOpposite(List<FightZone> attackZones, List<FightZone> defenseZones)
    {
        foreach (FightZone attackZone in attackZones)
        {
            if (attackZone.monsterCard != null)
            {
                int indexAttackZone = attackZones.IndexOf(attackZone);
                print("Monster Attack: " + indexAttackZone);
                MonsterCard monsterAttack = attackZone.monsterCard;

                FightZone defenseZone = defenseZones.ElementAt(indexAttackZone);
                MonsterCard monsterDefense = defenseZone.monsterCard;

                //true if defense zone opposite exist monster card
                if (monsterDefense != null)
                {
                    print("Monster Defense: " + indexAttackZone);

                    monsterAttack.attack(monsterDefense);
                    monsterDefense.attack(monsterAttack);
                }
                else //attack to hp player
                {
                    defenseZone.player.hp.decrease(monsterAttack.Attack);
                }

            }
        }
    }

    void SetSkipAction()
    {
        UIMatchManager.instance.GetACT_SkipTurn.onClick.RemoveAllListeners();
        UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnClickSkipRound());
        UIMatchManager.instance.TextButton_ACT_SkipTurn = "Skip";
    }

    void SetDefenseAction()
    {
        UIMatchManager.instance.GetACT_SkipTurn.onClick.RemoveAllListeners();
        UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnclickDefense());
        UIMatchManager.instance.TextButton_ACT_SkipTurn = "Defense";
    }

    void SetAttackAction()
    {
        UIMatchManager.instance.GetACT_SkipTurn.onClick.RemoveAllListeners();
        UIMatchManager.instance.GetACT_SkipTurn.onClick.AddListener(() => OnclickAttack());
        UIMatchManager.instance.TextButton_ACT_SkipTurn = "Attack";
    }

    public void ResetSkipTurn()
    {
        isBlueSkip = false;
        isRedSkip = false;
    }
    #endregion

    #region ObserverPattern-Register Function
    void OnMoveCardToSummonZone(string playerSide)
    {
        if (playerSide.Equals(localPlayerSide))
        {
            if (localPlayerSide.Equals(K_PlayerSide.Blue))
            {
                int count = fightZonesBlue.FindAll(a => a.monsterCard != null).Count;
                print("Number Card in Fight Field: " + count);
                if (count == 0)
                {
                    SetSkipAction();
                    print("Skip");
                }
            }
            else if (localPlayerSide.Equals(K_PlayerSide.Red))
            {
                int count = fightZonesRed.FindAll(a => a.monsterCard != null).Count;
                print("Number Card in Fight Field: " + count);
                if (count == 0)
                {
                    SetSkipAction();
                    print("Skip");
                }
            }
        }
    }

    void OnMoveCardToFightZone(string playerSide)
    {
        if (playerSide.Equals(localPlayerSide) && isRightToDefense(playerSide))
        {
            SetDefenseAction();
        }
        else if (playerSide.Equals(localPlayerSide) && isRightToAttack(playerSide))
        {
            SetAttackAction();
        }
    }

    public override void OnLeftRoom()
    {
        //UI_roomID.text = "";
        print("LeftRoom");
        if (PhotonNetwork.IsConnected)
        {
            print("Connected");
            PhotonNetwork.LoadLevel("Home");
        }
        else
        {
            print("Not Connected");
        }
    }

    public override void OnConnectedToMaster()
    {
        //PhotonNetwork.JoinLobby();
        print("OnConnectedToServer");
    }
    #endregion

    

    public class SelectManager
    {
        List<Logic> LogicPresent = new List<Logic>();

        Logic DefaultSelectLogic = new CardTarget(Side.You,CardPosition.InHand);

        public SelectManager()
        {
            LogicPresent.Add(DefaultSelectLogic);
        }

        public void Select(System.Object obj)
        {
            switch (obj) {
                case CardBase card:
                    ///Kiem tra logic present có cho nó click cái card ?ó k 
                    break;
                case ZoneBase zone:

                    break;
            }
        }

        public abstract class Logic
        {

        }

        public abstract class Target : Logic
        {
            public abstract bool IsValid(System.Object target);
            public abstract void Set(System.Object target);
            public abstract void Delete(System.Object target);
            public abstract void Replace(System.Object target);
        }

        public class CardTarget : Target
        {
            private CardBase _card;
            private Side _selectSide;
            private CardPosition _selectPosition;


            #region Get Set
            public CardBase Card 
            { 
                get { return _card; } 
                set { _card = value; }
            }

            public Side SelectSide
            {
                get { return _selectSide; }
                set { _selectSide = value; }
            }

            public CardPosition SelectPosition
            {
                get { return _selectPosition; }
                set { _selectPosition = value; }
            }


            #endregion


            public CardTarget(Side selectSide, CardPosition selectPosition)
            {
                _selectSide = selectSide;
                _selectPosition = selectPosition;
            }

            public override bool IsValid(object target)
            {
                CardBase card = (CardBase)target;

                if (card.Position.Equals(SelectPosition) && card.Side.Equals(SelectSide)) return true;
                else return false;
            }

            public override void Set(object target)
            {
                CardBase card = (CardBase)target;
                if (IsValid(card) && this.Card == null)
                {
                    this.Card = card;

                }
            }

            public override void Delete(object target)
            {
                CardBase card = (CardBase)target;
                if (this.Card != null) this.Card = null;
            }

            public override void Replace(object target)
            {
                CardBase card = (CardBase)target;
                if (IsValid(card)) this.Card = card;
            }

        }

        public class ZoneTarget: Target
        {
            private ZoneBase _zone;
            private Side _selectSide;
            private ZoneType _selectZone;

            #region GET SET
            public ZoneBase Zone
            {
                get { return _zone; }
                set { _zone = value; }
            }

            public Side SelectSide
            {
                get { return _selectSide; }
                set { _selectSide = value; }
            }

            public ZoneType SelectZone
            {
                get { return _selectZone; }
                set { _selectZone = value; }
            }


            #endregion


            public ZoneTarget(Side selectSide, ZoneType selectZone)
            {
                _selectSide = selectSide;
                _selectZone = selectZone;
            }

            public override bool IsValid(object target)
            {
                ZoneBase zone = (ZoneBase)target;

                if (zone.Type.Equals(SelectZone) && zone.Side.Equals(SelectSide)) return true;
                else return false;
            }

            public override void Set(object target)
            {
                ZoneBase zone = (ZoneBase)target;

                if (IsValid(zone) && this.Zone == null) this.Zone = zone;
            }

            public override void Delete(object target)
            {
                ZoneBase zone = (ZoneBase)target;

                if (this.Zone != null) this.Zone = null;
            }

            public override void Replace(object target)
            {
                ZoneBase zone = (ZoneBase)target;
                if (IsValid(zone)) this.Zone = zone;
            }
        }
    }

}
