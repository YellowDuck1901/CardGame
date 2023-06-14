using Assets.GameComponent.Card.LogicCard;
using JetBrains.Annotations;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using UnityEngine;
using static EventGameHandler;


public enum SpellType
{
    Slow, Fast
}
public enum Rarity
{
    Normal,
    Elite,
    Legendary,
    Savior
};

public enum CardPosition
{
    InDeck, InHand, InFightField, InSummonField, InGraveyard, All
}

public enum CardOwner
{
    You, Opponent
}

public enum CardType
{
    Monster, Spell
}

public enum RegionCard
{
    FrostClaw,
    ForestBeast,
    Gloaming
}

public abstract class CardBase : MonoBehaviourPun, IPunObservable
{
    protected string _id;
    protected string _name;
    protected string _description;
    protected int _cost;
    protected CardPosition _position;
    protected bool _isSelectable;
    protected bool _isSelected;
    protected Material _avartar;
    protected bool _forcusable;
    protected bool _isFocus;
    protected CardOwner _owner;
    protected CardType _type;
    protected CardPlayer _cardPlayer;
    
    // UICardBase<T> _ui;

    public abstract event OnNameChange onNameChange;
    public abstract event OnCostChange onCostChange;
    public abstract event OnDescriptionChange onDescriptionChange;
    public abstract event OnPositionChange onPositionChange;
    public abstract event OnSelectChange onSelectChange;
    public abstract event OnAvartarChange onAvartarChange;
    public abstract event OnFocusChange onFocusChange;

    public List<AbstractEffect> EffectSContain = new();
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

    public abstract bool IsSelectAble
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

    public abstract CardPlayer CardPlayer { get; set; }

    public abstract Material Avartar { get; set; }

    public abstract void Play(MatchManager matchManager);

    public abstract void OnClick();

    public abstract void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info);

    public string toJson()
    {
        return "";
    }

    public override string ToString()
    {
        return $"{Name}";
    }

    public void OnMouseDown()
    {
        OnClick();
    }
}

