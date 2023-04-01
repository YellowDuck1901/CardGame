using JetBrains.Annotations;
using Newtonsoft.Json;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public abstract class CardBase<T> : MonoBehaviourPun, IPunObservable where T : CardBase<T>
{
    protected string _id;
    protected string _name;
    protected string _description;
    protected int _cost;
    protected CardPosition _position;
    protected UICardBase<T> _ui;

    public string Id
    {
        get
        {
            return _id;
        }
        set
        {
            _id = value;
        }
    }
    public string Name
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
    public string Description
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
    public int Cost
    {
        get { return _cost; }
        set
        {
            _cost = value;
        }
    }

    public abstract void Awake();

    public CardPosition Position
    {
        get
        {
            return _position;
        }
        set
        {
            _position = value;
        }
    }

    public virtual UICardBase<T> UI
    {
        get
        {
            return _ui;
        }
        set
        {
            _ui = value;
        }
    }

    public abstract void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info);

    public string toJson()
    {
        return "";
    }

    public override string ToString()
    {
        return $"{Name} ";
    }
}

