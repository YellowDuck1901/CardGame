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

        public override void OnClickOnCard()
        {
            if (Card.Position == CardPosition.InHand)
            {
                if (Hand == null) Hand = gameObject.GetComponentInParent<Hand>();

                if (!isSelected)
                {
                    List<MonsterCard> listMonsterCard = Hand.getMonsterCardsInHand();
                    List<UIMonsterCard> listUIMonsterCard = listMonsterCard.Select(a => a.UI).ToList();

                    //have manay case in select card
                    UIMonsterCard target = listUIMonsterCard.SingleOrDefault(a => a.isSelected);

                    if (target != null)
                    {
                        UnSelectCard(target);
                        target.isSelected = false;
                    }

                    SelectCard();
                    isSelected = true;
                    isSelectedCard = true;
                }
                else
                {
                    UnSelectCard();
                    isSelected = false;
                    isSelectedCard = true;
                }
            }
            else if (Card.Position == CardPosition.InSummonField || Card.Position == CardPosition.InFightField)
            {
                Debug.Log("Select Card In Field");

                //check if in pharse atk or defense --> user can select card in summon field to move this in action file
                if (!isSelected)
                {
                    SelectCard();
                    isSelected = true;
                    isSelectedCard = true;
                }
                else
                {
                    UnSelectCard();
                    isSelected = false;
                    isSelectedCard = true;
                }
            }
        }
    }
}
