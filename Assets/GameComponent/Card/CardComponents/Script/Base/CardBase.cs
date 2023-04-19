using JetBrains.Annotations;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public enum Rarity
{
    Normal,
    Elite,
    Legendary,
    Savior
};

public enum CardPosition
{
    InDeck, InHand, InFightField, InSummonField, InGraveyard,
}

public enum CardOwner
{
    You, Opponent
}

public enum CardType
{
    Monster, Spell
}

public abstract class CardBase<T> : MonoBehaviourPun, IPunObservable where T : CardBase<T>
{
    protected string _id;
    protected string _name;
    protected string _description;
    protected int _cost;
    protected bool _isSelected;
    protected Material _avartar;
    protected bool _forcusable;
    protected bool _isFocus;
    protected CardPosition _position;
    protected CardOwner _owner;
    protected CardType _type;

    // UICardBase<T> _ui;
    public delegate void OnNameChange(string name);
    public abstract event OnNameChange onNameChange;

    public delegate void OnCostChange(int cost);
    public abstract event OnCostChange onCostChange;

    public delegate void OnDescriptionChange(string description);
    public abstract event OnDescriptionChange onDescriptionChange;

    public delegate void OnPositionChange(CardPosition position);
    public abstract event OnPositionChange onPositionChange;

    public delegate void OnSelectChange(bool value);
    public abstract event OnSelectChange onSelectChange;

    public delegate void OnAvartarChange(Material material);
    public abstract event OnAvartarChange onAvartarChange;

    public delegate void OnFocusChange(bool value);
    public abstract event OnFocusChange onFocusChange;

    public abstract string Id
    {
        get; set;
    }
    public abstract string Name
    {
        get; set;
    }
    public abstract string Description
    {
        get; set;
    }
    public abstract int Cost
    {
        get; set;
    }
    public abstract bool IsSelected
    {
        get; set;
    }
    public abstract bool Forcusable
    {
        get; set;
    }
    public abstract bool IsFocus
    {
        get; set;
    }

    public abstract CardPosition Position
    {
        get; set;
    }

    public abstract CardOwner CardOwner { get; set; }

    public abstract CardType CardType { get; set; }

    public abstract Material Avartar { get; set; }

    public abstract void Play();

    public abstract void OnClick();

    public abstract void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info);

    public string toJson()
    {
        return "";
    }

    public override string ToString()
    {
        return $"{Name} ";
    }

    public void OnMouseDown()
    {
        OnClick();
    }
}

