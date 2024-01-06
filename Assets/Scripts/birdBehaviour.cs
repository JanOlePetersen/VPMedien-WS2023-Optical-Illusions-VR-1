using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;

namespace ColorIllusionBehaviour
{
    public class CloneBird : MonoBehaviour
    {
        GameObject cloned, controller;

        public GameObject clone;
        static bool clicked = false;
        static bool nearBird = false;

        void Update()
        {
            if (clicked && nearBird)
            {
                controller = GameObject.Find("Right Controller");
                cloned = Instantiate(clone);
                cloned.AddComponent<DestroyOnDistance>();
                cloned.AddComponent<Behaviour>();
                Destroy(cloned.GetComponent<CloneBird>());
                cloned.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
                cloned.GetComponent<Rigidbody>().useGravity = true;
                cloned.GetComponent<XRGrabInteractable>().trackPosition = true;
                cloned.GetComponent<XRGrabInteractable>().trackRotation = true;
                cloned.GetComponent<Rigidbody>().isKinematic = false;

                Vector3 offset = new Vector3(0, 0.1f, 0);
                cloned.transform.position = controller.transform.position + offset;
                cloned.transform.rotation = controller.transform.rotation;

                clicked = false;
            }
        }

        public void ActivateBird()
        {
            clicked = true;
        }

        public void DeactivateBird()
        {
            clicked = false;
        }

        private void OnTriggerEnter(Collider collider)
        {
            if (collider.GetType() == typeof(SphereCollider))
            {
                nearBird = true;
            }
        }
        private void OnTriggerExit(Collider collider)
        {
            if (collider.GetType() == typeof(SphereCollider))
            {
                DeactivateBird();
                nearBird = false;
            }
        }
    }

    public class DestroyOnDistance : MonoBehaviour
    {
        private void OnTriggerExit(Collider collider)
        {
            GameObject controller = GameObject.Find("Right Controller");
            Vector3 diff = controller.transform.position - gameObject.transform.position;
            var num = System.Math.Abs(diff.x) + System.Math.Abs(diff.y) + System.Math.Abs(diff.z);
            if (collider.gameObject.name == "Right Controller Capsule" && num > 0.5f)
            {
                Destroy(gameObject);
            }
        }
    }

    public class Behaviour : MonoBehaviour
    {
        Vector3 newPos;
        public bool onTarget = false;
        private Collider collider;
        private Rigidbody rigidBody;
        private int i = 0;
        public Material targetMat; // get color from Parent?
        private Material birdMat;

        void Start () 
        {
            birdMat = gameObject.GetComponent<MeshRenderer>().material;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.name == "BirdTarget1" || collision.gameObject.name == "BirdTarget2" || collision.gameObject.name == "BirdTarget3" || collision.gameObject.name == "BirdTarget4" || collision.gameObject.name == "BirdTarget5")
            {
                float x = collision.gameObject.transform.position.x;
                float y = collision.gameObject.transform.position.y;
                float z = collision.gameObject.transform.position.z;
                newPos = new Vector3(x, y, z);

                rigidBody = gameObject.GetComponent<Rigidbody>();

                Destroy(gameObject.GetComponent<DestroyOnDistance>());

                rigidBody.useGravity = false;
                gameObject.GetComponent<ParticleSystem>().Stop();
                Vector3 zero = new Vector3(0, 0, 0);
                rigidBody.velocity = zero;
                Quaternion q = Quaternion.Euler(zero);
                rigidBody.rotation = q;
                gameObject.transform.position = newPos;
                gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                collider = collision.gameObject.GetComponent<CapsuleCollider>();
                collider.enabled = false;
                if (birdMat == targetMat) {
                    collider.gameObject.GetComponent<MeshRenderer>().material = targetMat;
                }

                onTarget = true;
            }
        }

        void Update()
        {
            if (onTarget && i == 0)
            {
                i++;
            }
            Vector3 diff = newPos - gameObject.transform.position;
            var num = System.Math.Abs(diff.x) + System.Math.Abs(diff.y) + System.Math.Abs(diff.z);
            if (onTarget && num > 0.1f)
            {
                gameObject.AddComponent<DestroyOnDistance>();
                onTarget = false;
                i = 0;
                collider.enabled = true;
                rigidBody.detectCollisions = true;
                rigidBody.useGravity = true;
                rigidBody.constraints = RigidbodyConstraints.None;
            }
        }

        private void OnTriggerEnter(Collider collider)
        {
            if (collider.gameObject.name == "Right Controller Capsule")
            {
                var constraints = gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
            }
        }
        private void OnTriggerExit(Collider collider)
        {
            if (collider.gameObject.name == "Right Controller Capsule")
            {
                var constraints = gameObject.GetComponent<Rigidbody>().constraints;
                constraints = RigidbodyConstraints.FreezePositionX;
                constraints = RigidbodyConstraints.FreezePositionY;
                constraints = RigidbodyConstraints.FreezePositionZ;
                gameObject.GetComponent<Rigidbody>().constraints = constraints;
            }
        }
    }
}