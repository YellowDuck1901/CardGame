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
        public override void GainEffect(object register, EffectManager match)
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

            // init
            CardPlayer CardOwner = null;
            Debug.Log($"CARD OWNER is {owner}");
            switch (owner)
            {
                case global::CardOwner.You:
                    CardOwner = MatchManager.instance.localPlayer;
                    break;

                case global::CardOwner.Opponent:
                    CardOwner = MatchManager.instance.localPlayer == MatchManager.instance.redPlayer ? MatchManager.instance.bluePlayer : MatchManager.instance.redPlayer; ;
                    break;
            }

            if (CardPosition == CardPosition.InTriggerSpellField)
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
            else if (CardPosition == CardPosition.InSummonField)
            {
                if (Card != null)
                {
                    Debug.Log("CREATE CARD ~ CHECK POSITION");
                    SummonZone zone = CardOwner.summonZones.FirstOrDefault(zone => !zone.isFilled());
                    if (zone != null)
                    {
                        Debug.Log("zones empty: " + zone.photonView.ViewID);
                        Card.Cost = 0;
                        MatchManager.instance.SummonCardEvent(new SummonArgs { 
                            card = Card as MonsterCard,
                            summonZone = zone,
                            cardPosition = CardPosition.InDeck
                        });
                        //MatchManager.instance.ExecuteSummonCardAction(zone, Card as MonsterCard);
                    }
                    else
                    {
                        Debug.Log("destroy object ~ not enough zone: " + Card.Name);
                        GameObject.Destroy(Card.gameObject);
                    }
                }else
                {
                    Debug.Log("Card is NULL");
                }
                //yield return StartCoroutine(EffectManager.Instance.OnBeforeSummon(monsterCardInHand, () =>
                //    {
                //        print(this.debug($"Summon {monsterCardInHand.ToString()}"));
                //        this.PostEvent(EventID.OnSummonMonster,
                //               new SummonArgs
                //               {
                //                   card = monsterCardInHand,
                //                   summonZone = this
                //               }
                //               );
                //    }));
            }
            EffectManager.Instance.createCardStatus = EffectManager.CreateCardStatus.Success;
        }

        public override void RevokeEffect(object register, MatchManager match)
        {
            throw new NotImplementedException();
        }
    }
}
