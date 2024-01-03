using UnityEngine;

namespace ShowInteractables
{
    public class Colliding : MonoBehaviour
    {
        ParticleSystem mySystem;

        public Light light;
        public float offset;
        GameObject bLight = null;

        void Start()
        {
            //Fetch the Material from the Renderer of the GameObject
            mySystem = gameObject.GetComponent<ParticleSystem>();
            mySystem.Stop();
            if (light == null)
            {
                bLight = new GameObject("backupLight");
                light = bLight.AddComponent<Light>();
                light.color = Color.green;
                light.transform.parent = gameObject.transform;
                light.intensity = 0.1f;
                light.range = 0.2f;
                light.transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
            }
            light.enabled = false;
        }

        private void OnTriggerEnter(Collider collider)
        {
            if (collider.GetType() == typeof(SphereCollider))
            {
                mySystem.Stop();
                light.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + offset, gameObject.transform.position.z);
                light.enabled = true;
            }
            else if (collider.GetType() == typeof(CapsuleCollider))
            {
                mySystem.Play();
                light.enabled = false;
            }
        }

        private void OnTriggerExit(Collider collider)
        {
            if (collider.GetType() == typeof(SphereCollider))
            {
                light.enabled = false;
            }
            else if (collider.GetType() == typeof(CapsuleCollider))
            {
                mySystem.Stop();
                light.enabled = false;
            }
        }
    }
}