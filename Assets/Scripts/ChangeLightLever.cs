using UnityEngine;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;

    public class ChangeLightLever : MonoBehaviour {
        public Material green;
        public Material activeCableColor;
        public GameObject cable;
        public GameObject lightElem1;
        public GameObject lightElem2;
        private void OnCollisionEnter (Collision collision) {
            if (collision.gameObject.name == "ControlLightRed") {
                var materials = lightElem1.GetComponent<MeshRenderer>().materials;
                materials[1] = green;
                lightElem1.GetComponent<MeshRenderer>().materials = materials;
                lightElem2.GetComponent<MeshRenderer>().materials = materials;
                cable.GetComponent<MeshRenderer>().material = activeCableColor;
                gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
            }
        }
    }
