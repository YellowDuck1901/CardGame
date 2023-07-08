using Assets.GameComponent.Card.LogicCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assets.GameComponent.Card.Logic.Have.Have;
using UnityEngine;
using SerializeReferenceEditor;
using static Assets.GameComponent.Card.Logic.TargetObject.Target.AbstractTarget.AbstractTargetDataType;
using Unity.VisualScripting;
using static Assets.GameComponent.Card.Logic.TargetObject.Target.AbstractTarget.AbstractTargetDataType.AbstractTargetDataTypeValue;
using System.Drawing.Printing;
using static UnityEngine.Rendering.DebugUI;
using Assets.GameComponent.Card.Logic.Effect;

namespace Assets.GameComponent.Card.Logic.TargetObject.Target.CardTarget
{
    public enum TargetCardOwner
    {
        You = 1,
        Opponent = 2
    }
    public enum TargetCardPosition
    {
        Any,
        InDeck,
        InHand,
        InFightField,
        InSummonField,
        InGraveyard,
        InTriggerSpellField
    }
    public enum TargetRarity
    {
        Any = 0,
        Normal = 1,
        Elite = 2,
        Legendary = 3,
        Savior = 4
    }
    public enum TargetRegionCard
    {
        Any = 0,
        FrostClaw = 1,
        ForestBeast = 2,
        Gloaming = 3
    }
    [Serializable]
    [SRName("Target type/Card")]
    public class CardTarget : AbstractTarget
    {
        /*
         * COMMON
         * - Card owner
         * - Position
         * - RarityCard
         * - Region card
         * TYPE
         * 1. MonsterTarget
         * - Cost
         * - HP
         * _ Attribute
         * 2. SpellTarget
         * - Cost
         */

        /*
         * COMMON
         */
        [Header("COMMON")]
        public TargetCardOwner owner = TargetCardOwner.You;
        public TargetCardPosition cardPosition = TargetCardPosition.Any;
        public TargetRarity Rarity = TargetRarity.Any;
        public TargetRegionCard region = TargetRegionCard.Any;

        /*
         * TYPE
         */
        [Header("CARD TYPE")]
        [SerializeReference]
        [SRLogicCard(typeof(TargetCardType))]
        public TargetCardType CardType = null;

        [HideInInspector]
        public MatchManager match = null;

        public List<CardBase> Execute(MatchManager instance)
        {
            List<CardBase> targets = new();
            CardPlayer player = null;
            if (owner == TargetCardOwner.You)
            {
                player = instance.LocalPlayer;
            }
            else if (owner == TargetCardOwner.Opponent)
            {
                player = instance.OppnentPlayer;
            }
            else
            {
                Debug.Log(this.debug("not found player selected"));
                return targets;
            }

            /*
             * position filter
             */
            switch (cardPosition)
            {
                case TargetCardPosition.Any:

                    break;
                case TargetCardPosition.InDeck:
                    targets = player.deck.GetAll();
                    break;
                case TargetCardPosition.InHand:
                    targets = player.hand.GetAllCardInHand();
                    break;
                case TargetCardPosition.InFightField:
                    targets = player.fightZones.Where(zone => zone.monsterCard != null).Select(zone => zone.monsterCard as CardBase).ToList();
                    break;
                case TargetCardPosition.InSummonField:
                    targets = player.summonZones.Where(zone => zone.monsterCard != null).Select(zone => zone.monsterCard as CardBase).ToList();
                    break;
                case TargetCardPosition.InGraveyard:
                    break;
                case TargetCardPosition.InTriggerSpellField:
                    break;
                default:
                    break;
            }
            /*
             * Rarity filter
             */
            if (Rarity != TargetRarity.Any)
            {
                targets.RemoveAll(card => card.RarityCard.ToString().CompareTo(Rarity.ToString()) != 0);
            }


            /*
             * Region filter
             */
            if (region != TargetRegionCard.Any)
            {
                targets.RemoveAll(card => card.RegionCard.ToString().CompareTo(region.ToString()) != 0);
            }
            if (CardType != null)
            {
                if (targets.Count != 0)
                {
                    CardType.Execute(targets);
                }
                else
                {
                    Debug.Log(this.debug("Empty target"));
                }

            }
            else
            {
                Debug.Log(this.debug("CardType being null"));
            }

            return targets;

        }

