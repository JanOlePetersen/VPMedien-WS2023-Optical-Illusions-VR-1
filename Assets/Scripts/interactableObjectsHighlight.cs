using UnityEngine;

namespace ShowInteractables
{
    public class Colliding : MonoBehaviour {
        ParticleSystem mySystem;

        public GameObject light;

        void Start ()
        {
            //Fetch the Material from the Renderer of the GameObject
            mySystem = gameObject.GetComponent<ParticleSystem>();
            mySystem.Stop();
            
        }

        private void OnTriggerEnter (Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                mySystem.Stop();
                light.SetActive(true);
            } else if (collider.GetType() == typeof(CapsuleCollider)) {
                mySystem.Play();
                light.SetActive(false);
            }
        }

        private void OnTriggerExit (Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                mySystem.Play();
                light.SetActive(false);
            } else if (collider.GetType() == typeof(CapsuleCollider)) {
                mySystem.Stop();
            }
        }
    }
}