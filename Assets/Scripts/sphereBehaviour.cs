using UnityEngine;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;

public class CollidingSizeObject : MonoBehaviour
{
    private Vector3 startPos;
    public AudioSource Sound;
    void Start() {
        startPos = gameObject.transform.position;
    }

    void Update () {
        if (gameObject.transform.position.y <= -2.5) {
            gameObject.transform.position = startPos;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Target1" || collision.gameObject.name == "Target2" || collision.gameObject.name == "Target3")
        {
            float x = collision.gameObject.transform.position.x + 0.085f;
            float y = collision.gameObject.transform.position.y;
            float z = collision.gameObject.transform.position.z - 0.54f;
            Vector3 newPos = new Vector3(x, y, z);

            var constraints = gameObject.GetComponent<Rigidbody>().constraints;
            constraints = RigidbodyConstraints.FreezePositionX;
            constraints = RigidbodyConstraints.FreezePositionY;
            constraints = RigidbodyConstraints.FreezePositionZ;
            gameObject.GetComponent<Rigidbody>().constraints = constraints;
            gameObject.GetComponent<Rigidbody>().useGravity = false;

            Destroy(gameObject.GetComponent<Colliding>());
            Destroy(gameObject.GetComponent<XRGrabInteractable>());
            gameObject.GetComponent<ParticleSystem>().Stop();
            Sound.Play();

            gameObject.transform.position = newPos;
            Vector3 zero = new Vector3(0, 0, 0);
            gameObject.GetComponent<Rigidbody>().velocity = zero;
            Quaternion q = Quaternion.Euler(zero);
            gameObject.GetComponent<Rigidbody>().rotation = q;

            collision.gameObject.GetComponent<CapsuleCollider>().enabled = false;
            gameObject.GetComponent<Rigidbody>().detectCollisions = false;
        }

        if (collision.gameObject.name == "PlaneGround") {
            gameObject.transform.position = startPos;
        }
    }
}
