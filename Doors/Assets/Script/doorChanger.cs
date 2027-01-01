using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class doorChanger : MonoBehaviour
{

    [SerializeField]
    private Interaction[] Doors;
    // Start is called before the first frame update
    int num = 0;
   public InputActionAsset PlayerControls;
    InputAction EButton;
    private void Awake()
    {
        EButton = InputSystem.actions.FindAction("Interafction/InteractionButton");
       // dave = DoorActions.Interafction;
    }


    private void OnEnable()
    {
        PlayerControls.FindActionMap("Interafction").Enable();
    }

    private void OnDisable()
    {
        PlayerControls.FindActionMap("Interafction").Disable();
      
    }
    public void ThisDoorOpen(int DoorNum)
    {/*
        num = num + 1;
        if (num >= Doors.Length)
        {
            num = 0;
        }
        for (int i = 0; i < Doors.Length; i++)
        {
            if (num == i)
            {
               // Doors[i].gameObject.SetActive(false);
            }
            else
            {
                Doors[i].OnInteract();
            }
        }*/
    }

    // Update is called once per frame
    void Update()
    {
        if(EButton.WasPressedThisFrame())
        { 

            RaycastHit hit;


            //Debug.Log("E");
            ThisDoorOpen(1);
         }
        

    }
}
