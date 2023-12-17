using UnityEngine;

namespace ShowInteractables
{
    public class Colliding : MonoBehaviour {
        ParticleSystem mySystem;

        void Start()
        {
            //Fetch the Material from the Renderer of the GameObject
            mySystem = gameObject.GetComponent<ParticleSystem>();
            mySystem.Stop();
            
        }

        private void OnTriggerEnter(Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                mySystem.Stop();
            } else if (collider.GetType() == typeof(CapsuleCollider)) {
                mySystem.Play();
            }
        }

        private void OnTriggerExit(Collider collider) {
            if (collider.GetType() == typeof(SphereCollider)) {
                mySystem.Play();
            } else if (collider.GetType() == typeof(CapsuleCollider)) {
                mySystem.Stop();
            }
        }
    }
}