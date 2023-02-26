using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class CardInInventory : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI atkText;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private Image avatarCard;
    [SerializeField] private TextMeshProUGUI amount;

    CardItem cardItem;

    int numberCard;

    private void Start()
    {
        this.RegisterListener(EventID.OnRemoveCardInDeck, (param) => ReturnCard((string)param));
    }

    public CardItem CardItem
    {
        get { return cardItem; }
        set 
        { 
            cardItem = value;
            numberCard = cardItem.amount;
            nameText.text = value.MonsterCardData.name;
            descriptionText.text = value.MonsterCardData.description;
            costText.text = value.MonsterCardData.cost.ToString();
            atkText.text = value.MonsterCardData.atk.ToString();
            hpText.text = value.MonsterCardData.hp.ToString();
            avatarCard.material = value.MonsterCardData.material;
            amount.text = "X" + numberCard;
        }
    }

    void ReturnCard(string cardID)
    {
        if (cardID.Equals(cardItem.MonsterCardData.id))
        {
            this.numberCard++;
            amount.text = "X" + this.numberCard;
        }
    }

    bool PutInDeck()
    {
        if (this.numberCard > 0)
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
        if (PutInDeck())
        {
            this.PostEvent(EventID.OnPutCardInDeck, this.cardItem.MonsterCardData.id);
        }
        else
        {
            /////Card in inventory user is 0
        }
    }

}
