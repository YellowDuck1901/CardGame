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
    public class UIMonsterCard : UICardBase<MonsterCard>
    {
        private TextMeshProUGUI _attack;
        private TextMeshProUGUI _hp;
        public UIMonsterCard Init(MonsterCard card)
        {
            print("Start Init UI");
            print($"init: {card.ToString()}");
            GameObject canvas = transform.Find("Canvas_Text").gameObject;
            this.Name = canvas.transform.Find(nameof(Name)).GetComponent<TextMeshProUGUI>();
            this.Description = canvas.transform.Find(nameof(Description)).GetComponent<TextMeshProUGUI>();
            this.Cost = canvas.transform.Find(nameof(Cost)).GetComponent<TextMeshProUGUI>();
            this.Attack = canvas.transform.Find(nameof(Attack)).GetComponent<TextMeshProUGUI>();
            this.Hp = canvas.transform.Find(nameof(Hp)).GetComponent<TextMeshProUGUI>();
            this.Avatar = transform.Find(nameof(Avatar)).GetComponent<MeshRenderer>();

            this.Name.text = card.Name;
            this.Description.text = card.Description;
            this.Cost.text = card.Cost.ToString();
            this.Attack.text = card.Attack.ToString();
            this.Hp.text = card.Hp.ToString();
            this.Avatar.material = card.MonsterData.material;
            this.Card = card;
            print("End Init UI");

            return this;
        }

        public void updateAttack(int Attack) => this.Attack.text = Attack.ToString();
        public void updateHp(int Hp) => this.Hp.text = Hp.ToString();
        public override void updateName(string Name) => this.Name.text = Name;
        public override void updateDescription(string Description) => this.Description.text = Description;
        public override void updateCost(int Cost) => this.Cost.text = Cost.ToString();
        public override void updateAvatar(Material Avatar) => this.Avatar.material = Avatar;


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
                    var listMonsterCard = Hand.getMonsterCardsInHand(); //get all monster card in hand
                    var listUIMonsterCard = listMonsterCard.Select(a => (a.UI)).ToList();//Get UI list

                    var cardSelected = listUIMonsterCard.SingleOrDefault(a => a.isSelected);//get card selected

                    if (cardSelected != null) //remove select
                    {
                        cardSelected.UnSelectCard();
                        cardSelected.isSelected = false;
                    }

                    this.SelectCard();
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
