using Assets.GameComponent.Card.LogicCard;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace Assets.GameComponent.Card.Logic.Effect.Link
{
    [SRName("Logic/Effect/Link")]
    public class Link : AbstractEffect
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
