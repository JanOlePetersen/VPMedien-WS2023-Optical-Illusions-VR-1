using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public GameObject Show1;
    public GameObject Show2;
    public GameObject Show3;
    public GameObject Show4;
    public GameObject Show5;
    public GameObject Remove1;
    public GameObject Remove2;
    public GameObject Remove3;
    public GameObject Remove4;
    public GameObject Remove5;


    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.name == "Main Camera")
        {
            if (Show1 != null) Show1.SetActive(true);
            if (Show2 != null) Show2.SetActive(true);
            if (Show3 != null) Show3.SetActive(true);
            if (Show4 != null) Show4.SetActive(true);
            if (Show5 != null) Show5.SetActive(true);
            if (Remove1 != null) Remove1.SetActive(false);
            if (Remove2 != null) Remove2.SetActive(false);
            if (Remove3 != null) Remove3.SetActive(false);
            if (Remove4 != null) Remove4.SetActive(false);
            if (Remove5 != null) Remove5.SetActive(false);
        }
    }

}
