using System;
using TMPro;
using UnityEngine;


public abstract class UICardBase<T> : MonoBehaviour where T : CardBase<T>
{
    #region UI
    private TextMeshProUGUI _name;
    private TextMeshProUGUI _cost;
    private TextMeshProUGUI _description;
    private MeshRenderer _avatar;
    private T _card;
    public TextMeshProUGUI Name
    {
        get
        {
            return _name;
        }
        set
        {
            _name = value;
        }
    }
    public TextMeshProUGUI Cost
    {
        get
        {
            return _cost;
        }
        set
        {
            _cost = value;
        }
    }

    public TextMeshProUGUI Description
    {
        get
        {
            return _description;
        }
        set
        {
            _description = value;
        }
    }

    public MeshRenderer Avatar
    {
        get
        {
            return _avatar;
        }
        set
        {
            _avatar = value;
        }
    }

    public T Card
    {
        get
        {
            return _card;
        }
        set
        {
            _card = value;
        }

    }

    //public abstract void Awake();

    public abstract void updateName(string Name);/* => this.Name.text = name;*/
    public abstract void updateDescription(string Description);/* => this.Description.text = Description;*/
    public abstract void updateCost(int Cost);/* => this.Cost.text = Cost.ToString();*/
    public abstract void updateAvatar(Material Avatar);/* => this.Avatar.material = Avatar;*/

    #endregion
    #region Logic

    public bool isSelected;
    public bool isEnter;
    public bool isSelectedCard;
    public bool isForcus;

    public GameObject outlineCard;

    public Vector3 OriginPostion;
    public Vector3 OriginRotation;

    private Hand _hand;

    //public MonsterCard card;
    //private CardBase _card;


    [Header("Effect")]
    [SerializeField] Vector3 offsetPostionEnter;

    [SerializeField] Vector3 RotationEnter;

    #region Set Get
    public Hand Hand
    {
        set { _hand = value; }
        get { return _hand; }
    }

    #endregion
    public void OnMouseEnter()
    {
        if (_card.Position == CardPosition.InHand)
        {
            if (Hand == null) Hand = _card.gameObject.GetComponentInParent<Hand>();

            if (!isEnter)
            {
                EnterCard();
                isEnter = true;
            }
        }
    }

    private void OnMouseExit()
    {
        if (_card.Position == CardPosition.InHand)
        {
            if (isEnter)
            {
                UnEnterCard();
                isEnter = false;
            }
        }
    }
    
    public abstract void OnClickOnCard();

    public void EnterCard()
    {
        //turn on effect

        this.OriginPostion = _card.gameObject.transform.localPosition;
        this.OriginRotation = _card.gameObject.transform.localRotation.ToEulerAngles();

        _card.gameObject.transform.localPosition = new Vector3(this.OriginPostion.x + offsetPostionEnter.x,
                                                this.OriginPostion.y + offsetPostionEnter.y,
                                                offsetPostionEnter.z);
        _card.gameObject.transform.localRotation = Quaternion.EulerAngles(RotationEnter);

    }

    public void UnEnterCard()
    {
        //turn off effect
        _card.gameObject.transform.localPosition = this.OriginPostion;
        _card.gameObject.transform.localRotation = Quaternion.EulerAngles(this.OriginRotation);
    }

    public bool FocusCard()
    {
        print($"FocusCard card {_card.Name}");
        if (this.outlineCard != null)
        {
            this.isForcus = true;
            //this.isSelected = true;
            //_card.IsSelected = true;
            this.outlineCard.SetActive(true);
        }
        return this.outlineCard.activeSelf;
    }
    public bool UnFocusCard()
    {
        print($"UnFocusCard card {_card.Name}");
        if (this.outlineCard != null)
        {
            this.isForcus = false;
            //this.isSelected = true;
            //_card.IsSelected = false; // focus se reset isSelected trong truong hop nhieu select
           if(!_card.IsSelected) this.outlineCard.SetActive(false);
        }
        return this.outlineCard.activeSelf;
    }
    public bool SelectCard()
    {
        print($"select card {_card.Name}");
        if (this.outlineCard != null)
        {
            this.isSelected = true;
            //_card.IsSelected = true;
            this.outlineCard.SetActive(true);
        }
        return this.outlineCard.activeSelf;
    }

    public bool UnSelectCard()
    {
        print($"unselect card {_card.Name}");
        if (this.outlineCard != null)
        {
            this.isSelected = false;
            //_card.IsSelected = false;
            this.outlineCard.SetActive(false);
        }
        return this.outlineCard.activeSelf;
    }
    #endregion
}

