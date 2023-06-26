using Assets.GameComponent.Card.Logic.Effect;
using Assets.GameComponent.Card.Logic.TargetObject;
using Assets.GameComponent.Card.Logic.TargetObject.Select;
using Assets.GameComponent.Card.LogicCard;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.GameComponent.Card.Logic.Have
{
    [SRName("Logic/Have")]
    public class Have : AbstractTargetSelfObject
    {

       
        public int number;
        public compareType compare;
        public enum compareType
        {
            more,
            less,
            equal,
            moreEqual,
            lessEqual
        }

        [Header("Position")]
        [SerializeReference]
        [SRLogicCard(typeof(AbstractSelectTargetObject))]
        public AbstractSelectTargetObject SelectTargetObject = null;

    }
}
