using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;

public class Hand : MonoBehaviourPun
{
    private int MaxholdNumber;

    [SerializeField]
    private List<MonsterCard> monsterCardsInHand;

    [SerializeField]
    private List<CardTarget> monsterCardsTarget;

    [SerializeField]
    private Deck deck;

    [SerializeField]
    public Vector3 distanceBetweenCard;

    [SerializeField]
    public Vector3 rotationBetweenCard;

    [SerializeField]
    public Vector3 scaleBetweenCard;

    [Header("Camera")]
    [SerializeField] PlayerCamera camera;

    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Mouse0))
        //{
        //    if (photonView.IsMine)
        //    {
        //        testRaiseEvent();
        //    }
        //}
    }
    public void clickLeftMouse()
    {
        if (CameraSwitcher.IsActiveCamera(camera.lookCardCamera))
        {
            //Check Select status card in hand
            CardTarget cardTarget = monsterCardsTarget.Find(a => a.isSelected == true);
            if (cardTarget != null)
            {
                if (!cardTarget.isSelectedCard)
                {
                    cardTarget.UnSelectCard();
                    cardTarget.isSelected = false;
                }
                else
                {
                    cardTarget.isSelectedCard = false;
                }
            }
        }
        else if (CameraSwitcher.IsActiveCamera(camera.lookFieldCamera))
        {
            //click summon
        }
    }

    #region Raise Event
    private void OnEnable()
    {
        PhotonNetwork.NetworkingClient.EventReceived += NetworkingClient_EventReceived;
    }

    private void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= NetworkingClient_EventReceived;
    }

    private void NetworkingClient_EventReceived(EventData obj)
    {
        if (obj.Code == RaiseEvent.DRAW_CARD_EVENT)
        {
            print(MatchManager.localPlayerSide + "Event Received");

            object[] datas = (object[])obj.CustomData;
            int amount = (int)datas[0];
            int photonViewID = (int)datas[1];
            CardPlayer player = this.gameObject.GetComponentInParent<CardPlayer>();
            if (photonViewID.Equals(player.photonView.ViewID))
            {
                for (int i = 0; i < amount; i++)
                {
                    DrawCard();
                }
            }
        }
    }
    #endregion

    #region Card
    void DrawCard()
    {
        Debug.Log(MatchManager.localPlayerSide+ " Draw");
        int indexTopCardDeck = deck.monsterCards.Count - 1;

        if(indexTopCardDeck >= 0)
        {
            MonsterCard monsterCard = deck.monsterCards[indexTopCardDeck];

            monsterCardsInHand.Add(monsterCard);

            monsterCard.cardPoisition = CardPosition.InHand;

            monsterCardsTarget.Add(monsterCard.gameObject.GetComponent<CardTarget>());

            //set parent = hand
            deck.monsterCards[indexTopCardDeck].gameObject.transform.parent = this.gameObject.transform;

            deck.monsterCards.RemoveAt(indexTopCardDeck);

            #region Postion & Rotation

            if(monsterCardsInHand.Count > 0)
            {
                ScaleCardInHand();
                SortPostionRotationCardInHand();
            }
            //rotation 
            #endregion
        }
    }

    public void SortPostionRotationCardInHand()
    {
        int numberCardInHand = monsterCardsInHand.Count;

        if (numberCardInHand > 1)
        {
            //so card chan
            if (numberCardInHand % 2 == 0)
            {
                //case card chan co 2 card center
                int centerElement1 = numberCardInHand / 2;
                int centerElement2 = centerElement1 + 1;

                int indexE1 = centerElement1 - 1;
                int indexE2 = centerElement2 - 1;

                //set center postion card
                monsterCardsInHand[indexE1].gameObject.transform.localPosition = new Vector3(-distanceBetweenCard.x / 2, 0f, 0f);
                monsterCardsInHand[indexE2].gameObject.transform.localPosition = new Vector3(distanceBetweenCard.x / 2, 0f, 0f);

                //set roation center card
                monsterCardsInHand[indexE1].gameObject.transform.localRotation = Quaternion.EulerRotation(rotationBetweenCard.x, -rotationBetweenCard.y / 2, -rotationBetweenCard.z / 2);
                monsterCardsInHand[indexE2].gameObject.transform.localRotation = Quaternion.EulerRotation(rotationBetweenCard.x, rotationBetweenCard.y / 2, rotationBetweenCard.z / 2);

                //set left side postion of cards
                for (int i = indexE1 - 1; i >= 0; i--)
                {
                    Vector3 previousCardPosition = monsterCardsInHand[i + 1].gameObject.transform.localPosition;
                    monsterCardsInHand[i].gameObject.transform.localPosition = new Vector3(previousCardPosition.x - distanceBetweenCard.x, previousCardPosition.y - distanceBetweenCard.y, previousCardPosition.z + distanceBetweenCard.z);

                    Quaternion previousCardRoatation = monsterCardsInHand[i + 1].gameObject.transform.localRotation;
                    monsterCardsInHand[i].gameObject.transform.localRotation = Quaternion.EulerRotation(previousCardRoatation.x - rotationBetweenCard.x, previousCardRoatation.y - rotationBetweenCard.y, previousCardRoatation.z - rotationBetweenCard.z);
                }

                //set right side postion of cards
                for (int i = indexE2 + 1; i <= numberCardInHand - 1; i++)
                {
                    Vector3 behideCardPosition = monsterCardsInHand[i - 1].gameObject.transform.localPosition;
                    monsterCardsInHand[i].gameObject.transform.localPosition = new Vector3(behideCardPosition.x + distanceBetweenCard.x, behideCardPosition.y + distanceBetweenCard.y, behideCardPosition.z + distanceBetweenCard.z);

                    Quaternion previousCardRoatation = monsterCardsInHand[i - 1].gameObject.transform.localRotation;
                    monsterCardsInHand[i].gameObject.transform.localRotation = Quaternion.EulerRotation(previousCardRoatation.x + rotationBetweenCard.x, previousCardRoatation.y + rotationBetweenCard.y, previousCardRoatation.z + rotationBetweenCard.z);
                }
            }
            else //so card le
            {
                int centerElement = (int)((numberCardInHand / 2) + 1);


                int indexCenterElement = centerElement - 1;

                //set center postion card
                monsterCardsInHand[indexCenterElement].gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);

                //set roation center card
                monsterCardsInHand[indexCenterElement].gameObject.transform.localRotation = Quaternion.identity;

                //set left side postion of cards
                for (int i = indexCenterElement - 1; i >= 0; i--)
                {
                    Vector3 previousCardPosition = monsterCardsInHand[i + 1].gameObject.transform.localPosition;
                    monsterCardsInHand[i].gameObject.transform.localPosition = new Vector3(previousCardPosition.x - distanceBetweenCard.x, previousCardPosition.y - distanceBetweenCard.y, previousCardPosition.z + distanceBetweenCard.z);

                    Quaternion previousCardRoatation = monsterCardsInHand[i + 1].gameObject.transform.localRotation;
                    monsterCardsInHand[i].gameObject.transform.localRotation = Quaternion.EulerRotation(previousCardRoatation.x - rotationBetweenCard.x, previousCardRoatation.y - rotationBetweenCard.y, previousCardRoatation.z - rotationBetweenCard.z);
                }

                //set right side postion of cards
                for (int i = indexCenterElement + 1; i <= numberCardInHand - 1; i++)
                {
                    Vector3 behideCardPosition = monsterCardsInHand[i - 1].gameObject.transform.localPosition;
                    monsterCardsInHand[i].gameObject.transform.localPosition = new Vector3(behideCardPosition.x + distanceBetweenCard.x, behideCardPosition.y + distanceBetweenCard.y, behideCardPosition.z + distanceBetweenCard.z);

                    Quaternion previousCardRoatation = monsterCardsInHand[i - 1].gameObject.transform.localRotation;
                    monsterCardsInHand[i].gameObject.transform.localRotation = Quaternion.EulerRotation(previousCardRoatation.x + rotationBetweenCard.x, previousCardRoatation.y + rotationBetweenCard.y, previousCardRoatation.z + rotationBetweenCard.z);
                }
            }
        }
        else
        {
            monsterCardsInHand[numberCardInHand - 1].gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
            monsterCardsInHand[numberCardInHand - 1].gameObject.transform.localRotation = Quaternion.identity;
        }

        //sort Y hand card
        monsterCardsInHand[0].gameObject.transform.localPosition = new Vector3(monsterCardsInHand[0].gameObject.transform.localPosition.x, distanceBetweenCard.y, monsterCardsInHand[0].gameObject.transform.localPosition.z);
        for (int i = 1; i <= numberCardInHand - 1; i++)
        {
            Vector3 previousCardPosition = monsterCardsInHand[i - 1].gameObject.transform.localPosition;
            monsterCardsInHand[i].gameObject.transform.localPosition = new Vector3(monsterCardsInHand[i].gameObject.transform.localPosition.x, previousCardPosition.y + distanceBetweenCard.y, monsterCardsInHand[i].gameObject.transform.localPosition.z);

            //Quaternion previousCardRoatation = monsterCardsInHand[i - 1].gameObject.transform.localRotation;
            //monsterCardsInHand[i].gameObject.transform.localRotation = Quaternion.EulerRotation(previousCardRoatation.x + rotationBetweenCard.x, previousCardRoatation.y + rotationBetweenCard.y, previousCardRoatation.z + rotationBetweenCard.z);

        }

    }

    private void ScaleCardInHand()
    {
        for (int i = 0; i <= monsterCardsInHand.Count - 1; i++)
        {
            monsterCardsInHand[i].transform.localScale = scaleBetweenCard;
        }
    }

    public void RemoveCardFormHand(CardTarget cardTarget)
    {
        monsterCardsInHand.Remove(cardTarget.card);
        monsterCardsTarget.Remove(cardTarget);
    }
    #endregion

    #region GET SET
    public List<MonsterCard> getMonsterCardsInHand()
    {
        return monsterCardsInHand;
    }

    public List<CardTarget> getMonsterCardsTarget()
    {
        return monsterCardsTarget;
    }

    #endregion
}
