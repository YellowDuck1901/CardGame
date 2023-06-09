using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Deck : MonoBehaviourPun, IPunObservable
{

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



    public bool finishCardDataLoad;

    public Vector3 offsetInstantiate;

    Vector3 positionTopDeck;
    private void Start()
    {
        finishCardDataLoad = true;

        offsetInstantiate = new Vector3(0f, 0.3f, 0f);
        positionTopDeck = transform.position; //postion will instantite

    }
    /// <summary>
    /// Initial for Desk in match
    /// </summary>
    /// <param name="deckCode"> a string type with Serialize a desk from player's collection</param>
    /// <returns></returns>
    public IEnumerator getCardDataInDeck(string deckCode)
    {
        //get all monster data in game
        List<MonsterData> listMonsterDataInGame = GameData.instance.listMonsterDataInGame;

        //list id card in deck
        print("DeckCode : " + deckCode);
        List<string> listCardID = deckCode.Split('_').ToList();
        print("Desk before: \n" + string.Join(",", listCardID.ToArray()));
        if (listCardID != null)
        {
            listCardID.Shuffle();
        }
        print("Desk after: \n" + string.Join(",", listCardID.ToArray()));

        foreach (string str in listCardID)
        {
            if (!string.IsNullOrEmpty(str))
            {
                string[] arr = str.Split(':');
                string id = arr[0];
                int amount = Int32.Parse(arr[1]);

                for (int i = 0; i < amount; i++)
                {
                    MonsterData data = listMonsterDataInGame.First(a => a.id.Equals(id));
                    if (data != null) monsterDatas.Add(data);
                }
            }
        }
        yield return null;
    }
    /// <summary>
    /// Create 3d monster model card and raise photon event for 2 player set up for each card
    /// </summary>
    /// <returns></returns>
    public IEnumerator CreateMonsterCardsInDeck()
    {

        foreach (MonsterData monsterData in monsterDatas)
        {

            MonsterCard monsterCard = PhotonNetwork.Instantiate("MonsterCard", Vector3.zero, Quaternion.identity).GetComponent<MonsterCard>(); //create a monster without data

            /*
             * Raise Event for 2 player create same data for card
             */
            object[] datas = new object[] { monsterData.id, monsterCard.photonView.ViewID };
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
            PhotonNetwork.RaiseEvent((byte)RaiseEvent.SET_DATA_MONSTER_EVENT, datas, raiseEventOptions, SendOptions.SendUnreliable);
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
            int randomIndex = UnityEngine.Random.Range(i, monsterCards.Count);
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

    public Vector3 PositionInitialCardInDeck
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
