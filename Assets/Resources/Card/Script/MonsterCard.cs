using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class MonsterCard : MonoBehaviour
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

    void Start()
    {
    }

    public void setMonsterData(MonsterData monsterData)
    {
        this.monsterData = monsterData;
    }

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
    public void summon(SummonField summonField)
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
}
