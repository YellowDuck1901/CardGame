using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.GameComponent.Card.LogicCard.ListLogic.PlayerAction
{
    [SRName("Logic/PlayerAction/Select")]
    public class SelectCard : AbstractAction
    {

        public CardOwner owner;

        public CardPosition cardPosition;

        public CardType cardType;

        //[Space(10)]
        //[SerializeReference]
        //[SRLogicCard(typeof(AbstractEffect))]
        //public List<AbstractEffect> Logic;

        [SerializeReference]
        [SRLogicCard(typeof(AbstractEffect))]
        public List<AbstractEffect> Logic;
    }
}
