using Assets.GameComponent.Card.CardComponents.Script;
using Assets.GameComponent.Card.LogicCard;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.GameComponent.Card.Logic.Effect.CreateCard
{
    [SRName("Logic/Effect/CreateCard")]
    public class CreateCard : AbstractEffect
    {
        public ScriptableObject CardTarget;
        public CardOwner onwer;
        public CardPosition CardPos;
        public override void GainEffect(object register, EffectManager match)
        {
            string CardID;
            int PhotonViewID;
            CardBase Card = null;

            if (CardTarget is MonsterData monsterData)
            {
                /*
                * Raise Event for 2 player create same data for card
                */
                Card = PhotonNetwork.Instantiate("MonsterCard", Vector3.zero, Quaternion.identity).GetComponent<MonsterCard>(); //create a monster without data
                object[] datas = new object[] { Card.Id, Card.photonView.ViewID };
                CardID = Card.Id;
                PhotonViewID = Card.photonView.ViewID;
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                PhotonNetwork.RaiseEvent((byte)RaiseEvent.SET_DATA_CARD_EVENT, datas, raiseEventOptions, SendOptions.SendUnreliable);
            }
            else if (CardTarget is SpellData spellData)
            {
                /*
                * Raise Event for 2 player create same data for card
                */
                Card = PhotonNetwork.Instantiate("SpellCard", Vector3.zero, Quaternion.identity).GetComponent<SpellCard>(); //create a monster without data
                Card.gameObject.name = "Dao Bang";
                object[] datas = new object[] {Card.Id, Card.photonView.ViewID };
                CardID = Card.Id;
                PhotonViewID = Card.photonView.ViewID;
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                PhotonNetwork.RaiseEvent((byte)RaiseEvent.SET_DATA_CARD_EVENT, datas, raiseEventOptions, SendOptions.SendUnreliable);
            }
            else
            {
                Debug.Log("Not found type of card data");
            }

            if(CardPos == CardPosition.InTriggerSpellField)
            {
                if (Card != null && Card is SpellCard spellCard)
                {

                    MatchManager.instance.MoveCardInTriggerSpellEvent(new MoveCardInTriggerSpellArgs
                    {
                        sender = this,
                        card = spellCard,
                        triggerSpell = spellCard.CardPlayer.spellZone
                    });
                }
                else if (Card != null && Card is MonsterCard monsterCard) 
                {
                    //TODO
                }

            }
        }

        public override void RevokeEffect(object register, MatchManager match)
        {
            throw new NotImplementedException();
        }
    }
}
