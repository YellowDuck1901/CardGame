using Assets.GameComponent.Card.CardComponents.Script;
using Assets.GameComponent.Card.Logic.Effect;
using Assets.GameComponent.Card.LogicCard;
using Card;
using ExitGames.Client.Photon;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpellCard : CardBase
{
    [Header("Reference Display")]
    private SpellData _baseSpellData;
    [Space(10)]
    [Header("State Card")]

    //public CardPlayer cardPlayer;
    public Hand hand;
    public Deck deck;

    [SerializeField]
    public AbstractCondition[] LogicCard;

    public override string Id { get { return _id; } set { this._id = value; } }
    public override string Name { get { return _name; } set { this._name = value; } }
    public override string Description { get { return _description; } set { this._description = value; } }
    public override int Cost { get { return _cost; } set { this._cost = value; } }
    public override bool IsSelectAble { get { return _isSelectAble; } set { this._isSelectAble = value; } }
    public override bool IsSelected { get { return _isSelected; } set { this._isSelected = value; } }
    public override bool Forcusable { get { return _forcusable; } set { this._forcusable = value; } }
    public override bool IsFocus { get { return _isFocus; } set { this._isFocus = value; } }
    public override CardPosition Position { get { return _position; } set { this._position = value; } }
    public override CardOwner CardOwner { get { return _cardOwner; } set { this._cardOwner = value; } }
    public override CardType CardType { get { return _cardType; } set { this._cardType = value; } }
    public override CardPlayer CardPlayer { get { return _cardPlayer; } set { this._cardPlayer = value; } }
    public override Material Avartar { get { return _avartar; } set { this._avartar = value; } }
    public SpellData BaseSpellData { get { return _baseSpellData; } set { this._baseSpellData = value; } }

    public override event EventGameHandler.OnNameChange onNameChange;
    public override event EventGameHandler.OnCostChange onCostChange;
    public override event EventGameHandler.OnDescriptionChange onDescriptionChange;
    public override event EventGameHandler.OnPositionChange onPositionChange;
    public override event EventGameHandler.OnSelectChange onSelectChange;
    public override event EventGameHandler.OnAvartarChange onAvartarChange;
    public override event EventGameHandler.OnFocusChange onFocusChange;

    public override void OnClick()
    {
    }

    public override void Play(MatchManager matchManager)
    {
    }

    public override void SetupCard()
    {
        if (photonView.IsMine)
        {
            if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.instance.redSideGameObjectName);
                CardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = CardPlayer.GetComponentInChildren<Hand>();
                deck = CardPlayer.GetComponentInChildren<Deck>();


                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
                this.transform.Rotate(new Vector3(180f, 0f, 0f));



            }
            else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.instance.blueSideGameObjectName);
                CardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = CardPlayer.GetComponentInChildren<Hand>();
                deck = CardPlayer.GetComponentInChildren<Deck>();


                //add card to list card in deck
                deck.Add(this);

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
                CardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = CardPlayer.GetComponentInChildren<Hand>();
                deck = CardPlayer.GetComponentInChildren<Deck>();

                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
                this.transform.Rotate(new Vector3(180f, 0f, 0f));

            }
            else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.instance.redSideGameObjectName);
                CardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = CardPlayer.GetComponentInChildren<Hand>();
                deck = CardPlayer.GetComponentInChildren<Deck>();

                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
                this.transform.Rotate(new Vector3(180f, 0f, 0f));

            }
        }
    }

    public override void RegistLocalEvent()
    {
    }

    public override void NetworkingClient_EventReceived(EventData obj)
    {
        var args = obj.GetData();
        if ((RaiseEvent)obj.Code == RaiseEvent.SET_DATA_CARD_EVENT)
        {
            if (args.photonviewID.Equals(photonView.ViewID))
            {
                BaseSpellData = (SpellData)GameData.instance.listCardDataInGame.First(a => a.id.Equals(args.cardDataId));
                LoadCardFromData();
            }
        }
    }

    public override void LoadCardFromData()
    {
        print($"Start Load Data for {_baseSpellData.name}");
        //load data form monster data
        this.Id = _baseSpellData.id;
        this.Name = _baseSpellData.name;
        this.Description = _baseSpellData.description;
        this.Cost = _baseSpellData.cost;
        this.Avartar = _baseSpellData.material;
        if (_baseSpellData.CardEffect != null)
        {
            this.LogicCard = _baseSpellData.CardEffect;
            for (int i = 0; i < this.LogicCard.Length; i++)
            {
                EffectManager.Instance.EffectRegistor(this.LogicCard[i], this);
            }
        }
        print("End Load Data");
    }
}
