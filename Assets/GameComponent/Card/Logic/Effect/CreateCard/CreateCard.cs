using Assets.GameComponent.Card.CardComponents.Script;
using Assets.GameComponent.Card.LogicCard;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static EventGameHandler;

namespace Assets.GameComponent.Card.Logic.Effect.CreateCard
{
    [SRName("Logic/Effect/CreateCard")]
    public class CreateCard : AbstractEffect
    {
        public ScriptableObject CardTarget;
        public CardOwner owner;
        public CardPosition CardPosition;
        public CardBase cardCreated { get; private set; }
        public override bool GainEffect(object register, EffectManager match)
        {
            string CardID;
            int PhotonViewID;
            CardBase Card = null;

            Debug.Log($"Run CreateCard in {MatchManager.instance.localPlayerSide}");
            if (CardTarget is MonsterData monsterData)
            {
                /*
                * Raise Event for 2 player create same data for card
                */
                Debug.Log(MatchManager.instance.debug("Create Monster Card Object"));
                Card = PhotonNetwork.Instantiate("MonsterCard", Vector3.zero, Quaternion.identity).GetComponent<MonsterCard>(); //create a monster without data
                object[] datas = new object[] { monsterData.Id, Card.photonView.ViewID };
                Card.gameObject.name = "Heating amidst Frosty";
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                PhotonNetwork.RaiseEvent((byte)RaiseEvent.SET_DATA_CARD_EVENT, datas, raiseEventOptions, SendOptions.SendUnreliable);
            }
            else if (CardTarget is SpellData spellData)
            {
                /*
                * Raise Event for 2 player create same data for card
                */
                Debug.Log(MatchManager.instance.debug("Create Spell Card Object"));
                Card = PhotonNetwork.Instantiate("SpellCard", Vector3.zero, Quaternion.identity).GetComponent<SpellCard>(); //create a monster without data
                Card.gameObject.name = "Dao Bang";
                object[] datas = new object[] { spellData.Id, Card.photonView.ViewID };

                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                PhotonNetwork.RaiseEvent((byte)RaiseEvent.SET_DATA_CARD_EVENT, datas, raiseEventOptions, SendOptions.SendUnreliable);
            }
            else
            {
                Debug.Log("Not found type of card data in create card");
                Debug.Log("Card Target Type: " + CardTarget.GetType().Name);
            }

            cardCreated = Card;

            if (Card != null)
            {
                return true;
            }
            return false;

            // init
            CardPlayer CardOwner = null;
            Debug.Log($"CARD OWNER is {owner}");
            switch (owner)
            {
                case global::CardOwner.You:
                    CardOwner = MatchManager.instance.LocalPlayer;
                    break;

                case global::CardOwner.Opponent:
                    CardOwner = MatchManager.instance.LocalPlayer == MatchManager.instance.redPlayer ? MatchManager.instance.bluePlayer : MatchManager.instance.redPlayer; ;
                    break;
            }
            Debug.Log(MatchManager.instance.debug("Card Owner", new { CardOwner.side }));

            if (CardPosition == CardPosition.InTriggerSpellField)
            {
                Debug.Log(MatchManager.instance.debug("In trigger spell", new
                {
                    Card
                }));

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
