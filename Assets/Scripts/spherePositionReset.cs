using UnityEngine;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;

public class SizeObjectReposition : MonoBehaviour
{
    private Vector3 startPos;
    void Start(){
        startPos = gameObject.transform.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "PlaneGround") {
            gameObject.transform.position = startPos;
        }
    }
}
