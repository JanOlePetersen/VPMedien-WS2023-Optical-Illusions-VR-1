using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ShowInteractables;

public class Lever : MonoBehaviour
{
    public GameObject Lever1;
    public Material LeverMat;
    public GameObject Lever2;
    public float targetRotation;
    private bool L1Active;
    private bool L2Active;
    //public GameObject Line1;
    //public GameObject Line2;
    public GameObject Light1Red;
    public GameObject Light1Green;
    public GameObject Light2Red;
    public GameObject Light2Green;
    public Animator Door1;
    public Animator Door2;
    //public Animator FinalDoor;

    // Start is called before the first frame update
    void Start()
    {
        L1Active = false;
        L2Active = false;
        Light1Green.SetActive(false);
        Light2Green.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Lever1.transform.rotation.z >= targetRotation)
        {
            L1Active = true;
            //Line1.GetComponent<Renderer>().material.SetColor("_Color", Color.green);
            Light1Green.SetActive(true);
            Light1Red.SetActive(false);
            //Door1.SetBool("open", true);
            Rigidbody rigidbody = GameObject.Find("LeverRotator1").GetComponent<Rigidbody>();
            rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            Quaternion q = Quaternion.Euler(new Vector3(0, 0, 200));
            rigidbody = Lever1.GetComponent<Rigidbody>();
            rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            rigidbody.rotation = q;
            Destroy(Lever1.GetComponent<Colliding>());
            Destroy(GameObject.Find("LeverRotator1").GetComponent<XRKnobZ>());
            Lever1.GetComponent<MeshRenderer>().material = LeverMat;
            Lever1.GetComponent<ParticleSystem>().Stop();
        }

        if (Lever2.transform.rotation.z >= targetRotation)
        {
            L2Active = true;
            //Line2.GetComponent<Renderer>().material.SetColor("_Color", Color.green);
            Light2Green.SetActive(true);
            Light2Red.SetActive(false);
            //Door2.SetBool("open", true);
            Rigidbody rigidbody = GameObject.Find("LeverRotator2").GetComponent<Rigidbody>();
            rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            Quaternion q = Quaternion.Euler(new Vector3(0, 0, 200));
            rigidbody = Lever2.GetComponent<Rigidbody>();
            rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            rigidbody.rotation = q;
            Destroy(Lever2.GetComponent<Colliding>());
            Destroy(GameObject.Find("LeverRotator2").GetComponent<XRKnobZ>());
            Lever2.GetComponent<MeshRenderer>().material = LeverMat;
            Lever2.GetComponent<ParticleSystem>().Stop();
        }

        /*if (L1Active && L2Active)//und active scene MainRoom
        {
            FinalDoor.SetBool("open", true);
        }*/
    }
}
