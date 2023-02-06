using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardPlayer : MonoBehaviourPun, IPunObservable
{
    public Hand hand;
    public PlayerCamera camera;
    public Deck deck;
    public int Hp, Mana;

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        throw new System.NotImplementedException();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            hand.clickLeftMouse();
        }
    }

}   
