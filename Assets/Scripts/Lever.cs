using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lever : MonoBehaviour
{
    public GameObject Lever1;
    public GameObject Lever2;
    public float targetRotation;
    private bool L1Active;
    private bool L2Active;
    public GameObject Line1;
    public GameObject Line2;
    public Animator Door1;
    public Animator Door2;
    public Animator FinalDoor;

    // Start is called before the first frame update
    void Start()
    {
        L1Active = false;
        L2Active = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Lever1.transform.rotation.x >= targetRotation)
        {
            L1Active = true;
            Line1.GetComponent<Renderer>().material.SetColor("_Color", Color.green);
            Door1.SetBool("open", true);
        }

        if (Lever2.transform.rotation.x >= targetRotation)
        {
            L2Active = true;
            Line2.GetComponent<Renderer>().material.SetColor("_Color", Color.green);
            Door2.SetBool("open", true);
        }

        if (L1Active && L2Active)
        {
            FinalDoor.SetBool("open", true);
        }
    }
}
