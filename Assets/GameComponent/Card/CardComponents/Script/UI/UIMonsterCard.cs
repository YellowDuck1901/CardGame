using Card;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Assets.GameComponent.Card.CardComponents.Script.UI
{
    public class UIMonsterCard : UICardBase
    {
        private TextMeshProUGUI _attack;
        private TextMeshProUGUI _hp;

        public TextMeshProUGUI Attack
        {
            get { return _attack; }
            set { _attack = value; }
        }

        public TextMeshProUGUI Hp
        {
            get { return _hp; }
            set { _hp = value; }
        }

        public override GameObject outlineCard { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override void OnClickOnCard()
        {
            //if (_card.cardPoisition == CardPosition.InHand)
            //{
            //    if (hand == null) hand = gameObject.GetComponentInParent<Hand>();

            //    if (!isSelected)
            //    {
            //        List<MonsterCard> listMonsterCard = hand.getMonsterCardsInHand();
            //        List<CardTarget> listCardTarget = listMonsterCard.Select(a => a.cardTarget).ToList();

            //        //have manay case in select card
            //        CardTarget cardTarget = listCardTarget.SingleOrDefault(a => a.isSelected);

            //        if (cardTarget != null)
            //        {
            //            UnSelectCard(cardTarget);
            //            cardTarget.isSelected = false;
            //        }

            //        SelectCard();
            //        isSelected = true;
            //        isSelectedCard = true;
            //    }
            //    else
            //    {
            //        UnSelectCard();
            //        isSelected = false;
            //        isSelectedCard = true;
            //    }
            //}
            //else if (card.cardPoisition == CardPosition.InSummonField || card.cardPoisition == CardPosition.InFightField)
            //{
            //    Debug.Log("Select Card In Field");

            //    //check if in pharse atk or defense --> user can select card in summon field to move this in action file
            //    if (!isSelected)
            //    {
            //        SelectCard();
            //        isSelected = true;
            //        isSelectedCard = true;
            //    }
            //    else
            //    {
            //        UnSelectCard();
            //        isSelected = false;
            //        isSelectedCard = true;
            //    }
            //}
        }
    }
}
