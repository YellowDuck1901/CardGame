using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExpandScrollArea : MonoBehaviour
{
    // Start is called before the first frame update
    private ContentSizeFitter content;
    void Start()
    {
        this.RegisterListener(EventID.OnDragCardToPackDeck,(param) => ExpandArea());
        content= GetComponent<ContentSizeFitter>();
    }

    void ExpandArea()
    {
        print("Call");
        int numberChildren = transform.childCount;
        if(numberChildren > 10)
        {
            print("Expand");
            content.enabled = true;
        }
    }

}
