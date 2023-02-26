using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardInDeckPack : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Image avatarCard;
    [SerializeField] private TextMeshProUGUI amount;


    CardItem cardItem;

    int numberCard;

    public CardItem CardItem
    {
        get { return cardItem; }
        set
        {
            cardItem = value;
            nameText.text = cardItem.MonsterCardData.name;
            costText.text = cardItem.MonsterCardData.cost.ToString();
            avatarCard.material = cardItem.MonsterCardData.material;
            amount.text = cardItem.amount.ToString();
        }
    }

    public bool RemoveCardInDeck()
    {
        if (cardItem.amount > 0)
        {
            this.numberCard--;
            amount.text = "X" + this.numberCard;
            return true;
        }
        else return false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        print("Click");
        if(RemoveCardInDeck())
        {
            this.PostEvent(EventID.OnRemoveCardInDeck, this.cardItem.MonsterCardData.id);
        }
    }
}
