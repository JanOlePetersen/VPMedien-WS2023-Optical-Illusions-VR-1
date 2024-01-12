//using System.Collections;
//using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class OpenDoor : MonoBehaviour
{
    //public InputActionReference toggleReference = null;

    public GameObject Door;

    public GameObject DoorKnob;

    public GameObject DoorWheel;

    //public bool nearDoor = false;

    //public int TestValue = 0;

    //public int TestValue2;
    private int i;
    public float targetRotation;

    // Start is called before the first frame update
    void Start()
    {
        //toggleReference.action.started += Open;
        i = 0;

    }/*

    void OnDestroy()
    {
        toggleReference.action.started -= Open;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.GetType() == typeof(CapsuleCollider)) {
            nearDoor = true;
            TestValue2++;
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.GetType() == typeof(CapsuleCollider)) {
            nearDoor = false;
            TestValue2++;
        }
    }*/

    void Update()
    {
        if (DoorWheel.transform.eulerAngles.z > targetRotation - 5 && DoorWheel.transform.eulerAngles.z < targetRotation + 5 && i <= 55)
        {
            /*toggleReference.action.started += */Open();
            i++;
        }
    }

    void Open(/*InputAction.CallbackContext context*/)
    {
        if (/*nearDoor == true &&*/ i <= 55)
        {
            //TestValue++;
            Door.transform.Rotate(new Vector3(0.0f, -1.0f, 0.0f));
        }
    }
}
