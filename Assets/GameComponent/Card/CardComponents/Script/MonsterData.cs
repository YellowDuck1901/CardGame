
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static MatchManager.SelectManager;

[System.Serializable]
[CreateAssetMenu(fileName = "MC", menuName = "Scriptable Objects/MonsterCard", order = 1)]
public class MonsterData : ScriptableObject, CardData
{
    [field: SerializeField]
    public string id { get; set; } = "null";

    [field: SerializeField]
    public string name { get; set; }
    [field: SerializeField]
    public string description { get; set; }

    [field: SerializeField]
    public int cost { get; set; }

    public int hp, atk;

    public Material material;

    public static int idCounter;


    [SerializeField]
    private LogicCard[] Logic;

}

public enum ConditionType
{
    Mana,
    SelectOrtherTarget
}

[System.Serializable]
public class LogicCard
{
    [SerializeField]
    public Condition[] conditions;

    //[SerializeField]
    //private Condition[] Condition;
    //[SerializeField]
    //private Result[] Result;

}

[System.Serializable]
[CreateAssetMenu(fileName = "ab", menuName = "Scriptable Objects/ABC", order = 2)]
public class Condition: ScriptableObject
{
    [SerializeField]
    public ConditionType type;
};

//[System.Serializable]
//[CreateAssetMenu(menuName = "Condition")]
//public class Condition:ScriptableObject
//{

//    [SerializeField]
//    public ConditionType type;

//    [SerializeField]
//    public int Mana;
//}

//[System.Serializable]
//public class Result
//{
//    public enum ResultType
//    {
//        Summon
//    }

//    [SerializeField]
//    ResultType type;

//    [SerializeField]
//    private bool summon;
//}


//[CustomEditor(typeof(Condition))]
//public class ConditionEditor : Editor
//{
//    SerializedProperty summon;
//    SerializedProperty type;


//    private bool attributeGroup = true;
//    private void OnEnable()
//    {
//        summon = serializedObject.FindProperty("summon");
//        type = serializedObject.FindProperty("type");
//    }

//    public override void OnInspectorGUI()
//    {

//        //Object in inspector
//        Condition condition = (Condition)target;

//        serializedObject.Update();

//        EditorGUILayout.PropertyField(summon);
//        EditorGUILayout.PropertyField(type);


//        attributeGroup = EditorGUILayout.BeginFoldoutHeaderGroup(attributeGroup, "Attribute Group");

//        if (attributeGroup)
//        {
//            EditorGUILayout.PropertyField(summon);
//            EditorGUILayout.PropertyField(type);

//            switch (condition.type)
//            {
//                case Condition.ConditionType.Mana:
//                    break;
//                case Condition.ConditionType.SelectOrtherTarget:
//                    break;
//            }
//        }
//        EditorGUILayout.EndFoldoutHeaderGroup();


//        serializedObject.ApplyModifiedProperties();
//    }
//}
