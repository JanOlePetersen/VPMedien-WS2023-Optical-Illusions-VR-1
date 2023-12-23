using UnityEngine;

namespace ShowInteractables
{
    public class Colliding : MonoBehaviour {
        ParticleSystem mySystem;

        public Light light;

        void Start ()
        {
            //Fetch the Material from the Renderer of the GameObject
            mySystem = gameObject.GetComponent<ParticleSystem>();
            mySystem.Stop();
            light.enabled = false;
        }

        private void OnTriggerEnter (Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                mySystem.Stop();
                light.enabled = true;
            } else if (collider.GetType() == typeof(CapsuleCollider)) {
                mySystem.Play();
                light.enabled = false;
            }
        }

        private void OnTriggerExit (Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                mySystem.Play();
                light.enabled = false;
            } else if (collider.GetType() == typeof(CapsuleCollider)) {
                mySystem.Stop();
            }
        }
    }
}