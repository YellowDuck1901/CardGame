using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HP : MonoBehaviour
{
     int hp;
    [SerializeField] TextMeshProUGUI textMeshPro;

    private void Start()
    {
        transform.LookAt(Camera.main.transform);
    }

    public int _HP
    {

        get
        {
            return hp;
        }
        set
        {
            hp = value;
            textMeshPro.text = "HP: " + hp.ToString();
        }

    }

    public void increase(int amount)
    {
        hp += amount;
    }

    public void decrease(int amount)
    {
        hp -= amount;
    }
}
