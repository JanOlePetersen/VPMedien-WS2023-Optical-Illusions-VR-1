using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

namespace ColorIllusionBehaviour
{
    public class CloneBird : MonoBehaviour {
        GameObject cloned, controller; 
        private bool nearBird;
        static bool clicked;
        private XRBaseInteractable interactor = null;

        private void Awake ()
        {
            interactor = GetComponent<XRBaseInteractable>();
            nearBird = false;
            clicked = false;
        }

        void Update () {
            if (nearBird && clicked) {
                controller = GameObject.Find ("Right Controller");
                cloned = Instantiate(gameObject);
                cloned.AddComponent<Colliding>();
                Destroy(cloned.GetComponent<XRGrabInteractable>());
                cloned.AddComponent<destroyOnDistance>();
                Destroy(cloned.GetComponent<CloneBird>());

                Vector3 offset = new Vector3(0, 0, 0.1f);
                cloned.transform.position = controller.transform.position + offset;
                cloned.transform.rotation = controller.transform.rotation;
                clicked = false;
                cloned.AddComponent<XRGrabInteractable>();
            }
        }

        public void ActivateBird () {
            clicked = true;
        }

        public void DeactivateBird () {
            clicked = false;
        }

        private void OnTriggerEnter (Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                nearBird = true;
            }
        }

        private void OnTriggerExit (Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                nearBird = false;
            }
        }
    }

    public class destroyOnDistance : MonoBehaviour {
        private void OnTriggerExit (Collider collider) {
            if (collider.GetType() == typeof(CapsuleCollider)) {
                Destroy(gameObject);
            }
        }
    }
}