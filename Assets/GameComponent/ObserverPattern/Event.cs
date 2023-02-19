using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EventID
{
    None = 0,
    //Match 
    OnBeginMatch = 1,
    OnMiddleMatch = 2,
    OnEndMatch = 3,

    //Round
    OnBeginRound = 4,
    OnMiddleRound = 5,
    OnEndRound = 6,
    
}
