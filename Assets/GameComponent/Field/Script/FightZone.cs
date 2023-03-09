using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FightZone : MonoBehaviourPun, IPunObservable
{
    public enum FieldType
    {
        Attack, Defense
    }

    [HideInInspector] public FieldType type;

    public Renderer Icon;
    public Material AttackIconMaterial;
    public Material DefenseIconMaterial;

    [HideInInspector]
    public bool isSelect;

    [HideInInspector] public MonsterCard monsterCard;

    [HideInInspector] public CardPlayer player;

    [HideInInspector] public MatchManager matchManager;

    private void Start()
    {
        setIconField();
    }

    public void setIconField()
    {
        if (type == FieldType.Attack)
        {
            Icon.material = AttackIconMaterial;
        }
        else
        {
            Icon.material = DefenseIconMaterial;
        }
    }

    public void SwitchActionField(FieldType type)
    {
        this.type = type;
        setIconField();
    }

    #region Raise Event
    private void OnEnable()
    {
        PhotonNetwork.NetworkingClient.EventReceived += NetworkingClient_EventReceived;
    }

    private void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= NetworkingClient_EventReceived;
    }

    private void NetworkingClient_EventReceived(EventData obj)
    {
        if (obj.Code == RaiseEvent.MOVE_FIGHTZONE)
        {
            object[] datas = (object[])obj.CustomData;
            int fightZoneID = (int)datas[0];
            int summonZoneID = (int)datas[1];
            int cardID = (int)datas[2];
            string playerSide = (string)datas[3];

            if (fightZoneID.Equals(photonView.ViewID))
            {
                print("REventReceived MOVE_FIGHTZONE");

                //CardTarget cardTarget = player.hand.getMonsterCardsInHand().Find(a => a.photonView.ViewID.Equals(cardID)).cardTarget;
                SummonZone summonZone = null;
                if (playerSide.Equals(K_Player.K_PlayerSide.Blue))
                {
                    print("ZoneID: " + summonZoneID);

                    foreach(SummonZone summonZone1 in matchManager.summonZonesBlue)
                    {
                        print(summonZone1.photonView.ViewID);
                    }

                    summonZone = matchManager.summonZonesBlue.Single(a => a.photonView.ViewID.Equals(summonZoneID));
                }
                else if (playerSide.Equals(K_Player.K_PlayerSide.Red))
                {
                    print("ZoneID: " + summonZoneID);

                    foreach (SummonZone summonZone1 in matchManager.summonZonesRed)
                    {
                        print(summonZone1.photonView.ViewID);
                    }

                    summonZone = matchManager.summonZonesRed.Single(a => a.photonView.ViewID.Equals(summonZoneID));
                }
                 
                monsterCard = summonZone.monsterCard;
                if (monsterCard != null)
                {
                    monsterCard.MoveToFightZone(this);
                }
            }
        }
    }
    #endregion

    private void OnMouseDown()
    {
        Debug.Log("Select Fight Field");

        //True if it's the player turn
        print("PlayerSide: " + player.side+ "Attack: "+ MatchManager.isRightToAttack(player.side));

        if (MatchManager.isRightToAttack(player.side) || MatchManager.isRightToDefense(player.side))
        {
            print("is Right To Attack");
            MonsterCard monsterCard = null;
            SummonZone summonZoneSelected = null;
            List<SummonZone> summonZones = new List<SummonZone>();

            //get single monster card is select by hand
            if (player.side.Equals(K_Player.K_PlayerSide.Blue))
            {
                if(matchManager.summonZonesBlue.Any(a => a.monsterCard != null))
                {
                    print("1");
                    summonZones = matchManager.summonZonesBlue.FindAll(a => a.monsterCard != null);
                    print("2");

                    if (summonZones.Count > 0)
                    {
                        print("3");
                        foreach(SummonZone monsterZone in summonZones)
                        {
                            if (monsterZone.monsterCard.cardTarget.isSelected)
                            {
                                print("4");
                                monsterCard = monsterZone.monsterCard;
                                summonZoneSelected = monsterZone;
                                break;
                            }
                        }
                       
                    
                    }
                }
                else
                {
                    print("No exist any monster in fightzone");
                }

            }
            else if (player.side.Equals(K_Player.K_PlayerSide.Red))
            {
                if (matchManager.summonZonesRed.Any(a => a.monsterCard != null))
                {
                    print("1");
                    summonZones = matchManager.summonZonesRed.FindAll(a => a.monsterCard != null);
                    print("2");

                    if (summonZones.Count > 0)
                    {
                        print("3");
                        foreach (SummonZone monsterZone in summonZones)
                        {
                            if (monsterZone.monsterCard.cardTarget.isSelected)
                            {
                                print("4");
                                monsterCard = monsterZone.monsterCard;
                                summonZoneSelected = monsterZone;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    print("No exist any monster in fightzone");
                }
            }

            if (monsterCard != null && summonZoneSelected != null)
            {
                print("RaiseEvent.MOVE_FIGHTZONE");
                // ID zone, ID cardTarget
                object[] datas = new object[] { photonView.ViewID, summonZoneSelected.photonView.ViewID, monsterCard.photonView.ViewID, player.side };
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                PhotonNetwork.RaiseEvent(RaiseEvent.MOVE_FIGHTZONE, datas, raiseEventOptions, SendOptions.SendUnreliable);
            }
        }
    }


    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
    }
    // Start is called before the first frame update
}
