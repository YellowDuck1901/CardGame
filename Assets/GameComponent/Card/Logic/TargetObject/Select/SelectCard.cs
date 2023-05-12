using Assets.GameComponent.Card.LogicCard;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.GameComponent.Card.Logic.TargetObject
{
    [SRName("Logic/TargetObject/Select/SelectCard")]
    public class SelectCard : AbstractTargetObject
    {
        public List<SelectObject> Select;
    }

    [Serializable]
    public class SelectObject
    {
        public CardOwner owner;

        public CardPosition cardPosition;

        public CardType cardType;

        [SerializeReference]
        [SRLogicCard(typeof(AbstractEffect))]
        public List<AbstractEffect> Logic;
    }
}
