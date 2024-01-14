using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using ShowInteractables;

/// <summary>
/// An interactable knob that follows the rotation of the interactor
/// </summary>
public class RotateLever : XRBaseInteractable
{
    private GameObject controller;
    private float oldY;
    private Material defaultMat;
    public GameObject interactable;
    private Vector3 leverRotation = new Vector3(0, 0, 30);
    public AudioSource Sound;

    void Start()
    {
        defaultMat = interactable.GetComponent<MeshRenderer>().material;
    }

    void Rotate(float angleZ)
    {
        if (angleZ < 0)
        {
            angleZ = 0;
        }
        Debug.Log(angleZ);
        if (angleZ < 200)
        {
            if (gameObject.transform.localEulerAngles.z < -110) {
                gameObject.transform.localEulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, -110);
            } else {
                gameObject.transform.localEulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, angleZ);
            }
            Sound.Play();
            if (angleZ >= 170)
            {
                EndRotation(170f);
            }
        }
        oldY = controller.transform.position.y;
        interactable.transform.localEulerAngles = leverRotation;
    }


    void EndRotation(float angleZ)
    {
        gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, angleZ);
        Destroy(gameObject.GetComponent<RotateLever>());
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
        float z = ((controller.transform.position.y - oldY) * 240);
        float angleZ;
        if (z > 0)
        {
            angleZ = ((controller.transform.position.y - oldY) * 240) + gameObject.transform.localEulerAngles.z;
        }
        else
        {
            angleZ = -((controller.transform.position.y - oldY) * 240) + gameObject.transform.localEulerAngles.z;
        }

        Rotate(angleZ);
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.name == "Right Controller Parent" || collider.gameObject.name == "Left Controller Parent")
        {
            controller = GameObject.Find(collider.gameObject.name);
            oldY = controller.transform.position.y;
        }
    }
}