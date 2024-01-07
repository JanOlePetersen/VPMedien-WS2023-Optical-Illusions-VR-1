using UnityEngine;

namespace ShowInteractables
{
    public class Colliding : MonoBehaviour
    {
        ParticleSystem mySystem;

        GameObject bLight = null;

        private Material material;
        public Material emisisonMaterial;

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
            if (collider.GetType() == typeof(SphereCollider))
            {
                mySystem.Stop();
                gameObject.GetComponent<MeshRenderer>().material = emisisonMaterial;
            }
            else if (collider.GetType() == typeof(CapsuleCollider))
            {
                mySystem.Play();
                gameObject.GetComponent<MeshRenderer>().material = material;
            }
        }

        private void OnTriggerExit(Collider collider)
        {
            if (collider.GetType() == typeof(SphereCollider))
            {
                gameObject.GetComponent<MeshRenderer>().material = material;
                mySystem.Play();
            }
            else if (collider.GetType() == typeof(CapsuleCollider))
            {
                mySystem.Stop();
            }
        }
    }
}