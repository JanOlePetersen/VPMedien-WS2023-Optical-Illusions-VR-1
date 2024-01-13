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
    public GameObject Door1;
    public GameObject Door2;
    private int i = 0;
    private int j = 0;
    private int k = 0;
    public AudioSource Sound;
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
        if (Lever1.transform.eulerAngles.z >= targetRotation && i <= 55)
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
            Destroy(GameObject.Find("LeverRotator1").GetComponent<RotateLever>());
            Lever1.GetComponent<MeshRenderer>().material = LeverMat;
            Lever1.GetComponent<ParticleSystem>().Stop();
            Sound.Play();
        }

        if (Lever2.transform.eulerAngles.z >= targetRotation && j <= 55)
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
            Destroy(GameObject.Find("LeverRotator2").GetComponent<RotateLever>());
            Lever2.GetComponent<MeshRenderer>().material = LeverMat;
            Lever2.GetComponent<ParticleSystem>().Stop();
            Sound.Play();
        }

        if (L1Active && i <= 55) {
            OpenDoor(Door1, 1.0f);
            i++;
        }
        if (L2Active &&  j <= 55) {
            OpenDoor(Door2, -1.5f);
            j++;
        }

        /*if (L1Active && L2Active && k <= 55)//und active scene MainRoom
        {
            OpenAirlock();
            k++;
        }*/
    }

    private void OpenDoor(GameObject Door, float multiplyer) {
        Door.transform.Rotate(0.0f, 1.5f * multiplyer, 0.0f);
    }

    private void OpenAirlock(GameObject upperPart, GameObject LowerPart) {
        upperPart.transform.Rotate(0.0f, 0.0f, 1.0f);
        upperPart.transform.Rotate(0.0f, 0.0f, -1.0f);
    }
}
