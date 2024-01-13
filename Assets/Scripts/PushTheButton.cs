using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushTheButton : MonoBehaviour
{
    public GameObject PushOffset;
    float unPushed = 0f;
    public Animator FinalDoor;
    public AudioSource Sound;


    // Update is called once per frame
    void Update()
    {
        Debug.Log(PushOffset.transform.position.y + " " + unPushed);
        if(PushOffset.transform.position.y < 1.04f)
        {
            if (unPushed == 1)
            {
                FinalDoor.SetBool("open", true);
                Sound.Play();
            }
            unPushed++;
        }
    }
}
