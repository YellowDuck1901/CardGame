using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class SlotItem : MonoBehaviour, IDropHandler
{
    private void Start()
    {
    }

    public void OnDrop(PointerEventData eventData)
    {

        print("OnDrop");
        GameObject dropper = eventData.pointerDrag;
        DraggableItem draggableItem = dropper.GetComponent<DraggableItem>();
        if(draggableItem != null)
        {
            this.PostEvent(EventID.OnDragCardToPackDeck);
            draggableItem.parentAfterDrag = transform;
        }
    }
}
