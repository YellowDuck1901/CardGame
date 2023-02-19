using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Deck : MonoBehaviourPun, IPunObservable
{
    // step 1 user have list id card in deck
    private List<string> cardsID = new List<string>();

    //list data get by id cards 
     public List<MonsterData> monsterDatas = new List<MonsterData>();

    //list monsters card in deck
    [SerializeField]
    public List<MonsterCard> monsterCards = new List<MonsterCard>();

    //object to Instantiate
    [SerializeField]
    private GameObject MonsterCard;


    [Space(10)]
    [Header("Position Instantiate")]


    List<MonsterData> listAllData;

    public bool finishCardDataLoad;

    public Vector3 offsetInstantiate;

     Vector3 positionTopDeck;
    private void Start()
    {
        finishCardDataLoad = true;

        offsetInstantiate = new Vector3(0f, 0.3f, 0f);
        positionTopDeck = transform.position; //postion will instantite

    }

    public IEnumerator getCardDataInDeck()
    {
        //get all monster data in game
        listAllData = MonsterDataManager.instance.getListMonsterDatas();

        //we have a list monster ID get by server

        cardsID.Add(listAllData[0].id);
        cardsID.Add(listAllData[1].id);
        cardsID.Add(listAllData[0].id);
        cardsID.Add(listAllData[1].id);
        cardsID.Add(listAllData[0].id);
        cardsID.Add(listAllData[1].id);
        cardsID.Add(listAllData[0].id);
        cardsID.Add(listAllData[1].id);

        //find card data by card id user have
        foreach (string id in cardsID)
        {
            MonsterData a = listAllData.Single(a => a.id.Equals(id));
            if (a != null) monsterDatas.Add(a);
        }
        yield return null;
    }

    public IEnumerator CreateMonsterCardsInDeck()
    {

        foreach (MonsterData monsterData in monsterDatas)
        {
            MonsterCard monsterCard = PhotonNetwork.Instantiate("MonsterCard", Vector3.zero, Quaternion.identity).GetComponent<MonsterCard>();
            //StartCoroutine(monsterCard.setDataMonster(monsterData));

            //raise event
            object[] datas = new object[] { monsterData.id, monsterCard.photonView.ViewID };
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
            PhotonNetwork.RaiseEvent(RaiseEvent.SET_DATA_MONSTER_EVENT, datas, raiseEventOptions, SendOptions.SendUnreliable);
        }

        yield return null;
    }
    //public IEnumerator genaratorCardInDeck()
    //{
    //    print("genaratorCardInDeck");


    //    //create monster card and instantite
    //    foreach (MonsterData monsterData in monsterDatas)
    //    {
    //        MonsterCard monsterCard = PhotonNetwork.Instantiate("MonsterCard", Vector3.zero, Quaternion.identity).GetComponent<MonsterCard>();
    //        monsterCard.setMonsterData(monsterData);
    //        monsterCards.Add(monsterCard);


    //        //monsterCard.transform.parent = this.transform;
    //        //monsterCard.setMonsterData(monsterData);
    //        //monsterCard.loadCardData();
    //        //positionInstantite = new Vector3(positionInstantite.x + offsetInstantiate.x, positionInstantite.y + offsetInstantiate.y, positionInstantite.z + offsetInstantiate.z);
    //    }

    //    //shuffle deck
    //    shuffleDeck();

    //    yield return null;
    //}


    public void shuffleDeck()
    {
        Debug.Log("shuffleDeck");
        for (int i = 0; i < monsterCards.Count; i++)
        {
            int randomIndex = Random.Range(i, monsterCards.Count);
            MonsterCard temp = monsterCards[i];
            Vector3 tempTranform1 = monsterCards[i].gameObject.transform.localPosition;
            Vector3 tempTranform2 = monsterCards[randomIndex].gameObject.transform.localPosition;

            //Debug.Log("1B ,Index " + i + ", Postion: " + monsterCards[i].gameObject.transform.localPosition.y);
            //Debug.Log("2B ,Index " + randomIndex + ", Postion: " + monsterCards[randomIndex].gameObject.transform.localPosition.y);

            monsterCards[i] = monsterCards[randomIndex];
            monsterCards[i].gameObject.transform.localPosition = tempTranform1;

            monsterCards[randomIndex] = temp;
            monsterCards[randomIndex].gameObject.transform.localPosition = tempTranform2;
            //Debug.Log("1B " + i + ", Postion: " + monsterCards[i].gameObject.transform.localPosition.y);
            //Debug.Log("2B " + randomIndex + ", Postion: " + monsterCards[randomIndex].gameObject.transform.localPosition.y);

        }
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {

    }

    public  Vector3 PositionInitialCardInDeck
    {
         private set
        {
            positionTopDeck = value;
        }

        get
        {
            positionTopDeck = new Vector3(positionTopDeck.x + offsetInstantiate.x, positionTopDeck.y + offsetInstantiate.y, positionTopDeck.z + offsetInstantiate.z);
            return positionTopDeck;
        }
    }

}
