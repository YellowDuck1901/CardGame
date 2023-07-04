using Assets.GameComponent.Card.LogicCard;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.GameComponent.Card.Logic.Effect.Delivery
{
    [SRName("Logic/Effect/Delivery")]
    public class Delivery : AbstractEffect
    {
        public override void GainEffect(object register, EffectManager match)
        {
            throw new NotImplementedException();
        }

        public override void RevokeEffect(object register, MatchManager match)
        {
            throw new NotImplementedException();
        }
    }
}
