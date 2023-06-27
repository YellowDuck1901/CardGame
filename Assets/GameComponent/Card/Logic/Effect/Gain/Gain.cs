using Assets.GameComponent.Card.LogicCard;
using Assets.GameComponent.Card.LogicCard.ListLogic.Effect;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Assets.GameComponent.Card.Logic.Effect.Gain
{
    [SRName("Logic/Effect/Gain")]
    internal class Gain : AbstractEffect, IEffectAttributes , IInturnEffect
    {
        public bool _IsCharming;
        public bool IsCharming { get; set; }

        public bool _IsTreating;
        public bool IsTreating { get; set; }

        public bool _IsDominating;
        public bool IsDominating { get; set; }
        public bool IsBlockAttack { get ; set ; }
        public bool IsBlockDefend { get; set; }
        public bool InTurn;

        public override void GainEffect(object register, EffectManager match)
        {
            if (_IsCharming)
            {
                if (register is MonsterCard monster)
                {
                    monster.IsCharming = true;
                }
            }

            if(_IsTreating)
            {
                if(register is MonsterCard monster)
                {
                    monster.IsTreating = true;
                    this.debug("monster is treating: " + monster.IsTreating);
                }
            }
            if( _IsDominating)
            {
                if(register is MonsterCard monster)
                {
                    monster.IsDominating = true;
                }    
            } 
            
        }

        public override void RevokeEffect(object register, MatchManager match)
        {
            if(InTurn)
            {
                if (_IsCharming)
                {
                    if (register is MonsterCard monster)
                    {
                        monster.IsCharming = false;
                    }
                }

                if (_IsTreating)
                {
                    if (register is MonsterCard monster)
                    {
                        monster.IsTreating = false;
                        this.debug("monster is treating: " + monster.IsTreating);
                    }
                }
                if (_IsDominating)
                {
                    if (register is MonsterCard monster)
                    {
                        monster.IsDominating = false;
                    }
                }
            }    
            

        
    }
    }
}
