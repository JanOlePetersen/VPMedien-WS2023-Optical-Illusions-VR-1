using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using ShowInteractables;

/// <summary>
/// An interactable knob that follows the rotation of the interactor
/// </summary>
public class RotateDoorWheel : XRBaseInteractable
{
    private GameObject controller;
    private float oldX, oldY, oldZ;
    private Material defaultMat;
    public GameObject interactable;
    private bool right = false;
    public bool useYZ = true;
    private int i;

    void Start()
    {
        defaultMat = interactable.GetComponent<MeshRenderer>().material;
        int i = 0;
    }

    void Rotate(float angleZ)
    {
        gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, angleZ);

        if (angleZ <= 100) {
            EndRotation(-150f);
        }

        oldX = controller.transform.position.x;
        oldY = controller.transform.position.y;
        oldZ = controller.transform.position.z;
    }


    void EndRotation(float angleZ)
    {
        gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, angleZ);
        Destroy(gameObject.GetComponent<RotateDoorWheel>());
        Destroy(interactable.GetComponent<Colliding>());
        interactable.GetComponent<MeshRenderer>().material = defaultMat;
        interactable.GetComponent<ParticleSystem>().Stop();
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
        if (i == 1)
        {
            i = 0;
            if (oldZ > controller.transform.position.z)
            {
                //loft or right
            }
        }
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
        i = 1;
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
}