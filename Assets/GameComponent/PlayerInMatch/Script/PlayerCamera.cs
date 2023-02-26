using Cinemachine;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerCamera : MonoBehaviourPun
{
    [SerializeField] public CinemachineVirtualCamera lookCardCamera;
    [SerializeField] public CinemachineVirtualCamera lookFieldCamera;

    private void OnEnable()
    {
        if(photonView.IsMine)
        {
            CameraSwitcher.Register(lookFieldCamera);
            CameraSwitcher.Register(lookCardCamera);
            //CameraSwitcher.SwitchCamera(lookCardCamera);
        }
        else
        {
            this.gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (photonView.IsMine)
        {
            CameraSwitcher.UnRegister(lookFieldCamera);
            CameraSwitcher.UnRegister(lookCardCamera);
        }
        else
        {
            this.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (photonView.IsMine)
        {
            if (Input.GetKeyDown(KeyCode.Mouse1))
            {
                if (CameraSwitcher.IsActiveCamera(lookCardCamera))
                {
                    CameraSwitcher.SwitchCamera(lookFieldCamera);
                }
                else if (CameraSwitcher.IsActiveCamera(lookFieldCamera))
                {
                    CameraSwitcher.SwitchCamera(lookCardCamera);
                }
            }
        }
        else
        {
            this.gameObject.SetActive(false);
        }
    }
}
