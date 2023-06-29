using Assets.GameComponent.Card.Logic.Effect.Store;
using Assets.GameComponent.Card.Logic.TargetObject.Select;
using Assets.GameComponent.Card.LogicCard;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor.Rendering;
using UnityEngine;
using static Assets.GameComponent.Card.Logic.Effect.Gain.Gain.GainData;
using static Assets.GameComponent.Card.Logic.Effect.Gain.Gain.GainData.GainMonsterStats.GainMonsterStatsData;
using static UnityEngine.Rendering.DebugUI;

namespace Assets.GameComponent.Card.Logic.Effect.Gain
{
    [SRName("Logic/Effect/Gain")]
    public class Gain : AbstractEffect
    {

        [SerializeReference]
        [SRLogicCard(typeof(GainData))]
        public GainData _Gain = null;

        [Serializable]
        public abstract class GainData : AbstractData
        {
            [SRName("Gain/Attribute")]
            public class GainMonsterAttribute : GainData, IEffectAttributes
            {
                public bool _IsCharming;
                public bool IsCharming { get; set; }

                public bool _IsTreating;
                public bool IsTreating { get; set; }

                public bool _IsDominating;
                public bool IsDominating { get; set; }

                public bool _IsBlockAttack;
                public bool IsBlockAttack { get; set; }

                public bool _IsBlockDefend;
                public bool IsBlockDefend { get; set; }
            }
            [SRName("Gain/Stats")]
            public class GainMonsterStats : GainData
            {
                [SerializeReference]
                [SRLogicCard(typeof(GainMonsterStatsData))]
                public GainMonsterStatsData _Stats = null;

                [Serializable]
                public abstract class GainMonsterStatsData
                {
                    [SRName("Stats/HP")]
                    public class GainMonsterStatsHP : GainMonsterStatsData
                    {
                        [SerializeReference]
                        [SRLogicCard(typeof(GainMonsterStatsValue))]
                        public GainMonsterStatsValue _HP = null;
                    }
                    [SRName("Stats/Attack")]
                    public class GainMonsterStatsAttack : GainMonsterStatsData
                    {
                        [SerializeReference]
                        [SRLogicCard(typeof(GainMonsterStatsValue))]
                        public GainMonsterStatsValue _ATTACK = null;
                    }
                    [Serializable]
                    public abstract class GainMonsterStatsValue
                    {

                        public abstract void Execute(object register, GainMonsterStatsData data, MonsterCard target);
                        [SRName("Type/Number")]
                        public class GainMonsterStatsValueNumber : GainMonsterStatsValue
                        {
                            public int value;

                            public override void Execute(object register, GainMonsterStatsData data, MonsterCard target)
                            {
                                if (data is GainMonsterStatsHP gainHP)
                                {
                                    target.Hp = value;
                                }
                                else if (data is GainMonsterStatsAttack gainAttack)
                                {
                                    target.Attack = value;
                                }
                            }
                        }
                        [SRName("Type/Stored")]
                        public class GainMonsterStatsValueStore : GainMonsterStatsValue
                        {
                            public bool RemoveAfterUse = true;
                            public int value { get; private set; }


                            public override void Execute(object register, GainMonsterStatsData data, MonsterCard target)
                            {
                                if (register is MonsterCard monsterCard)
                                {
                                    if (TempStore.isContaint(monsterCard.photonView.ViewID))
                                    {
                                        MonsterCard storeObject = TempStore.GetFromStore(monsterCard.photonView.ViewID) as MonsterCard;
                                        if (data is GainMonsterStatsHP gainHP)
                                        {
                                            value = storeObject.Hp;
                                        }
                                        else if (data is GainMonsterStatsAttack gainAttack)
                                        {
                                            value =  storeObject.Attack;
                                        }
                                    }

                                }

                            }
                        }

                    }
                }

            }
        }



        public override void GainEffect(object register, EffectManager match)
        {
            if (_Gain is GainMonsterAttribute gainAttr)
            {
                if (gainAttr._IsCharming)
                {
                    if (register is MonsterCard monster)
                    {
                        monster.IsCharming = true;
                    }
                }

                if (gainAttr._IsTreating)
                {
                    if (register is MonsterCard monster)
                    {
                        monster.IsTreating = true;
                        this.debug("monster is treating: " + monster.IsTreating);
                    }
                }
                if (gainAttr._IsDominating)
                {
                    if (register is MonsterCard monster)
                    {
                        monster.IsDominating = true;
                    }
                }
            }
            else if (_Gain is GainMonsterStats gainStarts)
            {
                if (gainStarts._Stats is GainMonsterStatsHP gainHp)
                {

                }
                else if (gainStarts._Stats is GainMonsterStatsAttack gainAttack)
                {

                }
            }

        }

        public override void RevokeEffect(object register, MatchManager match)
        {
            throw new NotImplementedException();
        }
    }
}
