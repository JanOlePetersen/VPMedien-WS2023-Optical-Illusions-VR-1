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

    void Update()
    {

        var m_target1 = GameObject.Find("BirdTarget1").GetComponent<MeshRenderer>().materials;
        var m_target2 = GameObject.Find("BirdTarget2").GetComponent<MeshRenderer>().materials;
        var m_target3 = GameObject.Find("BirdTarget3").GetComponent<MeshRenderer>().materials;
        var m_target4 = GameObject.Find("BirdTarget4").GetComponent<MeshRenderer>().materials;
        var m_target5 = GameObject.Find("BirdTarget5").GetComponent<MeshRenderer>().materials;
        var s_targetMat = targetMat.ToString().Substring(0, 10);
        if (!used)
        {
            if (m_target1[1].ToString().Substring(0, 10) == s_targetMat &&
                m_target2[1].ToString().Substring(0, 10) == s_targetMat &&
                m_target3[1].ToString().Substring(0, 10) == s_targetMat &&
                m_target4[1].ToString().Substring(0, 10) == s_targetMat &&
                m_target5[1].ToString().Substring(0, 10) == s_targetMat)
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
        Door.transform.Rotate(new Vector3(0.0f, -100.0f, 0.0f) * Time.deltaTime);
        i++;
        if (i >= 55)
        {
            used = true;
        }
    }
}
