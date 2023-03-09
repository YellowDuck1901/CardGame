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

public class MonsterCard : MonoBehaviourPun, IPunObservable
{
    [Header("Reference Display")]
    private MonsterData monsterData;
    private TextMeshProUGUI nameText;
    private TextMeshProUGUI descriptionText;
    private TextMeshProUGUI costText;
    private TextMeshProUGUI atkText;
    private TextMeshProUGUI hpText;
    private MeshRenderer avatarCard;

    [Space(10)]
    [Header("Inforamtion")]
    [SerializeField] private string _name;
    [SerializeField] private string _description;

    [Space(10)]
    [Header("Stats")]
    [SerializeField] private int _atk;
    [SerializeField] private int _hp;
    [SerializeField] private int _mp;


    [Space(10)]
    [Header("State Card")]
    public CardPosition cardPoisition;

    public CardTarget cardTarget;

    public CardPlayer cardPlayer;
    public Hand hand;
    public Deck deck;
    public void Awake()
    {
        SetupMonsterCard();
    }

    #region Get Set
    public string Name 
    {
        get { return this._name; }
        set { this._name = value; UpdateNameCard(); }
    }
    public string Description
    {
        get { return this._description; }
        set { this._description = value; UpdateDescriptionCard(); }

    }
    public int Atk
    {
        get { return this._atk; }
        set { this._atk = value; UpdateAtkCard(); }

    }
    public int Hp
    {
        get { return this._hp; }
        set { this._hp = value; UpdateHPCard(); }

    }
    public int Cost
    {
        get { return this._mp; }
        set { this._mp = value; UpdateCostCard(); }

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
        GameObject canvas = transform.Find("Canvas_Text").gameObject;
        nameText = canvas.transform.Find("NameCard").GetComponent<TextMeshProUGUI>();
        descriptionText = canvas.transform.Find("DescriptionCard").GetComponent<TextMeshProUGUI>();
        costText = canvas.transform.Find("CostCard").GetComponent<TextMeshProUGUI>();
        atkText = canvas.transform.Find("AtkCard").GetComponent<TextMeshProUGUI>();
        hpText = canvas.transform.Find("HPCard").GetComponent<TextMeshProUGUI>();
        avatarCard = transform.Find("AvatarCard").GetComponent<MeshRenderer>();

        //load data form monster data
        Name = monsterData.name;
        Description = monsterData.description;
        Cost = monsterData.cost;
        Atk = monsterData.atk;
        Hp = monsterData.hp;
        avatarCard.material = monsterData.material;

        //update in UI
        
    }

    private void SetupMonsterCard()
    {
        if (photonView.IsMine)
        {
            if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.redSideGameObjectName);
                cardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = cardPlayer.GetComponentInChildren<Hand>();
                deck = cardPlayer.GetComponentInChildren<Deck>();


                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.monsterCards.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;

            }
            else if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.blueSideGameObjectName);
                cardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = cardPlayer.GetComponentInChildren<Hand>();
                deck = cardPlayer.GetComponentInChildren<Deck>();

                //add card to list card in deck
                deck.monsterCards.Add(this);

                //becom children of deck
                this.transform.parent = deck.transform;

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
            }
        }
        else
        {
            if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
            {
                //set parent
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.blueSideGameObjectName);
                cardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = cardPlayer.GetComponentInChildren<Hand>();
                deck = cardPlayer.GetComponentInChildren<Deck>();

                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.monsterCards.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
            }
            else if (MatchManager.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
            {
                //get player, hand, deck
                GameObject side = GameObject.Find(MatchManager.redSideGameObjectName);
                cardPlayer = side.transform.GetComponentInChildren<CardPlayer>();
                hand = cardPlayer.GetComponentInChildren<Hand>();
                deck = cardPlayer.GetComponentInChildren<Deck>();

                //becom children of deck
                this.transform.parent = deck.transform;

                //add card to list card in deck
                deck.monsterCards.Add(this);

                //set position
                this.transform.position = deck.PositionInitialCardInDeck;
            }
        }
      
    }
    #endregion

    #region Update Information Card Display
    private void UpdateNameCard()
    {
        nameText.text = Name;
    }

    private void UpdateDescriptionCard()
    {
        descriptionText.text = Description;
    }

    private void UpdateCostCard()
    {
        costText.text = Cost.ToString();
    }

    private void UpdateHPCard()
    {
        hpText.text = Hp.ToString();
    }
    private void UpdateAtkCard()
    {
        atkText.text = Atk.ToString();
    }
    #endregion

    #region Ations

    public void attack(MonsterCard[] opponentsCard)
    {
        foreach (MonsterCard opponent in opponentsCard)
        {
            opponent.takeDamage(this.monsterData.id, this._atk);
        }
    }

    public void takeDamage(string idAttacker, int damage)
    {
        this._hp -= damage;
    }

    //click --> call funct --> switch cam --> wait click file --> click filed --> summon
    public void Summon(SummonZone summonField)
    {
        cardTarget.isSelected = false;

        //change card from hand to summon zone 
        cardPlayer.hand.RemoveCardFormHand(cardTarget);
        cardPlayer.hand.SortPostionRotationCardInHand();
        this.cardPoisition = CardPosition.InSummonField;
        this.transform.parent = null;
        this.gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
        this.transform.parent = summonField.transform;
        this.gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
        cardTarget.outlineCard.SetActive(false);

        summonField.monsterCard = this;
        //pay for cost
        cardPlayer.mana.Number -= _mp;
    }

    public void MoveToFightZone(FightZone fightZone)
    {
        cardTarget.isSelected = false;

        //change card from hand to summon zone 
        this.cardPoisition = CardPosition.InFightField;
        this.transform.parent = null;
        this.gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
        this.transform.parent = fightZone.transform;
        this.gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
        cardTarget.outlineCard.SetActive(false);
    }

    public void MoveToSummonZone(FightZone fightZone, SummonZone summonZone)
    {
        cardTarget.isSelected = false;

        //change card from hand to summon zone 
        this.cardPoisition = CardPosition.InSummonField;
        this.transform.parent = null;
        this.gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
        this.transform.parent = summonZone.transform;
        this.gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
        cardTarget.outlineCard.SetActive(false);

        fightZone.monsterCard = null;
        summonZone.monsterCard = this;
     
    }
    #endregion



    #region Funtional
    public bool isCanSummon(int manaPlayer)
    {
        return manaPlayer >= this._mp;
    }

    public bool isDestroy()
    {
        if (_hp <= 0)
        {
            return true;
        }
        else return false;
    }
    #endregion

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        
    }

}
