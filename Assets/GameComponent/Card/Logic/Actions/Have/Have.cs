using Assets.GameComponent.Card.Logic.Effect;
using Assets.GameComponent.Card.Logic.TargetObject;
using Assets.GameComponent.Card.Logic.TargetObject.Select;
using Assets.GameComponent.Card.Logic.TargetObject.Target;
using Assets.GameComponent.Card.LogicCard;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
//using static Assets.GameComponent.Card.Logic.Have.Have.AbstractHaveTargetData.HavePlayerTarget;
//using static Assets.GameComponent.Card.Logic.TargetObject.Select.SelectTargetPlayer;

namespace Assets.GameComponent.Card.Logic.Have
{
    [SRName("Logic/Have")]
    public class Have : AbstractAction
    {
        public GameCircle circle;

        public enum GameCircle
        {
            Match, Round
        }

        [Header("Target")]
        [SerializeReference]
        [SRLogicCard(typeof(AbstractTarget))]
        public AbstractTarget target = null;

        [Header("Action")]
        [SerializeReference]
        [SRLogicCard(typeof(AbstractAction))]
        public List<AbstractAction> Actions = null;

        //[Serializable]
        //public abstract class AbstractHaveTargetData
        //{
        //    /*
        //     * Player:
        //     * HavePlayerTarget
        //     * * Value
        //     * * * HP
        //     * Card:
        //     * * HaveCardTarget
        //     * * * Owner
        //     * * * Position
        //     * * * CardType
        //     * * Attribute
        //     * * Value
        //     * * * HP
        //     * * * ATTACK
        //     */

        //    [SRName("Target/Player")]
        //    public class HavePlayerTarget : AbstractHaveTargetData
        //    {
        //        public PlayerTarget playerTarget;
        //        [SerializeReference]
        //        [SRLogicCard(typeof(AbstractHavePlayerTargetData))]
        //        public AbstractHavePlayerTargetData data = null;

        //        [Serializable]
        //        public abstract class AbstractHavePlayerTargetData
        //        {
        //            [SRName("Values")]
        //            public class HavePlayerTargetValue : AbstractHavePlayerTargetData
        //            {
        //                [SerializeReference]
        //                [SRLogicCard(typeof(HavePlayerTargetValueData))]
        //                public HavePlayerTargetValueData value = null;

        //                [Serializable]
        //                public abstract class HavePlayerTargetValueData
        //                {
        //                    [SRName("HP")]
        //                    public class HavePlayerTargetValueHP : HavePlayerTargetValueData
        //                    {
        //                    }
        //                }
        //            }
        //        }

        //    }

        //    [SRName("Target/Card")]
        //    public class HaveCardTarget : AbstractHaveTargetData
        //    {
        //        public CardOwner owner;
        //        public CardPosition position;
        //        public CardType type;

        //        [SerializeReference]
        //        [SRLogicCard(typeof(AbstractHaveCardTargetData))]
        //        public AbstractHaveCardTargetData data = null;

        //        [Serializable]
        //        public abstract class AbstractHaveCardTargetData
        //        {
        //            [SRName("Values")]
        //            public class HaveCardTargetValue : AbstractHaveCardTargetData
        //            {
        //                [SerializeReference]
        //                [SRLogicCard(typeof(HaveCardTargetValueData))]
        //                public HaveCardTargetValueData value = null;

        //                [Serializable]
        //                public abstract class HaveCardTargetValueData
        //                {
        //                    [SRName("HP")] public class HaveCardTargetValueHP : HaveCardTargetValueData { }
        //                    [SRName("ATTACK")] public class HaveCardTargetValueATTACK : HaveCardTargetValueData { }

        //                }
        //            }

        //            [SRName("Attribute")]
        //            public class HaveCardTargetAttribute : AbstractHaveCardTargetData, IEffectAttributes
        //            {
        //                public bool _IsCharming;
        //                public bool IsCharming { get { return _IsCharming; } set { _IsCharming = value; } }

        //                public bool _IsTreating;
        //                public bool IsTreating { get { return _IsTreating; } set { _IsTreating = value; } }

        //                public bool _IsDominating;
        //                public bool IsDominating { get { return _IsDominating; } set { _IsDominating = value; } }

        //                public bool _IsBlockAttack;
        //                public bool IsBlockAttack { get { return _IsBlockAttack; } set { _IsBlockAttack = value; } }

        //                public bool _IsBlockDefend;
        //                public bool IsBlockDefend { get { return _IsBlockDefend; } set { _IsBlockDefend = value; } }
        //            }


        //        }



        //    }

        //}

    }
}
