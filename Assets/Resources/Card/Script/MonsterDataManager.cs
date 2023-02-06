using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterDataManager : MonoBehaviour
{
    public static MonsterDataManager instance;

    [SerializeField] protected List<MonsterData> MonsterDatas = new List<MonsterData>();

    public GameObject MonsterCard;
    void Start()
    {
        if (instance != null) { Debug.LogError("MonsterDataManager have 2"); }
        instance = this;

        LoadMonsterDatas();

    }

    public List<MonsterData> getListMonsterDatas()
    {
        return MonsterDatas;
    }

    public void LoadMonsterDatas()
    {
        if (this.MonsterDatas.Count > 0) return;

        MonsterData[] MonsterDatas = Resources.FindObjectsOfTypeAll(typeof(MonsterData)) as MonsterData[];
        foreach (MonsterData MonsterData in MonsterDatas)
        {
            this.MonsterDatas.Add(MonsterData);
        }
        //genCards();
    }

    public void genCards()
    {
        foreach (MonsterData monsterData in MonsterDatas)
        {
            MonsterCard monsterCard = Instantiate(MonsterCard, new Vector3(0f, 0f, 0f), Quaternion.identity).GetComponent<MonsterCard>();
            monsterCard.setMonsterData(monsterData);

        }
    }


}
