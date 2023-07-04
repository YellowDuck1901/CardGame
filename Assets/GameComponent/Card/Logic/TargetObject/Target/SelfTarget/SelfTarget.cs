using Assets.GameComponent.Card.LogicCard;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assets.GameComponent.Card.Logic.TargetObject.Target.CardTarget.CardTarget;
using UnityEngine;

namespace Assets.GameComponent.Card.Logic.TargetObject.Target.SelfTarget
{
    [SRName("Target/Self")]
    public class SelfTarget : AbstractTarget
    {
        /*
         * self can be self card or its player
         */

        [Header("TYPE")]
        [SerializeReference]
        [SRLogicCard(typeof(TargetSelfType))]
        public TargetSelfType selfType = null;

        public abstract class TargetSelfType
        {
            [SRName("Self/Card")]
            public class TargetSelfCard : TargetSelfType { }
            [SRName("Self/Card Player")]
            public class TargetSelfPlayer : TargetSelfType { }

        }


    }
}
