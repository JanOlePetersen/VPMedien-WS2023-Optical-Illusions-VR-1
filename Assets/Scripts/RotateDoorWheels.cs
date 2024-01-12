using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using ShowInteractables;

/// <summary>
/// An interactable knob that follows the rotation of the interactor
/// </summary>
namespace DoorRotation
{
    public class RotateDoorWheel : XRBaseInteractable
    {
        private GameObject controller;
        private float oldX, oldY, oldZ;
        private Material defaultMat;
        private bool right = false;
        public bool useYZ = true;
        public GameObject interactor;
        public GameObject Door;
        private bool openDoor = false;
        private int i = 0;

        void Start()
        {
            defaultMat = interactor.GetComponent<MeshRenderer>().material;
        }

        void Rotate(float angleZ)
        {
            angleZ = angleZ;
            gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, angleZ);

            if (angleZ >= 100 && angleZ < 110)
            {
                EndRotation(100f);
            }

            if (!useYZ)
            {
                oldX = controller.transform.position.x;
            }
            else
            {
                oldZ = controller.transform.position.z;
            }
            oldY = controller.transform.position.y;
        }


        void EndRotation(float angleZ)
        {
            gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
            gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, angleZ);
            Destroy(gameObject.GetComponent<RotateDoorWheel>());
            Destroy(interactor.GetComponent<Colliding>());
            interactor.GetComponent<MeshRenderer>().material = defaultMat;
            interactor.GetComponent<ParticleSystem>().Stop();
            openDoor = true;
        }


        /// <inheritdoc />
        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.ProcessInteractable(updatePhase);

            if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic)
            {
                if (isSelected)
                {
                    UpdateRotation();
                }
            }
        }

        void UpdateRotation(bool freshCheck = false)
        {
            float y = controller.transform.position.y - oldY;
            if (useYZ)
            {
                float z = controller.transform.position.z - oldZ;
                if ((y > 0 && !right) || (y < 0 && right))
                {
                    y = -y;
                }
                if ((z > 0 && !right) || z < 0 && right)
                {
                    z = -z;
                }
                float angleZ = (z * 180 + y * 180) + gameObject.transform.localEulerAngles.z;
                Rotate(angleZ);
            }
            else
            {
                float x = controller.transform.position.x - oldX;
                if ((x > 0 && !right) || (x < 0 && right))
                {
                    x = -x;
                }
                if ((y > 0 && !right) || y < 0 && right)
                {
                    y = -y;
                }
                float angleZ = (y * 180 + x * 180) + gameObject.transform.localEulerAngles.z;
                Rotate(angleZ);
            }
        }

        private void OnTriggerEnter(Collider collider)
        {
            if (collider.gameObject.name == "Right Controller Parent" || collider.gameObject.name == "Left Controller Parent")
            {
                controller = GameObject.Find(collider.gameObject.name);
                if (!useYZ)
                {
                    oldX = controller.transform.position.x;
                }
                else
                {
                    oldZ = controller.transform.position.z;
                }
                oldY = controller.transform.position.y;
            }
        }

        void Update()
        {
            if (openDoor && i <= 55)
            {
                /*toggleReference.action.started += */
                Door.transform.Rotate(new Vector3(0.0f, -1.0f, 0.0f));
                i++;
            }
        }
    }
}
