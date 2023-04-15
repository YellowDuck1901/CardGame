using Photon.Pun;
using System;
using Assets.GameComponent.Card.CardComponents.Script.UI;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ZoneType
{
    Attack, Defense, Summon
}

public abstract  class ZoneBase : MonoBehaviourPun, IPunObservable
{
    protected ZoneType _type;
    protected Side _side;

    public abstract ZoneType Type { get; set; }
    public abstract Side Side { get; set; }


    public void OnMouseDown()
    {
        //onclick function in here
    }

    public abstract void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info);
}
