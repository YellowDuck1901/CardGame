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
        private MonsterCard MonsterCard
        {
            get { return (MonsterCard)Card; }
            set { Card = value; }
        }
        private void Awake()
        {
            GameObject canvas = transform.Find("Canvas_Text").gameObject;
            this.Name = canvas.transform.Find(nameof(Name)).GetComponent<TextMeshProUGUI>();
            this.Description = canvas.transform.Find(nameof(Description)).GetComponent<TextMeshProUGUI>();
            this.Cost = canvas.transform.Find(nameof(Cost)).GetComponent<TextMeshProUGUI>();
            this.Attack = canvas.transform.Find(nameof(Attack)).GetComponent<TextMeshProUGUI>();
            this.Hp = canvas.transform.Find(nameof(Hp)).GetComponent<TextMeshProUGUI>();
            this.Avatar = transform.Find(nameof(Avatar)).GetComponent<MeshRenderer>();
            MonsterCard = gameObject.GetComponent<MonsterCard>();
            ///Event regis
            MonsterCard.onNameChange += updateName;
            MonsterCard.onDescriptionChange += updateDescription;
            MonsterCard.onCostChange += updateCost;
            MonsterCard.onSelectChange += SelectCardChange;
            // onPosition ?
            MonsterCard.onAvartarChange += updateAvatar;
            MonsterCard.onAttackChange += updateAttack;
            MonsterCard.onHpChange += updateHp;
            //MonsterCard.onSummon += summon;
            MonsterCard.onMoveToFightZone += MoveToFightZone;
            MonsterCard.onMoveToSummonZone += MoveToSummonZone;
            MonsterCard.onMoveToGraveyard += MoveToGraveyard;
            MonsterCard.onFocusChange += FocusCard;
        }

        private void FocusCard(bool value)
        {
            this.isForcus = value;
            print(value ? "Focus on card" : "unforcus card");
            if (value)
            {
                var UIMonsterCards = GameObject.FindObjectsOfType(typeof(UIMonsterCard)).Select(card => (UIMonsterCard)card);
                print($"Current number Monster card: {UIMonsterCards.Count()}");
                var cardOnFocus = UIMonsterCards.FirstOrDefault(ui => ui.isForcus == true && ui != this);
                print(cardOnFocus != null ? "have focused" : "not have forcus ");
                if (cardOnFocus != null) cardOnFocus.isForcus = cardOnFocus.MonsterCard.IsFocus = false;
                this.FocusCard();
                return;
            }
            this.UnFocusCard();
        }

        private void SelectCardChange(bool value) => _ = value ? SelectCard() : UnSelectCard()/*OnClickOnCard()*/;

        private void MoveToGraveyard()
        {
            this.isSelected = false;

            //change card from hand to summon zone 
            MonsterCard.Position = CardPosition.InGraveyard;
            MonsterCard.RemoveCardFormParentPresent();
            MonsterCard.MoveCardIntoNewParent(MonsterCard.CardPlayer.graveyard.transform);
            this.outlineCard.SetActive(false);
        }

        private void MoveToSummonZone(FightZone fightZone, SummonZone summonZone)
        {
            isSelected = false;

            //change card from hand to summon zone 
            MonsterCard.Position = CardPosition.InSummonField;
            MonsterCard.RemoveCardFormParentPresent();
            MonsterCard.MoveCardIntoNewParent(summonZone.transform);
            this.outlineCard.SetActive(false);

            fightZone.monsterCard = null;
            print("UIMonsterCard>>MoveToSummonZone");
            summonZone.monsterCard = MonsterCard;

            this.PostEvent(EventID.OnMoveCardToSummonZone, MatchManager.instance.localPlayerSide);
        }

        private void summon(SummonZone summonField)
        {
            //this.isSelected = MonsterCard.IsSelected;

            ////change card from hand to summon zone 
            //MonsterCard.cardPlayer.hand.RemoveCardFormHand(MonsterCard);
            //MonsterCard.cardPlayer.hand.SortPostionRotationCardInHand();
            //MonsterCard.Position = CardPosition.InSummonField;

            //MonsterCard.RemoveCardFormParentPresent();
            //MonsterCard.MoveCardIntoNewParent(summonField.transform);

            //this.outlineCard.SetActive(false);

            //summonField.monsterCard = MonsterCard;


            ////reset skip turn
            //MatchManager.instance.ResetSkipTurn();
        }

        public void MoveToFightZone(FightZone fightZone)
        {
            this.isSelected = false;

            //change card from hand to summon zone 
            MonsterCard.Position = CardPosition.InFightField;
            MonsterCard.RemoveCardFormParentPresent();
            MonsterCard.MoveCardIntoNewParent(fightZone.transform);
            this.outlineCard.SetActive(false);
        }

        //public UIMonsterCard Init(MonsterCard card)
        //{
        //    print("Start Init UI");
        //    print($"init: {card.ToString()}");


        //    this.Name.text = card.Name;
        //    this.Description.text = card.Description;
        //    this.Cost.text = card.Cost.ToString();
        //    this.Attack.text = card.Attack.ToString();
        //    this.Hp.text = card.Hp.ToString();
        //    this.Avatar.material = card.BaseMonsterData.material;
        //    this.Card = card;
        //    print("End Init UI");

        //    return this;
        //}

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
            //    print("OnClickOnCard");
            //    if (Card.Position == CardPosition.InHand)
            //    {
            //        print("Card On hand");

            //        if (Hand == null) Hand = gameObject.GetComponentInParent<Hand>();
            //        print(MonsterCard.IsSelected ? $"this {MonsterCard.Name} have been selected" : $"this {MonsterCard.Name} dosen't have been selected");
            //        if (!MonsterCard.IsSelected)//sai
            //        {
            //            print("Card doesn't select yet");
            //            var listMonsterCard = Hand.getMonsterCardsInHand(); //get all monster card in hand
            //            //var listUIMonsterCard = listMonsterCard.Select(a => (a.UI)).ToList();//Get UI list

            //            var cardSelected = listMonsterCard.SingleOrDefault(a => a.IsSelected == true && a != MonsterCard);//TODO: select card selected-- this true on select 0ne //get card selected

            //            if (cardSelected != null) //remove select
            //            {
            //                cardSelected.IsSelected = false;
            //                print($"Card {cardSelected.Name} be unselect");
            //            }

            //            this.SelectCard();
            //        }
            //        else
            //        {
            //            this.UnSelectCard();
            //            print($"Card {MonsterCard.Name} have been unselected");
            //        }
            //    }
            //    else if (Card.Position == CardPosition.InSummonField || Card.Position == CardPosition.InFightField)
            //    {
            //        Debug.Log("Select Card In Field");

            //        //check if in pharse atk or defense --> user can select card in summon field to move this in action file
            //        if (!isSelected)
            //        {
            //            SelectCard();
            //        }
            //        else
            //        {
            //            UnSelectCard();
            //        }
            //    }
        }
    }
}
