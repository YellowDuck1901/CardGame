
using Assets.GameComponent.Card.Logic.Effect;
using Assets.GameComponent.Card.LogicCard;
using Photon.Realtime;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using static EnumDefine;

[System.Serializable]
[CreateAssetMenu(fileName = "MC", menuName = "Scriptable Objects/MonsterCard", order = 1)]
public class MonsterData : ScriptableObject, CardData, IEffectAttributes
{
    [field: SerializeField]
    public string id { get; set; } = "null";

    [field: SerializeField]
    public string name { get; set; }
    [field: SerializeField]
    public string description { get; set; }

    [field: SerializeField]
    public int cost { get; set; }
    [field: SerializeField]
    public bool IsCharming { get; set; }
    public Material material { get; set; }

    public int hp, atk;

    public static int idCounter;

    public Rarity rarityCard;

    public RegionCard regionCard;

    public bool isTreating;

    [SerializeReference]
    [SRLogicCard(typeof(AbstractCondition))]
    public AbstractCondition[] CardEffect;
}
