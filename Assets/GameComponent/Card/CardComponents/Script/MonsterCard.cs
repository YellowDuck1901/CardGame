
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
using static EventGameHandler;

public class MonsterCard : CardBase, IMonsterData
{
    [Header("Reference Display")]
    private MonsterData _baseMonsterData;

    [Space(10)]
    [Header("Stats")]
    private int _attack;
    private int _hp;

    [Space(10)]
    [Header("State Card")]

    public CardPlayer cardPlayer;
    public Hand hand;
    public Deck deck;

    public void Awake()
    {
        SetupMonsterCard();
    }

    #region Get Set
    //public UIMonsterCard UIMonsterCard
    //{
    //    get { return (UIMonsterCard)UI; }
    //    set { UI = value; }
    //}

    public MonsterData BaseMonsterData
    {
        get { return this._baseMonsterData; }
        set { this._baseMonsterData = value; }
    }

    public override string Id
    {
        get => _id;
        set
        {
            if (!string.IsNullOrEmpty(_id))
                _id = value;
        }
    }
    public override string Name
    {
        get => _name; set
        {
            _name = value;
            onNameChange?.Invoke(value);
        }
    }
    public override string Description
    {
        get => _description; set
        {
            _description = value;
            onDescriptionChange?.Invoke(value);

        }
    }
    public override int Cost
    {
        get => _cost; set
        {
            _cost = value;
            onCostChange?.Invoke(value);
        }
    }
    public override bool IsSelected
    {
        get => _isSelected; set
        {
            _isSelected = value;
            onSelectChange?.Invoke(value);
        }
    }
    public override CardPosition Position
    {
        get => _position; set
        {
            _position = value;
            onPositionChange?.Invoke(value);
        }
    }

    public override Material Avartar
    {
        get => _avartar; set
        {
            _avartar = value;
            onAvartarChange?.Invoke(value);
        }
    }

    public int Attack
    {
        get { return this._attack; }
        set
        {
            this._attack = value;
            //UIMonsterCard.updateAttack(value);
            onAttackChange?.Invoke(value);
        }
    }


    public int Hp
    {
        get { return this._hp; }
        set
        {
            this._hp = value;
            onHpChange?.Invoke(value);
            if (isDead())
            {
                MoveToGraveyard();
            }
        }

    }

    public override bool Forcusable
    {
        get => _forcusable; set
        {
            _forcusable = value;
        }
    }

    public override bool IsFocus
    {
        get =>/* _forcusable &&*/ _isFocus; set
        {
            _isFocus = value;
            onFocusChange?.Invoke(value);
        }
    }

    public override CardOwner CardOwner
    {
        get { return _owner; }
        set { _owner = value; }
    }


    public override CardType CardType
    {
        get { return _type; }
        set { _type = value; }
    }

    public override bool IsSelectAble
    {
        get
        {
            return _isSelectable;
        }
        set
        {
            _isSelectable = value;
        }
    }



    #endregion

