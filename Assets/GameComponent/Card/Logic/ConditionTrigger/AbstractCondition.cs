using Assets.GameComponent.Card.Logic;
using Assets.GameComponent.Card.Logic.TargetObject;
using Assets.GameComponent.Card.LogicCard.ListLogic.PlayerAction;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.GameComponent.Card.LogicCard
{
    [Serializable]
    public abstract class AbstractCondition : AbstractData
    {
        [SerializeReference]
        [SRLogicCard(typeof(AbstractTargetObject))]
        public List<AbstractData> Target;

    }
}
