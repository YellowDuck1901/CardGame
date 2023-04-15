using Assets.GameComponent.Card.CardComponents.Script.UI;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SummonZone : ZoneBase
{
    [HideInInspector] public MonsterCard monsterCard;

    [HideInInspector] public CardPlayer player;

    [HideInInspector] public MatchManager matchManager;

    public override ZoneType Type 
    { 
        get {return _type; }
        set {  _type = value; }
    }

    public override Side Side
    {
        get { return _side; }
        set { _side = value; }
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
        if (obj.Code == RaiseEvent.SUMMON_MONSTER)
        {
            object[] datas = (object[])obj.CustomData;
            int zoneID = (int)datas[0];
            int cardID = (int)datas[1];
            string playerSide = (string)datas[2];

            if (zoneID.Equals(photonView.ViewID))
            {
                MonsterCard card = player.hand.getMonsterCardsInHand().Find(a => a.photonView.ViewID.Equals(cardID));
                if(card != null)
                {
                    card.Summon(this);
                }
            }
        }
        else if (obj.Code == RaiseEvent.MOVE_SUMMONZONE)
        {
            object[] datas = (object[])obj.CustomData;
            int fightZoneID = (int)datas[0];
            int summonZoneID = (int)datas[1];
            int cardID = (int)datas[2];
            string playerSide = (string)datas[3];

            if (summonZoneID.Equals(photonView.ViewID))
            {
                if (playerSide.Equals(K_Player.K_PlayerSide.Blue))
                {
                    FightZone fightZone = matchManager.fightZonesBlue.Single(a => a.photonView.ViewID.Equals(fightZoneID));
                    MonsterCard monsterCard = fightZone.monsterCard;
                    monsterCard.MoveToSummonZone(fightZone, this);         
                }
                else if (playerSide.Equals(K_Player.K_PlayerSide.Red))
                {
                    FightZone fightZone = matchManager.fightZonesRed.Single(a => a.photonView.ViewID.Equals(fightZoneID));
                    MonsterCard monsterCard = fightZone.monsterCard;
                    monsterCard.MoveToSummonZone(fightZone, this);

                }
            }
        }
    }
    #endregion

    //private void OnMouseDown()
    //{
    //    Debug.Log("Select Summon Field");

    //    //True if it's the player turn
    //    if (MatchManager.instance.isPlayerTurn(player.side))
    //    {
    //        print("is player turn");

    //        //find number in hand
    //        MonsterCard monsterCardInHand = player.hand.getMonsterCardsInHand().SingleOrDefault(a => a.IsSelected == true);
    //        if (monsterCardInHand != null
    //            && monsterCardInHand.Position.Equals(CardPosition.InHand)
    //            && !MatchManager.instance.isRightToDefense(player.side))
    //        {
    //            SummonCardInZone(monsterCardInHand);
    //        }


    //        List<FightZone> fightZones = new List<FightZone>();
    //        if (player.side.Equals(K_Player.K_PlayerSide.Blue))
    //        {
    //            if (matchManager.fightZonesBlue.Any(a => a.monsterCard != null))
    //            {
    //                print("1");
    //                fightZones = matchManager.fightZonesBlue.FindAll(a => a.monsterCard != null);

    //                if (fightZones.Count > 0)
    //                {
    //                    print("3");
    //                    foreach (FightZone fightZone in fightZones)
    //                    {
    //                        if (fightZone.monsterCard.IsSelected)
    //                        {
    //                            print("4");
    //                            if (fightZone.monsterCard.Position.Equals(CardPosition.InFightField))
    //                            {
    //                                RaiseMoveCardFromAttackFieldToSummonField(fightZone, fightZone.monsterCard);
    //                                break;
    //                            }
                                
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        else if (player.side.Equals(K_Player.K_PlayerSide.Red))
    //        {
    //            if (matchManager.fightZonesRed.Any(a => a.monsterCard != null))
    //            {
    //                print("1");
    //                fightZones = matchManager.fightZonesRed.FindAll(a => a.monsterCard != null);

    //                if (fightZones.Count > 0)
    //                {
    //                    print("3");
    //                    foreach (FightZone fightZone in fightZones)
    //                    {
    //                        if (fightZone.monsterCard.IsSelected)
    //                        {
    //                            print("4");
    //                            if (fightZone.monsterCard.Position.Equals(CardPosition.InFightField))
    //                            {
    //                                RaiseMoveCardFromAttackFieldToSummonField(fightZone, fightZone.monsterCard);
    //                                break;
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //        }
           
    //    }
       
    //}

    public void SummonCardInZone(MonsterCard monsterCardInHand)
    {
        //summon if monsterCard is select not null and monster card enough condition summon: Mana
        if (monsterCardInHand != null && monsterCardInHand.isCanSummon(player.mana.Number))
        {
            MatchManager.instance.OnClickSwitchTurn();

            // ID zone, ID cardTarget
            object[] datas = new object[] { photonView.ViewID, monsterCardInHand.photonView.ViewID, player.side };
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
            PhotonNetwork.RaiseEvent(RaiseEvent.SUMMON_MONSTER, datas, raiseEventOptions, SendOptions.SendUnreliable);
        }
    }

    public void RaiseMoveCardFromAttackFieldToSummonField(FightZone fightZone ,MonsterCard monsterCard)
    {
        object[] datas = new object[] { fightZone.photonView.ViewID, photonView.ViewID, monsterCard.photonView.ViewID, player.side };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent(RaiseEvent.MOVE_SUMMONZONE, datas, raiseEventOptions, SendOptions.SendUnreliable);
    }

    public  override void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {

    }
    // Start is called before the first frame update

}
