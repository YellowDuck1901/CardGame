using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Deck : MonoBehaviour
{
    // step 1 user have list id card in deck
    private List<string> cardsID = new List<string>();

    //list data get by id cards 
    private List<MonsterData> monsterDatas = new List<MonsterData>();

    //list monsters card in deck
    [SerializeField]
    public List<MonsterCard> monsterCards = new List<MonsterCard>();

    //object to Instantiate
    [SerializeField]
    private GameObject MonsterCard;

    [SerializeField] private MonsterDataManager monsterDataManager;

    [Space(10)]
    [Header("Position Instantiate")]

    public Vector3 offsetInstantiate;

    List<MonsterData> listAllData;

    public bool finishCardDataLoad;

    private void Start()
    {
        finishCardDataLoad = true;
    }


    public void genaratorCardInDeck()
    {
        listAllData = monsterDataManager.getListMonsterDatas();

        //test if user have a list id deck when begin match
        cardsID.Add(listAllData[0].id);
        cardsID.Add(listAllData[1].id);
        cardsID.Add(listAllData[0].id);
        cardsID.Add(listAllData[1].id);
        cardsID.Add(listAllData[0].id);
        cardsID.Add(listAllData[0].id);
        cardsID.Add(listAllData[1].id);
        cardsID.Add(listAllData[1].id);

        //find card data by card id user have
        foreach (string id in cardsID)
        {
            MonsterData a = listAllData.Single(a => a.id.Equals(id));
            if (a != null) monsterDatas.Add(a);
        }

        Vector3 positionInstantite = transform.position; //postion will instantite

        //create monster card and instantite
        foreach (MonsterData monsterData in monsterDatas)
        {
            MonsterCard monsterCard = Instantiate(MonsterCard, positionInstantite, Quaternion.identity).GetComponent<MonsterCard>();
            monsterCards.Add(monsterCard);
            monsterCard.transform.parent = this.transform;
            monsterCard.setMonsterData(monsterData);
            monsterCard.loadCardData();
            positionInstantite = new Vector3(positionInstantite.x + offsetInstantiate.x, positionInstantite.y + offsetInstantiate.y, positionInstantite.z + offsetInstantiate.z);
        }

        //shuffle deck
        shuffleDeck();

    }


    public void shuffleDeck()
    {
        Debug.Log("Suff");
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

}
