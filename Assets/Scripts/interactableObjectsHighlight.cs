using UnityEngine;

namespace ShowInteractables
{
    public class Colliding : MonoBehaviour
    {
        ParticleSystem mySystem;

        public Light light;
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
                Debug.Log(light);
            }
            light.enabled = false;
        }

        private void OnTriggerEnter(Collider collider)
        {
            if (collider.GetType() == typeof(SphereCollider))
            {
                mySystem.Stop();
                light.transform.localPosition = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 0.2f, gameObject.transform.position.z);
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
                mySystem.Play();
                light.enabled = false;
            }
            else if (collider.GetType() == typeof(CapsuleCollider))
            {
                mySystem.Stop();
            }
        }
    }
}