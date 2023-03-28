using JetBrains.Annotations;
using Newtonsoft.Json;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public abstract class CardBase: MonoBehaviourPun, IPunObservable
{
    private string _id;
    private string _name;
    private string _description;
    private int _cost;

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
        get
        {
            return _cost;
        }
        set
        {
            _cost = value;
        }
    }

    public abstract void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info);

    public abstract void Play();

    public string toJson()
    {
        return "";
    }

    public override string ToString()
    {
        return $"{Name} ";
    }
}
