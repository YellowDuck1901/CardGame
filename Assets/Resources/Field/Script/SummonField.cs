using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonField : MonoBehaviour
{
    [HideInInspector] MonsterCard monsterCard;

    public bool isFieldSelected;

    [HideInInspector] public Hand hand;

    private void OnMouseDown()
    {
        Debug.Log("Select Summon Field");

        CardTarget cardTarget = hand.getMonsterCardsTarget().Find(a => a.isSelected == true);
        if(cardTarget != null)
        {
            cardTarget.isSelected = false;
            hand.RemoveCardFormHand(cardTarget);
            hand.SortPostionRotationCardInHand();

            monsterCard = cardTarget.card;
            monsterCard.cardPoisition = CardPosition.InField;
            monsterCard.transform.parent = null;
            monsterCard.gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
            monsterCard.transform.parent = gameObject.transform;
            monsterCard.gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);

            cardTarget.outlineCard.SetActive(false);
        }
    }
    // Start is called before the first frame update

}
