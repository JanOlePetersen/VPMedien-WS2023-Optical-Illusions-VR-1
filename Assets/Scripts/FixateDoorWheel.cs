using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using DoorRotation;

public class FixateObject : MonoBehaviour
{
    public GameObject target;
    public GameObject WheelRotator;

    void OnCollisionEnter (Collision collision) {
        if (collision.gameObject.name == target.name) {
            GameObject.Find("Rotatable Door Valve1").SetActive(true);
            Destroy(gameObject);
        }
    }
}