using UnityEngine;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;

namespace ManageSphereBehaviour
{
    public class CollidingSizeObject : MonoBehaviour {

        private void OnCollisionEnter(Collision collision) {
            Debug.Log(collision.gameObject.name);
            if (collision.gameObject.name == "Target1" || collision.gameObject.name ==  "Target2" || collision.gameObject.name ==  "Target3") {
                float x = collision.gameObject.transform.position.x;
                float y = collision.gameObject.transform.position.y + 0.2f;
                float z = collision.gameObject.transform.position.z;
                Vector3 newPos = new Vector3(x, y, z);
                
                var constraints = gameObject.GetComponent<Rigidbody>().constraints;
                constraints = RigidbodyConstraints.FreezePositionX;
                constraints = RigidbodyConstraints.FreezePositionY;
                constraints = RigidbodyConstraints.FreezePositionZ;                

                gameObject.GetComponent<Rigidbody>().constraints = constraints;

                Destroy(gameObject.GetComponent<Colliding>());
                Destroy(gameObject.GetComponent<XRGrabInteractable>());
                gameObject.GetComponent<ParticleSystem>().Stop();

                gameObject.transform.position = newPos;
                gameObject.GetComponent<Rigidbody>().velocity = new Vector3(0, 0, 0);
            }
        }
    }
}