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
        public Material parentMat;
        private GameObject parentController;
        private XRInteractionManager interactionManager;
        private XRDirectInteractor interactor;


        void Start()
        {
            interactionManager = GameObject.Find("XR Interaction Manager").GetComponent<XRInteractionManager>();
        }

        public void ActivateBird()
        {
            clicked = true;
            if (clicked && nearBird)
            {
                controller = parentController;
                interactor = controller.transform.Find("Direct Interactor").GetComponent<XRDirectInteractor>();
                cloned = Instantiate(clone, GameObject.Find("Gradient").transform.parent);

                //remove held Birds from Hand that is  getting  new Cloned Bird
                var instanciatedBirds = GameObject.FindGameObjectsWithTag("ClonedBird");
                if (instanciatedBirds != null && instanciatedBirds.Length > 0)
                {
                    for (var k = 0; k < instanciatedBirds.Length; k++)
                    {
                        var oldContrInteractable = instanciatedBirds[k].gameObject.GetComponent<XRGrabInteractable>();
                        interactionManager.SelectExit(interactor, oldContrInteractable);
                    }
                }

                cloned.AddComponent<DestroyOnDistance>();
                cloned.AddComponent<Behaviour>();
                Destroy(cloned.GetComponent<CloneBird>());
                cloned.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
                cloned.GetComponent<Rigidbody>().useGravity = true;
                cloned.GetComponent<XRGrabInteractable>().trackPosition = true;
                cloned.GetComponent<XRGrabInteractable>().trackRotation = true;
                cloned.GetComponent<Rigidbody>().isKinematic = false;
                cloned.transform.localScale = new Vector3(0.1f, 232f * 0.12f, 107f * 0.12f);
                cloned.GetComponent<MeshRenderer>().material = parentMat;

                Vector3 offset = new Vector3(0, 0.1f, 0);
                cloned.transform.position = controller.transform.position + offset;
                Vector3 rot = new Vector3(controller.transform.rotation.x, controller.transform.rotation.y, controller.transform.rotation.z);
                Quaternion q = Quaternion.Euler(rot);
                cloned.transform.rotation = q;

                var controllerInteractable = cloned.GetComponent<XRGrabInteractable>();
                interactionManager.SelectEnter(interactor, controllerInteractable);

                clicked = false;
            }
        }

        public void DeactivateBird()
        {
            clicked = false;
        }

        private void OnTriggerEnter(Collider collider)
        {
            if (collider.gameObject.name == "Right Controller Parent" || collider.gameObject.name == "Left Controller Parent")
            {
                nearBird = true;
                parentController = GameObject.Find(collider.gameObject.name);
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
        private Vector3 newPos, newRot;
        private bool onTarget = false;
        private Collider collider;
        private Rigidbody rigidBody;
        private int i = 0;
        private Material targetMat;
        private Material birdMat;
        private Material targetObjMaterial;

        void Start()
        {
            birdMat = gameObject.GetComponent<MeshRenderer>().material;
            targetMat = GameObject.Find("TargetMat").GetComponent<MeshRenderer>().material;
            targetObjMaterial = GameObject.Find("OriginalMaterial").GetComponent<MeshRenderer>().material;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.name == "BirdTarget1" || collision.gameObject.name == "BirdTarget2" || collision.gameObject.name == "BirdTarget3" || collision.gameObject.name == "BirdTarget4" || collision.gameObject.name == "BirdTarget5")
            {
                float x = collision.gameObject.transform.position.x;
                float y = collision.gameObject.transform.position.y;
                float z = collision.gameObject.transform.position.z;
                newPos = new Vector3(x, y, z - 1f);
                newRot = new Vector3(270, 180, 90);

                rigidBody = gameObject.GetComponent<Rigidbody>();

                Destroy(gameObject.GetComponent<DestroyOnDistance>());

                rigidBody.useGravity = false;
                gameObject.GetComponent<ParticleSystem>().Stop();
                Vector3 zero = new Vector3(0, 0, 0);
                rigidBody.velocity = zero;
                gameObject.transform.position = newPos;
                Quaternion q = Quaternion.Euler(newRot);
                gameObject.transform.rotation = q;
                rigidBody.rotation = q;
                gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                collider = collision.gameObject.GetComponent<CapsuleCollider>();
                collider.enabled = false;
                if (birdMat.ToString().Substring(0, 10) == targetMat.ToString().Substring(0, 10))
                {
                    collider.gameObject.GetComponent<MeshRenderer>().material = targetMat;
                }
                gameObject.transform.parent = GameObject.Find("Gradient").transform.parent;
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
            if (onTarget && num > 0.01f)
            {
                gameObject.AddComponent<DestroyOnDistance>();
                onTarget = false;
                i = 0;
                collider.enabled = true;
                rigidBody.detectCollisions = true;
                collider.gameObject.GetComponent<MeshRenderer>().material = targetObjMaterial;
                rigidBody.constraints = RigidbodyConstraints.None;
                rigidBody.useGravity = true;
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