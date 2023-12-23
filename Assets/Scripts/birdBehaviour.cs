using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;

namespace ColorIllusionBehaviour
{
    public class CloneBird : MonoBehaviour {
        GameObject cloned, controller; 
        static bool clicked = false;

        void Update () {
            if (clicked) {
                controller = GameObject.Find ("Right Controller");
                cloned = Instantiate(gameObject);
                cloned.AddComponent<Colliding>();
                Destroy(cloned.GetComponent<XRGrabInteractable>());
                cloned.AddComponent<destroyOnDistance>();
                Destroy(cloned.GetComponent<CloneBird>());

                Vector3 offset = new Vector3(0, 0, 0.05f);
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

        private void OnTriggerExit (Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                DeactivateBird();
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