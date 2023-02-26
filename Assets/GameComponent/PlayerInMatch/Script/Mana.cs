using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Mana : MonoBehaviour
{
    private void Start()
    {
    }

    int number;
    [SerializeField] TextMeshProUGUI textMeshPro;
    public int Number {

        get
        {
            return number;
        }
        set
        {
            number = value;
            textMeshPro.text = "Mana: " + number.ToString();
        }
    
    }

    public void increase(int amount)
    {
        number += amount;
    }

    public void decrease(int amount)
    {
        number -= amount;
    }
}
