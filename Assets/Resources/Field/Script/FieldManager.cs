using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FieldManager : MonoBehaviour
{
    [Header("Red Player")]
    public ActionField.FieldType typeActionRed;
    public List <ActionField> actionFieldsRed;
    public List<SummonField> summonFieldsRed;

    [Space(20f)]
    [Header("Blue Player")]
    public ActionField.FieldType typeActionBlue;
    public List <ActionField> actionFieldsBlue;
    public List<SummonField> summonFieldsBlue;


    private void Start()
    {
        //when user set role blue or red side -- assign player to this 

        //foreach(SummonField field in summonFieldsBlue)
        //{
        //    field.hand = PlayerBlue.hand;
        //}

        //if (actionFieldsBlue[0].type != typeActionBlue)
        //{
        //    foreach (ActionField actionField in actionFieldsBlue)
        //    {
        //        actionField.type = typeActionBlue;
        //    }
        //}

        //foreach (SummonField field in summonFieldsRed)
        //{
        //    field.hand = PlayerRed.hand;
        //}

        //if (actionFieldsRed[0].type != typeActionRed)
        //{
        //    foreach (ActionField actionField in actionFieldsRed)
        //    {
        //        actionField.type = typeActionRed;
        //    }
        //}
       
    }


}
