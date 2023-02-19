using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterDataManager : MonoBehaviour
{
    public static MonsterDataManager instance;

    [SerializeField] protected List<MonsterData> listMonsterData= new List<MonsterData>();

    public GameObject MonsterCard;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (instance != null) { Debug.LogError("MonsterDataManager have 2");
            Destroy(gameObject);
        }

        instance = this;

        Invoke("LoadMonsterDatas", 1f);
    }

    public List<MonsterData> getListMonsterDatas()
    {
        return listMonsterData;
    }

    public void LoadMonsterDatas()
    {
        //MonsterData[] MonsterDatas = Resources.FindObjectsOfTypeAll(typeof(MonsterData)) as MonsterData[];
        Debug.Log("LoadMonsterDatas");

        MonsterData[] MonsterDatas = Resources.LoadAll<MonsterData>("CardsData");
        foreach (MonsterData MonsterData in MonsterDatas)
        {
            listMonsterData.Add(MonsterData);
            Debug.Log("LoadData, Size: "+listMonsterData.Count);
        }
    }
    
}
