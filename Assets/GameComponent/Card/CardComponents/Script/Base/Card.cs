using JetBrains.Annotations;
using Newtonsoft.Json;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace Card
{
    public abstract class CardBase : MonoBehaviourPun, IPunObservable
    {
        private string _id;
        private string _name;
        private string _description;
        private int _cost;
        private CardPosition _position;


        protected CardBase()
        {

        }

        public string Id
        {
            get
            {
                return _id;
            }
            set
            {
                _id = value;
            }
        }
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                _description = value;
            }
        }
        public int Cost
        {
            get
            {
                return _cost;
            }
            set
            {
                _cost = value;
            }
        }
        public CardPosition Position
        {
            get
            {
                return _position;
            }
            set
            {
                _position = value;
            }
        }

        public abstract void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info);

        //public abstract void Play();

        public string toJson()
        {
            return "";
        }

        public override string ToString()
        {
            return $"{Name} ";
        }
    }
    public abstract class UICardBase : MonoBehaviour
    {
        #region UI
        private TextMeshProUGUI _name;
        private TextMeshProUGUI _cost;
        private TextMeshProUGUI _description;
        private MeshRenderer _avatar;

        public TextMeshProUGUI Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }

        public TextMeshProUGUI Cost
        {
            get
            {
                return _cost;
            }
            set
            {
                _cost = value;
            }
        }

        public TextMeshProUGUI Description
        {
            get
            {
                return _description;
            }
            set
            {
                _description = value;
            }
        }

        public MeshRenderer Avatar
        {
            get
            {
                return _avatar;
            }
            set
            {
                _avatar = value;
            }
        }
        #endregion
        #region Logic

        public bool isSelected;
        public bool isEnter;
        public bool isSelectedCard;
        public GameObject outlineCard ;

        public Vector3 OriginPostion;
        public Vector3 OriginRotation;

        private Hand _hand;

        //public MonsterCard card;
        private CardBase _card;


        [Header("Effect")]
        [SerializeField] Vector3 offsetPostionEnter;

        [SerializeField] Vector3 RotationEnter;

        #region Set Get
        public Hand Hand
        {
            set { _hand = value; }
            get { return _hand; }
        }

        public CardBase Card
        {
            set { _card = value; }
            get { return _card; }
        }
        #endregion
        private void Start()
        {
            Card = gameObject.GetComponent<MonsterCard>();
        }

        private void OnMouseEnter()
        {
            if (_card.Position == CardPosition.InHand)
            {
                if (Hand == null) Hand = _card.gameObject.GetComponentInParent<Hand>();

                if (!isEnter)
                {
                    EnterCard();
                    isEnter = true;
                }
            }
        }

        private void OnMouseExit()
        {
            if (_card.Position == CardPosition.InHand)
            {
                if (isEnter)
                {
                    UnEnterCard();
                    isEnter = false;
                }
            }
        }

        private void OnMouseDown()
        {
            OnClickOnCard();

        }
        public abstract void OnClickOnCard();
 
        public void EnterCard()
        {
            //turn on effect

            this.OriginPostion = _card.gameObject.transform.localPosition;
            this.OriginRotation = _card.gameObject.transform.localRotation.ToEulerAngles();

            _card.gameObject.transform.localPosition = new Vector3(this.OriginPostion.x + offsetPostionEnter.x,
                                                    this.OriginPostion.y + offsetPostionEnter.y,
                                                    offsetPostionEnter.z);
            _card.gameObject.transform.localRotation = Quaternion.EulerAngles(RotationEnter);

        }

        public void UnEnterCard()
        {
            //turn off effect

            _card.gameObject.transform.localPosition = this.OriginPostion;
            _card.gameObject.transform.localRotation = Quaternion.EulerAngles(this.OriginRotation);
        }

        public void SelectCard()
        {
            if (outlineCard != null)
                this.outlineCard.SetActive(true);
        }

        public void UnSelectCard()
        {
            if (outlineCard != null)
                this.outlineCard.SetActive(false);
        }

        public void UnSelectCard(UICardBase card)
        {
            if (outlineCard != null)
                this.outlineCard.SetActive(false);
        }
        #endregion
    }

}
