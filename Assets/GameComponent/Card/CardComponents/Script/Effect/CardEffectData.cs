using Assets.GameComponent.Card.LogicCard;
using Photon.Pun.Demo.Cockpit;
using SerializeReferenceEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
[Serializable]
public abstract class CardEffectData
{
    public enum TypeNode
    {
        condition,
        action
    }
    [SerializeReference]
    [SRLogicCard(typeof(CardEffectData))]
    public CardEffectData[] action;
    public TypeNode type;
}
[SRName("Add Condition")]
[Serializable]
public abstract class CardEffectCondition : CardEffectData
{

}
[SRName("Add Action")]
[Serializable]
public abstract class CardEffectAction : CardEffectData
{

}