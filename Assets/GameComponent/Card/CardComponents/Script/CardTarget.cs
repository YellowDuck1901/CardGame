using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class CardTarget : MonoBehaviour
{
    //public bool isSelected;
    //public bool isEnter;
    //public bool  isSelectedCard;

    //[SerializeField] public GameObject outlineCard;

    //public Vector3 OriginPostion;
    //public Vector3 OriginRotation;

    //Hand hand;

    //public MonsterCard card;

    //[Header("Effect")]
    //[SerializeField] Vector3 offsetPostionEnter;

    //[SerializeField] Vector3 RotationEnter;

    //private void OnMouseEnter()
    //{
    //    if (card.cardPoisition == CardPosition.InHand)
    //    {
    //        if (hand == null) hand = gameObject.GetComponentInParent<Hand>();

    //        if (!isEnter)
    //        {
    //            EnterCard();
    //            isEnter = true;
    //        }
    //    }
    //}

    //private void OnMouseExit()
    //{
    //    if (card.cardPoisition == CardPosition.InHand)
    //    {
    //        if (isEnter)
    //        {
    //            UnEnterCard();
    //            isEnter = false;
    //        }
    //    }
    //}

    //private void OnMouseDown()
    //{
    //    OnClickOnCard();

    //}
    //void OnClickOnCard()
    //{
    //    if (card.cardPoisition == CardPosition.InHand)
    //    {
    //        if (hand == null) hand = gameObject.GetComponentInParent<Hand>();

    //        if (!isSelected)
    //        {
    //            List<MonsterCard> listMonsterCard = hand.getMonsterCardsInHand();
    //            List<CardTarget> listCardTarget = listMonsterCard.Select(a => a.cardTarget).ToList();

    //            //have manay case in select card
    //            CardTarget cardTarget = listCardTarget.SingleOrDefault(a => a.isSelected);

    //            if (cardTarget != null)
    //            {
    //                UnSelectCard(cardTarget);
    //                cardTarget.isSelected = false;
    //            }

    //            SelectCard();
    //            isSelected = true;
    //            isSelectedCard = true;
    //        }
    //        else
    //        {
    //            UnSelectCard();
    //            isSelected = false;
    //            isSelectedCard = true;
    //        }
    //    }
    //    else if (card.cardPoisition == CardPosition.InSummonField || card.cardPoisition == CardPosition.InFightField)
    //    {
    //        Debug.Log("Select Card In Field");

    //        //check if in pharse atk or defense --> user can select card in summon field to move this in action file
    //        if (!isSelected)
    //        {
    //            SelectCard();
    //            isSelected = true;
    //            isSelectedCard = true;
    //        }
    //        else
    //        {
    //            UnSelectCard();
    //            isSelected = false;
    //            isSelectedCard = true;
    //        }
    //    }
    //}
    //public void EnterCard()
    //{
    //    //turn on effect

    //    this.OriginPostion = card.gameObject.transform.localPosition;
    //    this.OriginRotation = card.gameObject.transform.localRotation.ToEulerAngles();

    //    this.gameObject.transform.localPosition = new Vector3(this.OriginPostion.x + offsetPostionEnter.x,
    //                                            this.OriginPostion.y + offsetPostionEnter.y,
    //                                            offsetPostionEnter.z);
    //    card.gameObject.transform.localRotation = Quaternion.EulerAngles(RotationEnter);

    //}

    //public void UnEnterCard()
    //{
    //    //turn off effect

    //    this.gameObject.transform.localPosition = this.OriginPostion;
    //    this.gameObject.transform.localRotation = Quaternion.EulerAngles(this.OriginRotation);
    //}

    //public void SelectCard()
    //{
    //    this.outlineCard.SetActive(true);
    //}

    //public void UnSelectCard()
    //{
    //    this.outlineCard.SetActive(false);
    //}

    //public void UnSelectCard(CardTarget card)
    //{
    //    card.outlineCard.SetActive(false);
    //}

}
