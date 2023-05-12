using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CardPlayer : MonoBehaviourPun, IPunObservable
{
    public Hand hand;
    public PlayerCamera camera;
    public Deck deck;
    public GameObject graveyard;
    public HP hp;
    public Mana mana;
    public string side;
    public MatchManager matchManager;

    private void Awake()
    {
        StartCoroutine(SetupPlayer());
    }
    private void Start()
    {
        
    }

    private void Update()
    {
        if (photonView.IsMine)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                hand.clickLeftMouse();
            }
        }
    }
    public IEnumerator SetupPlayer()
    {
        print("SetupPlayer");

        if (photonView.IsMine)
        {
            print("IsMine");
            if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
            {

                //set name
                name = "BluePlayer";
                side = K_Player.K_PlayerSide.Blue;

                //set parent local player
                this.gameObject.transform.parent = GameObject.Find(MatchManager.instance.blueSideGameObjectName).transform;
                matchManager = gameObject.GetComponentInParent<MatchManager>();
                matchManager.bluePlayer = this;
            }
            else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
            {
                //set name
                name = "RedPlayer";
                side = K_Player.K_PlayerSide.Red;


                //set parent local player
                this.gameObject.transform.parent = GameObject.Find(MatchManager.instance.redSideGameObjectName).transform;
                matchManager = gameObject.GetComponentInParent<MatchManager>();
                matchManager.redPlayer = this;
            }
        }
        else //set parent orther player
        {
            if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Blue))
            {
                name = "RedPlayer";
                side = K_Player.K_PlayerSide.Red;

                this.gameObject.transform.parent = GameObject.Find(MatchManager.instance.redSideGameObjectName).transform;
                matchManager = gameObject.GetComponentInParent<MatchManager>();
                matchManager.redPlayer = this;
            }
            else if (MatchManager.instance.localPlayerSide.Equals(K_Player.K_PlayerSide.Red))
            {
                name = "BluePlayer";
                side = K_Player.K_PlayerSide.Blue;

                this.gameObject.transform.parent = GameObject.Find(MatchManager.instance.blueSideGameObjectName).transform;
                matchManager = gameObject.GetComponentInParent<MatchManager>();
                matchManager.bluePlayer = this;
            }
        }

        yield return null;
        //gen deck

    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {

    }

}