    #region Raise Event
    public override event OnNameChange onNameChange;
    public override event OnCostChange onCostChange;
    public override event OnDescriptionChange onDescriptionChange;
    public override event OnPositionChange onPositionChange;
    public override event OnSelectChange onSelectChange;
    public override event OnAvartarChange onAvartarChange;
    public override event OnFocusChange onFocusChange;
    public event OnAttactChange onAttackChange;
    public event OnPlay onPlay;
    public event OnSummon onSummon;
    public event OnHpChange onHpChange;
    public event OnMoveToGraveyard onMoveToGraveyard;
    public event OnMoveToFightZone onMoveToFightZone;
    public event OnMoveToSummonZone onMoveToSummonZone;
    public event OnSummonCard onSummonCard;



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
                BaseMonsterData = GameData.instance.listMonsterDataInGame.First(a => a.id.Equals(cardDataId));
                loadCardData();
            }
        }
    }
    #endregion

    #region SetUp Card
    public void loadCardData()
    {
        print($"Start Load Data for {_baseMonsterData.name}");
        //load data form monster data
        this.Id = _baseMonsterData.id;
        this.Name = _baseMonsterData.name;
        this.Description = _baseMonsterData.description;
        this.Cost = _baseMonsterData.cost;
        this.Attack = _baseMonsterData.atk;
        this.Hp = _baseMonsterData.hp;
        this.Avartar = _baseMonsterData.material;
        print("End Load Data");
    }

    public void ChangeProperties(int attack, int hp)
    {
        Attack = attack;
        Hp = hp;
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

    #region Ations

    public void attack(MonsterCard opponentCard)
    {
        opponentCard.Hp -= this.Attack;
        print(Hp);
    }

    public override void Play(MatchManager matchManager)
    {
        onPlay?.Invoke();
    }


    //click --> call funct --> switch cam --> wait click file --> click filed --> summon
    public void Summon(SummonZone summonField)
    {
        IsSelected = false;
        //onSummon?.Invoke(summonField, new ); // process in MatchManager

        //change card from hand to summon zone 

        //pay for cost
        //cardPlayer.mana.Number -= Cost; // process in MatchManager

        //reset skip turn
        MatchManager.instance.ResetSkipTurn();
    }

    public void MoveToFightZone(FightZone fightZone)
    {
        IsSelected = false;
        onMoveToFightZone?.Invoke(fightZone);
    }

    public void MoveToSummonZone(FightZone fightZone, SummonZone summonZone)
    {
        IsSelected = false;
        onMoveToSummonZone?.Invoke(fightZone, summonZone);
    }

    public void MoveToGraveyard()
    {
        onMoveToGraveyard?.Invoke();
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
    } // should check in game manager

    public bool isDead()
    {
        if (_hp <= 0)
        {
            return true;
        }
        else return false;
    }
    #endregion

    public void SelectCard()
    {
        print("OnClickOnCard");
        if (_isSelectable)
        {

            if (this.Position == CardPosition.InHand)
            {
                print("Card On hand");

                if (hand == null) hand = gameObject.GetComponentInParent<Hand>();
                print(IsSelected ? $"this {Name} have been selected" : $"this {Name} dosen't have been selected");
                if (!IsSelected)
                {
                    print("Card doesn't select yet");
                    var listMonsterCard = hand.getMonsterCardsInHand(); //get all monster card in hand
                                                                        //var listUIMonsterCard = listSelect(a => (a.UI)).ToList();//Get UI list

                    var cardSelected = listMonsterCard.SingleOrDefault(a => a.IsSelected == true);//TODO: select card selected-- this true on select 0ne //get card selected

                    if (cardSelected != null) //remove select
                    {
                        cardSelected.IsSelected = false;
                        print($"Card {cardSelected.Name} be unselect");
                    }
                    this.IsSelected = true;
                }
                //else //bam lai mot lan nua thi no van focus nhung khong select la sai
                //{
                //    this.IsSelected = false;
                //    print($"Card {Name} have been unselected");
                //}
            }
            else if (Position == CardPosition.InSummonField || Position == CardPosition.InFightField)
            {
                Debug.Log("Select Card In Field");

                //check if in pharse atk or defense --> user can select card in summon field to move this in action file
                if (!this.IsSelected)
                {
                    this.IsSelected = true; //co the select nhieu monstercard trong 2 field nay 
                }
                else
                {
                    this.IsSelected = false;
                }
            }
            return;
        }
        print($"{this.name} card can't be select");
    }

    public override void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
    }

    public override string ToString()
    {
        return $"{Name}{{{Cost}}} {Attack}|{Hp}";
    }

    public override void OnClick()
    {
        print("Click card");
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            print("left Click card");
            //select 
            //IsSelected = true; 
            SelectCard();
            //if (Forcusable)
            IsFocus = true;
        }
        else if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            print("right Click card");
        }
    }
}
