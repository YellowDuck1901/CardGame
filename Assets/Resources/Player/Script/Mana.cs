using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Mana : MonoBehaviour
{
    private void Start()
    {
        transform.LookAt(Camera.main.transform);
    }

    int mana;
    [SerializeField] TextMeshProUGUI textMeshPro;
    public int _Mana {

        get
        {
            return mana;
        }
        set
        {
            mana = value;
            textMeshPro.text = "Mana: " + mana.ToString();
        }
    
    }

    public void increase(int amount)
    {
        mana += amount;
    }

    public void decrease(int amount)
    {
        mana -= amount;
    }
}
