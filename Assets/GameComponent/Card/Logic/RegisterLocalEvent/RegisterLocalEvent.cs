using Assets.GameComponent.Card.Logic.TargetObject;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.GameComponent.Card.Logic.RegisterLocalEvent
{
    [SRName("Logic/RegisterLocalEvent")]

    public class RegisterLocalEvent : AbstractTargetSelfObject
    {
        public EventID EventID;

    }
}
