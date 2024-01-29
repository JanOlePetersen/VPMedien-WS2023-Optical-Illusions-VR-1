using UnityEngine;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;

public class SizeObjectReposition : MonoBehaviour
{
    private Vector3 startPos;
    private Vector3 scale;
    private Quaternion rotation;
    void Start() {
        startPos = gameObject.transform.position;
        scale = new Vector3(gameObject.transform.localScale.x, gameObject.transform.localScale.y, gameObject.transform.localScale.z);
        rotation = gameObject.transform.rotation;
    }

    void Update () {
        if (gameObject.transform.position.y <= -2.5) {
            gameObject.transform.position = startPos;
            gameObject.transform.localScale = scale;
            gameObject.transform.rotation = rotation;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "PlaneGround") {
            gameObject.transform.position = startPos;
            gameObject.transform.localScale = scale;
            gameObject.transform.rotation = rotation;
        }
    }
}
