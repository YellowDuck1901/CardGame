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

public class MonsterCard : CardBase, IMonsterData
{
    [Header("Reference Display")]
    private MonsterData monsterData;
    //private TextMeshProUGUI nameText;
    //private TextMeshProUGUI descriptionText;
    //private TextMeshProUGUI costText;
    //private TextMeshProUGUI atkText;
    //private TextMeshProUGUI hpText;
    //private MeshRenderer avatarCard;

    //[Space(10)]
    //[Header("Inforamtion")]
    //[SerializeField] private string _name;
    //[SerializeField] private string _description;

    [Space(10)]
    [Header("Stats")]
    [SerializeField] private int _atk;
    [SerializeField] private int _hp;
    //[SerializeField] private int _mp;


    [Space(10)]
    [Header("State Card")]
    //public CardPosition cardPoisition;

    //public CardTarget cardTarget;
    [SerializeField] private UIMonsterCard _ui;

    public CardPlayer cardPlayer;
    public Hand hand;
    public Deck deck;
    public void Awake()
    {
        SetupMonsterCard();
    }

    #region Get Set

    public UIMonsterCard UI
    {
        get { return _ui; }
        set {_ui = value; }
    }
    //public string Name 
    //{
    //    get { return this._name; }
    //    set { this._name = value; UpdateNameCard(); }
    //}
    //public string Description
    //{
    //    get { return this._description; }
    //    set { this._description = value; UpdateDescriptionCard(); }

    //}
    public int Atk
    {
        get { return this._atk; }
        set { this._atk = value; UpdateAtkCard(); }

    }
    public int Hp
    {
        get { return this._hp; }
        set 
        { 
            this._hp = value; 
            UpdateHPCard();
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
        UI = gameObject.GetComponent<UIMonsterCard>();
        GameObject canvas = transform.Find("Canvas_Text").gameObject;
        UI.Name = canvas.transform.Find("NameCard").GetComponent<TextMeshProUGUI>();
        UI.Description = canvas.transform.Find("DescriptionCard").GetComponent<TextMeshProUGUI>();
        UI.Cost = canvas.transform.Find("CostCard").GetComponent<TextMeshProUGUI>();
        UI.Attack = canvas.transform.Find("AtkCard").GetComponent<TextMeshProUGUI>();
        UI.Hp = canvas.transform.Find("HPCard").GetComponent<TextMeshProUGUI>();
        UI.Avatar = transform.Find("AvatarCard").GetComponent<MeshRenderer>();

        //load data form monster data
        Name = monsterData.name;
        Description = monsterData.description;
        Cost = monsterData.cost;
        Atk = monsterData.atk;
        Hp = monsterData.hp;
        UI.Avatar.material = monsterData.material;

        //update in UI
        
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
                this.transform.Rotate(new Vector3(180f,0f,0f));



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
    private void UpdateNameCard()
    {
        UI.Name.text = Name;
    }

    private void UpdateDescriptionCard()
    {
        UI.Description.text = Description;
    }

    private void UpdateCostCard()
    {
        UI.Cost.text = Cost.ToString();
    }

    private void UpdateHPCard()
    {
        UI.Hp.text = Hp.ToString();
    }
    private void UpdateAtkCard()
    {
        UI.Attack.text = Atk.ToString();
    }
    #endregion

    #region Ations

    public void attack(MonsterCard opponentCard)
    {

        opponentCard.Hp -= this.Atk;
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
}
