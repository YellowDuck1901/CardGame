using Assets.GameComponent.Card.CardComponents.Script.UI;
using Card;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class MonsterCard : CardBase<MonsterCard>, IMonsterData
{
    [Header("Reference Display")]
    private MonsterData monsterData;

    [Space(10)]
    [Header("Stats")]
    private int _attack;
    private int _hp;

    [Space(10)]
    [Header("State Card")]

    public CardPlayer cardPlayer;
    public Hand hand;
    public Deck deck;
    public override void Awake()
    {
        SetupMonsterCard();
        UIMonsterCard = this.gameObject.GetComponent<UIMonsterCard>();
    }

    #region Get Set
    public UIMonsterCard UIMonsterCard
    {
        get { return (UIMonsterCard)UI; }
        set { UI = value; }
    }
    public int Attack
    {
        get { return this._attack; }
        set
        {
            this._attack = value;
            UIMonsterCard.updateAttack(value);
        }
    }
    public int Hp
    {
        get { return this._hp; }
        set
        {
            this._hp = value;
            UIMonsterCard.updateHp(value);
            if (isDead())
            {
                MoveToGraveyard();
            }
        }

    }


    public MonsterData MonsterData
    {
        get { return this.monsterData; }
        set { this.monsterData = value; }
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
        if (obj.Code == RaiseEvent.SET_DATA_MONSTER_EVENT)
        {
            object[] datas = (object[])obj.CustomData;
            string cardDataId = (string)datas[0];
            int photonviewID = (int)datas[1];
            if (photonviewID.Equals(photonView.ViewID))
            {
                MonsterData = GameData.instance.listMonsterDataInGame.First(a => a.id.Equals(cardDataId));
                loadCardData();
            }
        }
    }
    #endregion

    #region SetUp Card
    public void loadCardData()
    {
        print("Start Load Data");
        //load data form monster data
        this._name = monsterData.name;
        this._description = monsterData.description;
        this._cost = monsterData.cost;
        this._attack = monsterData.atk;
        this._hp = monsterData.hp;

        UIMonsterCard.Init(this);
        print("End Load Data");

    }

    private void SetupMonsterCard()
    {
        if (photonView.IsMine)
        {
            if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.instance.redSideGameObjectName);
                cardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = cardPlayer.GetComponentInChildren<Hand>();
                deck = cardPlayer.GetComponentInChildren<Deck>();


                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.monsterCards.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
                this.transform.Rotate(new Vector3(180f, 0f, 0f));



            }
            else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.instance.blueSideGameObjectName);
                cardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = cardPlayer.GetComponentInChildren<Hand>();
                deck = cardPlayer.GetComponentInChildren<Deck>();


                //add card to list card in deck
                deck.monsterCards.Add(this);

                //becom children of deck
                this.transform.parent = deck.transform;

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
                this.transform.Rotate(new Vector3(180f, 0f, 0f));

            }
        }
        else
        {
            if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
            {
                //set parent
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.instance.blueSideGameObjectName);
                cardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = cardPlayer.GetComponentInChildren<Hand>();
                deck = cardPlayer.GetComponentInChildren<Deck>();

                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.monsterCards.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
                this.transform.Rotate(new Vector3(180f, 0f, 0f));

            }
            else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.instance.redSideGameObjectName);
                cardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = cardPlayer.GetComponentInChildren<Hand>();
                deck = cardPlayer.GetComponentInChildren<Deck>();

                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.monsterCards.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
                this.transform.Rotate(new Vector3(180f, 0f, 0f));

            }
        }

    }
    #endregion

    #region Update Information Card Display
    //private void UpdateNameCard()
    //{
    //    UI.Name.text = Name;
    //}

    //private void UpdateDescriptionCard()
    //{
    //    UI.Description.text = Description;
    //}

    //private void UpdateCostCard()
    //{
    //    UI.Cost.text = Cost.ToString();
    //}

    //private void UpdateHPCard()
    //{
    //    _ui.Hp.text = Hp.ToString();
    //}
    //private void UpdateAtkCard()
    //{
    //    _ui.Attack.text = Attack.ToString();
    //}
    #endregion

    #region Ations

    public void attack(MonsterCard opponentCard)
    {
        opponentCard.Hp -= this.Attack;
        print(Hp);
    }


    //click --> call funct --> switch cam --> wait click file --> click filed --> summon
    public void Summon(SummonZone summonField)
    {
        UI.isSelected = false;

        //change card from hand to summon zone 
        cardPlayer.hand.RemoveCardFormHand(this);
        cardPlayer.hand.SortPostionRotationCardInHand();
        Position = CardPosition.InSummonField;

        RemoveCardFormParentPresent();
        MoveCardIntoNewParent(summonField.transform);



        UI.outlineCard.SetActive(false);

        summonField.monsterCard = this;
        //pay for cost
        cardPlayer.mana.Number -= Cost;

        //reset skip turn
        MatchManager.instance.ResetSkipTurn();
    }

    public void MoveToFightZone(FightZone fightZone)
    {
        UI.isSelected = false;

        //change card from hand to summon zone 
        Position = CardPosition.InFightField;
        RemoveCardFormParentPresent();
        MoveCardIntoNewParent(fightZone.transform);
        UI.outlineCard.SetActive(false);
    }

    public void MoveToSummonZone(FightZone fightZone, SummonZone summonZone)
    {
        UI.isSelected = false;

        //change card from hand to summon zone 
        Position = CardPosition.InSummonField;
        RemoveCardFormParentPresent();
        MoveCardIntoNewParent(summonZone.transform);
        UI.outlineCard.SetActive(false);

        fightZone.monsterCard = null;
        summonZone.monsterCard = this;

        this.PostEvent(EventID.OnMoveCardToSummonZone, MatchManager.instance.localPlayerSide);

    }

    public void MoveToGraveyard()
    {
        UI.isSelected = false;

        //change card from hand to summon zone 
        Position = CardPosition.InGraveyard;
        RemoveCardFormParentPresent();
        MoveCardIntoNewParent(cardPlayer.graveyard.transform);
        UI.outlineCard.SetActive(false);
    }

    public void RemoveCardFormParentPresent()
    {
        this.transform.parent = null;
        this.gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
    }

    public void MoveCardIntoNewParent(Transform parentTransform)
    {
        this.transform.parent = parentTransform;
        this.gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);

        if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
            transform.Rotate(0f, 180f, 0f);
    }
    #endregion

    #region Funtional
    public bool isCanSummon(int manaPlayer)
    {
        return manaPlayer >= this.Cost;
    }

    public bool isDead()
    {
        if (_hp <= 0)
        {
            return true;
        }
        else return false;
    }
    #endregion

    public override void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
    }

    public override string ToString()
    {
        return $"{Name}{{{Cost}}} {Attack}|{Hp}";
    }
}
