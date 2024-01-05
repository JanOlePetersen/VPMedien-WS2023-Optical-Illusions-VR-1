using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeRoom : MonoBehaviour
{
    public InputActionReference toggleReference = null;

    public int RoomCounter = 0;

    public GameObject room1;

    public GameObject room2;

    public GameObject room3;

    public GameObject instance1;

    public GameObject instance2;

    public GameObject instance3;

    public GameObject instance4;

    public GameObject r1;

    public GameObject r1i0;

    public GameObject r1i1;

    public GameObject r1color;

    public GameObject r1nocolor;

    public GameObject tutorial;

    public GameObject r2;

    public GameObject r2i0;

    public GameObject r2i1;

    public GameObject r2transition;

    public GameObject r3;

    public GameObject r3i0;

    public GameObject r3i1;

    public GameObject r3i2;

    // Start is called before the first frame update
    void Start()
    {
        toggleReference.action.started += Switch;
        
    }

    void OnDestroy()
    {
        toggleReference.action.started -= Switch;
    }

    // Update is called once per frame
    void Switch(InputAction.CallbackContext context)
    {
        if (RoomCounter < 10) {
            RoomCounter += 1;
        }

        else RoomCounter = 0;

        switch (RoomCounter)
        {
            //Tutorial
            case 0:
                room1.SetActive(true);
                tutorial.SetActive(true);
                r1.SetActive(true);
                room3.SetActive(false);
                break;

            //Main Room 1, transition to R1
            case 1:
                
                r1i0.SetActive(true);
                tutorial.SetActive(false);
                break;

            //R1
            case 2:
                r1i1.SetActive(true);
                r1nocolor.SetActive(true);
                room1.SetActive(false);
                room2.SetActive(true);
                r1i0.SetActive(false);
                break;

            //Change color in R1
            case 3:
                r1color.SetActive(true);
                
                r1nocolor.SetActive(false);
                break;

            //Main Room OG
            case 4:
                r1color.SetActive(false);
                r1i1.SetActive(false);
                r1.SetActive(false);
                break;

            //Transition to R2
            case 5:
                r2.SetActive(true);
                r2i0.SetActive(true);
                r2transition.SetActive(true);
                break;

            //R2
            case 6:
                r2i1.SetActive(true);
                room2.SetActive(false);
                break;

            //Transition to R3
            case 7:
                r3.SetActive(true);
                r3i0.SetActive(true);
                r3i2.SetActive(true);
                r2transition.SetActive(false);
                r2i1.SetActive(false);
                break;

            //R3
            case 8:
                r3i1.SetActive(true);
                r2.SetActive(false);
                break;

            //R4
            case 9:
                instance4.SetActive(true);
                r3.SetActive(false);
                break;

            //Main Room End
            case 10:
                room3.SetActive(true);
                instance4.SetActive(false);
                break;
        }
    }
}
