using Assets.GameComponent.Card.LogicCard;
using Assets.GameComponent.Card.LogicCard.ListLogic.Effect;
using SerializeReferenceEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.GameComponent.Card.Logic.Effect.Buff_And_Debuff_Stats
{
    public enum BuffCondition
    {
        EachAllyInSummonField
    }
    [SRName("Logic/Effect/BuffStatsCondition")]
    public class BuffStatsCondition : AbstractEffect, IInturnEffect
    {
        public int Attack, Hp;
        public BuffCondition buffCondition;
        public bool InTurn;
        public override void GainEffect(object register, EffectManager match)
        {
            MonoBehaviour.print(match.debug("GainEffect Buffstart", new
            {
                register
            }));
            if (register is MonsterCard monster)
            {
                MonoBehaviour.print(match.debug("GainEffect Buffstart", new
                {
                    register
                }));
                monster.Attack += Attack;
                monster.Hp += Hp;
                monster.EffectSContain.Add(this);

            }
        }

        public override void RevokeEffect(object register, MatchManager match)
        {
            if (InTurn)
            {
                MonoBehaviour.print(match.debug("RevokeEffect Buffstart", new
                {
                    register
                }));
                if (register is MonsterCard monster)
                {
                    monster.Attack -= Attack;
                    monster.Hp -= Hp;
                    monster.EffectSContain.Remove(this);
                    MonoBehaviour.print(match.debug("RevokeEffect Buffstart", new
                    {
                        register
                    }));
                }
            }
        }
    }
}
