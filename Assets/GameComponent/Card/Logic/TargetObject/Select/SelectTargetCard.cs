using Assets.GameComponent.Card.Logic.Effect;
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.GameComponent.Card.Logic.TargetObject.Select
{
    [SRName("SelectFilter/Target/Card"), Serializable]
    public class SelectTargetCard : AbstractSelectTargetObject, IEffectAttributes
    {
        public CardOwner owner;

        public CardPosition cardPosition;

        public CardType cardType;

        public bool _isCharming;
        public bool IsCharming { get { return _isCharming; } set { _isCharming = value; } }

        public bool _isTreating;
        public bool IsTreating { get { return _isTreating; } set { _isTreating = value; } }

        public bool _isDominating;
        public bool IsDominating { get { return _isDominating; } set { _isDominating = value; } }

        public bool _isBlockAttack;
        public bool IsBlockAttack { get { return _isBlockAttack; } set { _isBlockAttack = value; } }

        public bool _isBlockDefend;
        public bool IsBlockDefend { get { return _isBlockDefend; } set { _isBlockDefend = value; } }

        public SelectTargetCard()
        {
        }

        public SelectTargetCard(string input)
        {
            // Split the input by the '-' character
            string[] parts = input.Split('-');
            // Check if the input has exactly three parts
            if (parts.Length == 5)
            {
                // Parse each part into the corresponding enum value
                owner = (CardOwner)Enum.Parse(typeof(CardOwner), parts[1]);
                cardPosition = (CardPosition)Enum.Parse(typeof(CardPosition), parts[2]);
                cardType = (CardType)Enum.Parse(typeof(CardType), parts[3]);
            }
            else
            {
                // Throw an exception if the input is invalid
                throw new ArgumentException("Invalid input format");
            }
        }

       

        public override string ToString()
        {
            return string.Format("Select a card {0} from {1} {2}", (this.cardType == CardType.Monster ? "monster" : "spell"), (this.owner == CardOwner.You ? "your" : "opponent's"), this.cardPosition.ToString());
        }

        internal bool isMatch(CardBase cardBase)
        {
            if (cardBase == null)
            {
                return false;
            }
            if (cardBase.CardType != this.cardType)
            {
                return false;
            }
            if (cardBase.Position != this.cardPosition)
            {
                return false;
            }

            if (this.owner == CardOwner.You)
            {
                return MatchManager.instance.localPlayer == cardBase.CardPlayer;
            }
            else
            {
                return MatchManager.instance.localPlayer != cardBase.CardPlayer;
            }
        }
    }
}
