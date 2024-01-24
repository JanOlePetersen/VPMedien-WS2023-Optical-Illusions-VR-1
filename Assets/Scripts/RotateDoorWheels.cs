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
        private Vector3 rotation;
        private bool right = false;
        public bool useYZ = true;
        public GameObject interactor;
        public GameObject Door;
        private bool openDoor = false;
        private bool closeDoor = false;
        public float multiplyer = 1f;
        private int i;
        public AudioSource Sound;

        public GameObject Show1;
        public GameObject Show2;
        public GameObject Remove1;
        public GameObject Remove2;

        public bool switchDoor = false;
        public GameObject SwitchOut;
        public GameObject SwitchIn;

        void Start()
        {
            defaultMat = interactor.GetComponent<MeshRenderer>().material;
            rotation = new Vector3(gameObject.transform.localEulerAngles.x, gameObject.transform.localEulerAngles.y, gameObject.transform.localEulerAngles.z);
            i = 0;
            if (shortenCloseTime) {
                shorten = 100;
            }
        }
        public bool shortenCloseTime = false;
        private int shorten = 0;

        void Rotate(float angleZ)
        {
            //angleZ = angleZ;
            gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, angleZ);

            if (angleZ % 360 >= 100 && angleZ % 360 < 105)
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
            Destroy(interactor.GetComponent<Colliding>());
            interactor.GetComponent<MeshRenderer>().material = defaultMat;
            interactor.GetComponent<ParticleSystem>().Stop();
            openDoor = true;
            Sound.Play();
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
            if (openDoor && i >= 60 && collider.gameObject.name == "Main Camera")
            {
                closeDoor = true;
            }
        }

        void Update()
        {
            if (openDoor)
            {
                gameObject.transform.localEulerAngles = rotation;
                if (i <= 60)
                {
                    Door.transform.Rotate(new Vector3(0.0f, -1.0f * multiplyer, 0.0f));
                    i++;
                }
                else if (i >= 60 && switchDoor == true)
                {
                    SwitchIn.SetActive(true);
                    SwitchOut.SetActive(false);
                    switchDoor = false;
                }
            }

            if (closeDoor && i <= 260 - shorten && i >= 60)
            {
                i++;
            }
            if (closeDoor && i >= 260 - shorten && i <= 320 - shorten)
            {
                Door.transform.Rotate(new Vector3(0.0f, 1.0f * multiplyer, 0.0f));
                i++;
            }
            if (i >= 320 - shorten)
            {
                if (Show1 != null) Show1.SetActive(true);
                if (Show2 != null) Show2.SetActive(true);
                if (Remove1 != null) Remove1.SetActive(false);
                if (Remove2 != null) Remove2.SetActive(false);
                Destroy(gameObject.GetComponent<RotateDoorWheel>());
            }
        }
    }
}
