using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ColorIllusionCorrect : MonoBehaviour
{
    public Material targetMat;
    public Material green;
    public Light light;
    public Material activeCableColor;
    public GameObject cable;
    public GameObject t_light;
    private int i = 0;
    private bool used = false;
    public GameObject Door;
    public GameObject AirLockCable;
    public AudioSource Sound;

    void Update()
    {

        var m_target1 = GameObject.Find("BirdTarget1").GetComponent<MeshRenderer>().material;
        var m_target2 = GameObject.Find("BirdTarget2").GetComponent<MeshRenderer>().material;
        var m_target3 = GameObject.Find("BirdTarget3").GetComponent<MeshRenderer>().material;
        var m_target4 = GameObject.Find("BirdTarget4").GetComponent<MeshRenderer>().material;
        var m_target5 = GameObject.Find("BirdTarget5").GetComponent<MeshRenderer>().material;
        var s_targetMat = targetMat.ToString().Substring(0, 10);
        
        if (!used)
        {
            if (m_target1.ToString().Substring(0, 10) == s_targetMat &&
                m_target2.ToString().Substring(0, 10) == s_targetMat &&
                m_target3.ToString().Substring(0, 10) == s_targetMat &&
                m_target4.ToString().Substring(0, 10) == s_targetMat &&
                m_target5.ToString().Substring(0, 10) == s_targetMat)
            {
                var materials = t_light.GetComponent<MeshRenderer>().materials;
                materials[1] = green;
                t_light.GetComponent<MeshRenderer>().materials = materials;
                cable.GetComponent<MeshRenderer>().material = activeCableColor;
                light.color = Color.green;
                Open();
            }
        }
        
    }

    void Open()
    {
        Door.transform.position = new Vector3(Door.transform.position.x, Door.transform.position.y - 0.04f, Door.transform.position.z);
        i++;
        if (i >= 55)
        {
            used = true;
            AirLockCable.GetComponent<MeshRenderer>().enabled = true;
        }
        if (i == 1)
        {
            Sound.Play();
        }
    }
}
