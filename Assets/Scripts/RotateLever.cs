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
    private float oldZ = 0f;

    void Start()
    {
        defaultMat = interactable.GetComponent<MeshRenderer>().material;
    }

    void Rotate(float angleZ)
    {
        if (angleZ < 0)
        {
            angleZ = -angleZ;
        }

        if (angleZ < 200)
        {
            if (gameObject.transform.localEulerAngles.z < -10)
            {
                gameObject.transform.localEulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, 1);
            }
            else
            {
                if (angleZ > oldZ + 20) {
                    gameObject.transform.localEulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, oldZ + 20);
                } else if (gameObject.transform.eulerAngles.z < 0) {
                    gameObject.transform.localEulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, 30);
                } else {
                    gameObject.transform.localEulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, angleZ);
                    
                }
                oldZ = angleZ;
            }

            if (angleZ >= 170)
            {
                Sound.Play();
                EndRotation(170f);
            }
        }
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
        float angleZ;

        if (controller.transform.position.y - oldY < 0) {
            angleZ = (-(controller.transform.position.y - oldY) * 240) + gameObject.transform.localEulerAngles.z;
        }  else {
            angleZ = ((controller.transform.position.y - oldY) * 240) + gameObject.transform.localEulerAngles.z;
        }
        oldY = controller.transform.position.y;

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