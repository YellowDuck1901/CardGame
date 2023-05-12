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
    [SRName("Logic/TargetObject/Multi/AllMonsterCardInOpponentField")]
    public class AllMonsterCardInOpponentField : AbstractTargetObject
    {
        [SerializeReference]
        [SRLogicCard(typeof(AbstractEffect))]
        public List<AbstractEffect> Logic;
    }
}
