using UnityEngine;

namespace ShowInteractables {
    public class Colliding : MonoBehaviour
    {
        ParticleSystem mySystem;
        
        private Material material;
        public Material emisisonMaterial;
        public AudioSource Sound;

        void Start()
        {
            //Fetch the Material from the Renderer of the GameObject
            mySystem = gameObject.GetComponent<ParticleSystem>();
            mySystem.Stop();
            Renderer renderer = gameObject.GetComponent<Renderer>();
            material = renderer.material;
        }

        private void OnTriggerEnter(Collider collider)
        {
            if (collider.GetType() == typeof(SphereCollider) && (collider.gameObject.name == "Left Controller Parent" || collider.gameObject.name == "Right Controller Parent"))
            {
                mySystem.Stop();
                gameObject.GetComponent<MeshRenderer>().material = emisisonMaterial;
            }
            else if (collider.GetType() == typeof(CapsuleCollider) && collider.gameObject.name == "Right Controller Capsule")
            {
                mySystem.Play();
                gameObject.GetComponent<MeshRenderer>().material = material;
            }
        }

        private void OnTriggerExit(Collider collider)
        {
            if (collider.GetType() == typeof(SphereCollider) && (collider.gameObject.name == "Left Controller Parent" || collider.gameObject.name == "Right Controller Parent"))
            {
                gameObject.GetComponent<MeshRenderer>().material = material;
                mySystem.Play();
            }
            else if (collider.GetType() == typeof(CapsuleCollider) && collider.gameObject.name == "Right Controller Capsule")
            {
                mySystem.Stop();
            }
        }

        public void PlaySound()
        {
            Sound.Play();
        }
    }
}