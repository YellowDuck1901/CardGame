using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface CardData
{
    public string id { get; set; }
    public string name { get; set; }
    public string description { get; set; }
    public int cost { get; set; }

    public Material material { get; set; }



    //check condition play card

}
