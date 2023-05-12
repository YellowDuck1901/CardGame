using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EventID
{
    None = 0,
    OnDragCardToPackDeck = 1,
    OnPutCardInDeck = 2,
    OnRemoveCardInDeck = 3,
    OnChangeDeckName = 4,
    OnChangeNumberCardInDeck = 5,
    OnMoveCardToFightZone = 7,
    OnMoveCardToSummonZone = 8,
    OnStartTurn = 9
    ////Match 
    //OnBeginMatch = 1,
    //OnMiddleMatch = 2,
    //OnEndMatch = 3,

    ////Round
    //OnBeginRound = 4,
    //OnMiddleRound = 5,
    //OnEndRound = 6,

}
