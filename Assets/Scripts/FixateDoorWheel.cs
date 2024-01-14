using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using DoorRotation;

public class FixateObject : MonoBehaviour
{
    public GameObject target;
    public GameObject WheelRotator;
    public AudioSource Sound;

    void OnTriggerEnter (Collider collision) {
        if (collision.gameObject.name == target.name) {
            Sound.Play();
            WheelRotator.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    void Start () {
        WheelRotator.SetActive(false);
    }
}