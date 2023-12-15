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
        if (RoomCounter < 6) {
            RoomCounter += 1;
        }

        else RoomCounter = 0;

        switch (RoomCounter)
        {
            case 0:
                room1.SetActive(true);
                room3.SetActive(false);
                break;

            case 1:
                instance1.SetActive(true);
                room1.SetActive(false);
                break;

            case 2:
                room2.SetActive(true);
                instance1.SetActive(false);
                break;

            case 3:
                instance2.SetActive(true);
                room2.SetActive(false);
                break;

            case 4:
                instance3.SetActive(true);
                instance2.SetActive(false);
                break;

            case 5:
                instance4.SetActive(true);
                instance3.SetActive(false);
                break;

            case 6:
                room3.SetActive(true);
                instance4.SetActive(false);
                break;
        }
    }
}
