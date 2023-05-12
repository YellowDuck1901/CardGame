using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.GameComponent.Manager
{
    public class SelectManager : MonoBehaviourPun
    {
        private static SelectManager _instance;
        public static SelectManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SelectManager();
                }
                return _instance;
            }
        }
        private void Awake()
        {
            this.RegisterListener(EventID.OnStartTurn, param => Instance.CheckSelectAble(param as CardPlayer));

        }

        public void CheckSelectAble(CardPlayer player)
        {
            var home = player.hp;
            var hand = player.hand;
            var currentPlayer = player.matchManager.getCurrenPlayer();
            currentPlayer.hand.monsterCardsInHand.ForEach(card =>
            {
                //todo: check the value of mana player >= cost| current the mana of player just be the first mana provided in turn
                if (card.Cost <= player.mana.Number) card.IsSelectAble = true;
                else card.IsSelectAble = false;
            });
        }

        ///select o dau
        ///khi nao thi select
        public void Select<OUT_TYPE>(int number, Type _what, Type _where, Action _when, out OUT_TYPE _obj)
        {
            _obj = default(OUT_TYPE);
            //todo: trieu hoi 1 monster vào monster field
        }

    }
}
