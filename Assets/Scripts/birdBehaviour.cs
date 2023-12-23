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
        static bool clicked = false;
        static bool nearBird = false;

        void Update()
        {
            if (clicked && nearBird)
            {
                controller = GameObject.Find("Right Controller");
                cloned = Instantiate(gameObject);
                cloned.AddComponent<Colliding>();
                cloned.AddComponent<DestroyOnDistance>();
                Destroy(cloned.GetComponent<CloneBird>());
                cloned.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
                cloned.GetComponent<Rigidbody>().useGravity = true;
                cloned.GetComponent<XRGrabInteractable>().trackPosition = true;
                cloned.GetComponent<XRGrabInteractable>().trackRotation = true;
                
                Vector3 offset = new Vector3(0, 0, 0.1f);
                cloned.transform.position = controller.transform.position + offset;
                cloned.transform.rotation = controller.transform.rotation;
                
                ForceSelect(cloned.GetComponent<XRGrabInteractable>());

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
            if (collider.GetType() == typeof(CapsuleCollider))
            {
                Destroy(gameObject);
            }
        }
    }
}