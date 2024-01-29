using UnityEngine;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;

    public class ChangeLight : MonoBehaviour {
        public Material green;
        public Light light;
        public Material activeCableColor;
        public GameObject cable;
        private void OnCollisionEnter (Collision collision) {
            if (collision.gameObject.name == "GoalObject1" || collision.gameObject.name ==  "GoalObject2" || collision.gameObject.name ==  "GoalObject3") {
                var materials = gameObject.GetComponent<MeshRenderer>().materials;
                materials[1] = green;
                gameObject.GetComponent<MeshRenderer>().materials = materials;
                cable.GetComponent<MeshRenderer>().material = activeCableColor;
                light.color = Color.green; 
            }
        }
    }
