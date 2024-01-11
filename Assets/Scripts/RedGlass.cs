using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedGlass : MonoBehaviour
{
    //public Vector3 targetPosition;
    public GameObject oldRoom;
    public GameObject newRoom;

    private void OnTriggerEnter(Collider collision)
    {

        if (collision.gameObject.name.Equals("RedGlass"))
        {
            collision.gameObject.transform.position = new Vector3(-1.473f, 1.027584f, -0.575f);
            collision.gameObject.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            Destroy(collision.gameObject.GetComponent<BoxCollider>());
            oldRoom.SetActive(false);
            newRoom.SetActive(true);
        }
    }
}
