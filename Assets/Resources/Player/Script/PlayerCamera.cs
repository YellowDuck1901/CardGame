using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] public CinemachineVirtualCamera lookCardCamera;
    [SerializeField] public CinemachineVirtualCamera lookFieldCamera;

    private void OnEnable()
    {
        CameraSwitcher.Register(lookFieldCamera);
        CameraSwitcher.Register(lookCardCamera);
        //CameraSwitcher.SwitchCamera(lookCardCamera);
    }

    private void OnDisable()
    {
        CameraSwitcher.UnRegister(lookFieldCamera);
        CameraSwitcher.UnRegister(lookCardCamera);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            if (CameraSwitcher.IsActiveCamera(lookCardCamera))
            {
                CameraSwitcher.SwitchCamera(lookFieldCamera);
            }else if (CameraSwitcher.IsActiveCamera(lookFieldCamera))
            {
                CameraSwitcher.SwitchCamera(lookCardCamera);
            }
        }
    }
}
