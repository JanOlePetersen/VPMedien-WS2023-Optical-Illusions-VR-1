using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using DoorRotation;

public class FixateObject : MonoBehaviour
{
    public GameObject target;
    public GameObject WheelRotator;

    void OnTriggerEnter (Collider collision) {
        if (collision.gameObject.name == target.name) {
            WheelRotator.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    void Start () {
        WheelRotator.SetActive(false);
    }
}