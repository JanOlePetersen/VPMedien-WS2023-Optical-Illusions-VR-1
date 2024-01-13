using System;
using UnityEngine;
using UnityEngine.Events;
public class KeepRotation : MonoBehaviour {
    private Vector3 rotation;

    void Start () {
        rotation = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, gameObject.transform.eulerAngles.z);

    }

    void Update () {
        updateRotation(rotation.x, rotation.y, rotation.z);
    }

    void updateRotation (float  x, float y, float  z) {
        x += gameObject.transform.eulerAngles.x;
        y += gameObject.transform.eulerAngles.y;
        z += gameObject.transform.eulerAngles.z;
        rotation = new Vector3 (x, y, z);
    }
}