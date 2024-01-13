using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushTheButton : MonoBehaviour
{
    public GameObject PushOffset;
    float unPushed;
    public Animator FinalDoor;
    public AudioSource Sound;

    // Start is called before the first frame update
    void Start()
    {
        unPushed = PushOffset.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        if(PushOffset.transform.position.y < unPushed)
        {
            FinalDoor.SetBool("open", true);
            Sound.Play();
        }
    }
}
