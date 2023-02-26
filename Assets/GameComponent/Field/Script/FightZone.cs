using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightZone : MonoBehaviourPun, IPunObservable
{
    public enum FieldType
    {
        Attack, Defense
    }

    [HideInInspector] public FieldType type;

    public Renderer Icon;
    public Material AttackIconMaterial;
    public Material DefenseIconMaterial;

    [HideInInspector]
    public bool isSelect;

    private void Start()
    {
        setIconField();
    }

    public void setIconField()
    {
        if (type == FieldType.Attack)
        {
            Icon.material = AttackIconMaterial;
        }
        else
        {
            Icon.material = DefenseIconMaterial;
        }
    }

    public void SwitchActionField(FieldType type)
    {
        this.type = type;
        setIconField();
    }

    private void OnMouseDown()
    {
        if (isSelect)
        {
            isSelect = false;

        }
        else
        {
            isSelect = true;

        }
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
    }
}
