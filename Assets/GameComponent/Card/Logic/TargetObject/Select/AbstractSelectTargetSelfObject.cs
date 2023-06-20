using Assets.GameComponent.Card.LogicCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.GameComponent.Card.Logic.TargetObject.Select
{
    [Serializable]
    public class AbstractSelectTargetSelfObject : AbstractData
    {
        public AbstractSelectTargetSelfObject()
        {
        }

        [SerializeReference]
        [SRLogicCard(typeof(AbstractEffect))]
        public List<AbstractEffect> Effect = null;
    }
}
