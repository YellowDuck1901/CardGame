using ExitGames.Client.Photon;
using Photon.Pun;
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
    [SerializeField] private int _cost;


    [Space(10)]
    [Header("State Card")]
    public CardPosition cardPoisition;


    public CardPlayer cardPlayer;
    public Hand hand;
    public Deck deck;

    // Start is called before the first frame update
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
        get { return this._cost; }
        set { this._cost = value; UpdateCostCard(); }

    }

    public void Awake()
    {
        SetupMonsterCard();
    }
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
                monsterData = deck.monsterDatas.First(a => a.id.Equals(cardDataId));
                loadCardData();
            }
        }
    }
    #endregion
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

    //[PunRPC]
    //private void RPC_setDataMonster(string monsterDataID)
    //{
    //    MonsterData a  =null;
    //    try
    //    {   
    //        a = deck.monsterDatas.First(a => a.id.Equals(monsterDataID));

    //    }
    //    catch
    //    {

    //    }

    //    if (a != null)
    //    {
    //        print("CardPlayer: " + cardPlayer.name);
    //        monsterData = a;
    //        loadCardData();
    //        print("Find");
    //    }
    //    else
    //    {
    //        print("CardPlayer: " + cardPlayer.name);
    //        print("Can't find\nID Send: "+monsterDataID+"\nList MonsterData: ");
    //        foreach(MonsterData mb in deck.monsterDatas)
    //        {
    //            print(mb.id);
    //        }
    //    }

    //}

    //public IEnumerator setDataMonster(MonsterData monsterData)
    //{
    //    while (true)
    //    {
    //        if(deck != null && cardPlayer!=null && hand != null)
    //        {
    //            photonView.RPC("RPC_setDataMonster", RpcTarget.All, monsterData.id);
    //            break;
    //        }
    //        yield return null;
    //    }
    //}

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
    public void summon(SummonZone summonField)
    {
        if (!canPlay(10)) return;

        this.transform.parent = summonField.gameObject.transform;
        this.transform.localPosition = new Vector3(0f, 0f, 0f);
        this.transform.localRotation = Quaternion.identity;
    }
    #endregion

    

    #region Check Status of object
    public bool canPlay(int mana)
    {
        return mana >= this._cost;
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
