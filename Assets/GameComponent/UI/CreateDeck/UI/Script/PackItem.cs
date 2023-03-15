using PlayFab.ClientModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.GameComponent.UI.CreateDeck.UI.Script
{
    public class PackItem : MonoBehaviour, IPointerClickHandler
    {
        public TextMeshProUGUI text_packName;
        Data_Pack data;
        private string id = CommonFunction.getNewId();

        public string ID
        {
            get { return id; }
            set { id = value; }
        }

        public Data_Pack Data
        {
            get { return this.data; }
            set
            {
                this.data = value;
                text_packName.text = id;
               
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            print("CLICK BUY PACK");
           StartCoroutine(PlayFabAuth.instance.BuyPacks(catalog: "Card", storeId: "BS1", new List<ItemPurchaseRequest>()
            {
                new ItemPurchaseRequest() {ItemId = this.id, Quantity = 1}
            }, currency: "MC"));
            print("END CLICK BUY PACK");
        }
    }
}
    //=====//
    [Serializable]
    public class Data_Pack
    {
    public string id;

        public Data_Pack(string id)
        {
            this.id = id;
        }
    }
