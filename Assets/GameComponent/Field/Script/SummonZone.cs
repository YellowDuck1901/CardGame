using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SummonZone : MonoBehaviourPun, IPunObservable
{
    [HideInInspector] MonsterCard monsterCard;

    [HideInInspector] public CardPlayer player;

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

            if (zoneID.Equals(photonView.ViewID))
            {
                CardTarget cardTarget = player.hand.getMonsterCardsInHand().Find(a => a.photonView.ViewID.Equals(cardID)).cardTarget;
                if(cardTarget!= null)
                {
                    cardTarget.card.Summon(this);
                }
            }
        }
    }
    #endregion

    private void OnMouseDown()
    {
        Debug.Log("Select Summon Field");
        MonsterCard monsterCard = player.hand.getMonsterCardsInHand().Single(a => a.cardTarget.isSelected == true);

        if (monsterCard != null && monsterCard.isCanPlay(player.mana.Number))
        {
            // ID zone, ID cardTarget
            object[] datas = new object[] { photonView.ViewID, monsterCard.photonView.ViewID};
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
            PhotonNetwork.RaiseEvent(RaiseEvent.SUMMON_MONSTER, datas, raiseEventOptions, SendOptions.SendUnreliable);
        }

    }

    //void summon(CardTarget cardTarget)
    //{
    //    cardTarget.isSelected = false;
    //    player.hand.RemoveCardFormHand(cardTarget);
    //    player.hand.SortPostionRotationCardInHand();

    //    monsterCard = cardTarget.card;
    //    monsterCard.cardPoisition = CardPosition.InField;
    //    monsterCard.transform.parent = null;
    //    monsterCard.gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
    //    monsterCard.transform.parent = gameObject.transform;
    //    monsterCard.gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);

    //    cardTarget.outlineCard.SetActive(false);
    //}

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
    }
    // Start is called before the first frame update

}
