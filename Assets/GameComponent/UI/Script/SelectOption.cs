using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class SelectOption : MonoBehaviour
{
    public GameObject prefabMC_UI;
    public GameObject prefabSPELL_UI;
    
    //3 chuoi string logic.

    //Svaior 2 logic: 1 default + 3 option logic
    //Savior 1 desciption string 
    //

    public void SetPanelOption(CardBase cardBase, List<string> Optionlogics)
    {
        GameObject prefab = null;

        //check is monster card or spell card
        if (cardBase.GetType() == typeof(MonsterCard))
        {
            prefab = prefabMC_UI;
        }
        else if (cardBase.GetType() == typeof(SpellCard)) //is Spell Card
        {
            prefab = prefabSPELL_UI;
        }
        else Debug.LogError("Parameter is not spell or monster");

        //with each logic Card Card with these logic
        foreach(string logic in Optionlogics)
        {
            
            GameObject card = GameObject.Instantiate(prefab);

            //set Data to show in UI
            CardInInventory cardInInventory = card.GetComponent<CardInInventory>();
            cardInInventory.SetDataCard(cardBase,logic);

            //set parent 
            card.transform.parent = transform;

            //is option can be choose
            isOptionAvaiable(cardInInventory, true);
        }
    }

    /// <summary>
    /// Active Panel if Card is not avaiable
    /// Panel will blurred card and prevent to seleted
    /// </summary>
    /// <param name="card"></param>
    /// <param name="avaiable"></param>
    public void isOptionAvaiable(CardInInventory card, bool avaiable)
    {
        if(!avaiable)
        {
            card.transform.Find("Panel").gameObject.SetActive(true);

            //Turn On Select
            card.isClickEnable = false;
        }
    }
}
