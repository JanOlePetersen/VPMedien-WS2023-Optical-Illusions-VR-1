using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class OpenMeshDoor : MonoBehaviour
{
    public InputActionReference toggleReference = null;

    public GameObject Door;

    public Material green;
    private bool used = false;
    int i = 0;
    public AudioSource Sound;

    void Update()
    {
        if (!used) {
            var m_target1 = GameObject.Find("Target1").GetComponent<MeshRenderer>().materials;
            var m_target2 = GameObject.Find("Target2").GetComponent<MeshRenderer>().materials;
            var m_target3 = GameObject.Find("Target3").GetComponent<MeshRenderer>().materials;
            var greenStr = green.ToString().Substring(0, 21);
            if (m_target1[1].ToString().Substring(0, 21) == greenStr && m_target2[1].ToString().Substring(0, 21) == greenStr && m_target3[1].ToString().Substring(0, 21) == greenStr)
            {
                if (i == 0)   Sound.Play();
                Open();
            }
        }
        
    }

    void Open()
    {
        Door.transform.Rotate(new Vector3(0.0f, -1.15f, 0.0f));
        i++;
        if (i >= 125) {
            used = true;
        }
    }
}