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
        if (RoomCounter < 9) {
            RoomCounter += 1;
        }

        else RoomCounter = 0;

        switch (RoomCounter)
        {
            case 0:
                room1.SetActive(true);
                tutorial.SetActive(true);
                r1.SetActive(true);
                room3.SetActive(false);
                break;

            case 1:
                
                r1i0.SetActive(true);
                tutorial.SetActive(false);
                break;

            case 2:
                r1i1.SetActive(true);
                r1nocolor.SetActive(true);
                room1.SetActive(false);
                room2.SetActive(true);
                r1i0.SetActive(false);
                break;

            case 3:
                r1color.SetActive(true);
                
                r1nocolor.SetActive(false);
                break;

            case 4:
                r1color.SetActive(false);
                r1i1.SetActive(false);
                r1.SetActive(false);
                break;

            case 5:
                room2.SetActive(true);
                instance1.SetActive(false);
                break;

            case 6:
                instance2.SetActive(true);
                room2.SetActive(false);
                break;

            case 7:
                instance3.SetActive(true);
                instance2.SetActive(false);
                break;

            case 8:
                instance4.SetActive(true);
                instance3.SetActive(false);
                break;

            case 9:
                room3.SetActive(true);
                instance4.SetActive(false);
                break;
        }
    }
}