        //public override bool isMatch(object target)
        //{
        //    throw new NotImplementedException();
        //}


        /* 
         * Initial
         */
        [Serializable]
        public abstract class TargetCardType
        {
            public abstract void Execute(List<CardBase> targets);

            [SRName("Type/Monster")]
            public class TargetCardMonster : TargetCardType
            {
                [Header("OPTION")]
                [SerializeReference]
                [SRLogicCard(typeof(TargetCardMonsterOption))]
                public List<TargetCardMonsterOption> monsterOptions = null;

                public override void Execute(List<CardBase> targets)
                {
                    /*
                     * remove all card not monster
                     */

                    targets.RemoveAll(card => card is MonsterCard == false);


                    /*
                     * Execute option filter
                     */

                    foreach (var option in monsterOptions)
                    {
                        option.Execute(targets);
                    }
                }

                [Serializable]
                public abstract class TargetCardMonsterOption
                {
                    public abstract void Execute(List<CardBase> targets);

                    /*
                    * Cost
                    * HP
                    * Attribute
                    */
                    [SRName("Monster Option/Cost")]
                    public class TargetCardMonsterOptCost : TargetCardMonsterOption
                    {
                        [SerializeReference]
                        [SRLogicCard(typeof(AbstractTargetDataTypeValue))]
                        public AbstractTargetDataTypeValue value = null;

                        public override void Execute(List<CardBase> targets)
                        {
                            if (value != null)
                            {
                                value.Execute(targets, (MonsterCard card) => card.Cost);
                            }
                        }
                    }
                    [SRName("Monster Option/HP")]
                    public class TargetCardMonsterOptHp : TargetCardMonsterOption
                    {
                        [SerializeReference]
                        [SRLogicCard(typeof(AbstractTargetDataTypeValue))]
                        public AbstractTargetDataTypeValue value = null;

                        public override void Execute(List<CardBase> targets)
                        {
                            if (value != null)
                            {
                                value.Execute(targets, (MonsterCard card) => card.Hp);
                            }
                        }
                    }
                    [SRName("Monster Option/Attribute")]
                    public class TargetCardMonsterOptAttribute : TargetCardMonsterOption
                    {
                        public AbstractTargetDataTypeAttribute attributes = null;

                        public override void Execute(List<CardBase> targets)
                        {
                            if (attributes != null)
                            {
                                attributes.Execute<MonsterCard, CardBase>(targets);
                            }
                        }
                    }
                }
            }
            [SRName("Type/Spell")]
            public class TargetCardSpell : TargetCardType
            {
                [Header("OPTION")]
                [SerializeReference]
                [SRLogicCard(typeof(TargetCardSpellOption))]
                public TargetCardSpellOption spellOption = null;

                public override void Execute(List<CardBase> targets)
                {
                    throw new NotImplementedException();
                }

                [Serializable]
                public abstract class TargetCardSpellOption
                {

                    public abstract void Execute(List<CardBase> targets);
                    /*
                     * Cost
                     */
                    [SRName("Spell Option/Cost")]
                    public class TargetCardSpellOptCost : TargetCardSpellOption
                    {
                        [SerializeReference]
                        [SRLogicCard(typeof(AbstractTargetDataTypeValue))]
                        public AbstractTargetDataTypeValue value = null;

                        public override void Execute(List<CardBase> targets)
                        {
                            if (value != null)
                            {
                                value.Execute(targets, (SpellCard card) => card.Cost);
                            }
                        }
                    }


                }
            }
        }
    }
}
