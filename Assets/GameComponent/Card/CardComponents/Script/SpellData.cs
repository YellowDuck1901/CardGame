using Assets.GameComponent.Card.Logic.Effect;
using Assets.GameComponent.Card.LogicCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.GameComponent.Card.CardComponents.Script
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "MC", menuName = "Scriptable Objects/SpellCard", order = 2)]
    public class SpellData : ScriptableObject, CardData
    {
        [field: SerializeField]
        public string id { get; set; } = "null";

        [field: SerializeField]
        public string name { get; set; }
        [field: SerializeField]
        public string description { get; set; }

        [field: SerializeField]
        public int cost { get; set; }
        public Material material { get; set; }

        public Rarity rarityCard;

        public RegionCard regionCard;

        public SpellType spellType;

        [SerializeReference]
        [SRLogicCard(typeof(AbstractCondition))]
        public AbstractCondition[] CardEffect;
    }
}
