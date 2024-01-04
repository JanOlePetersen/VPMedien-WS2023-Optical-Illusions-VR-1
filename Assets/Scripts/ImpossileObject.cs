using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class ImpossileObject : MonoBehaviour
{
    private bool done;
    public Vector3 destinationRotation;
    public GameObject projection;
    public Animator anim;

	
    // Start is called before the first frame update
    void Start()
    {
        done = false;
        anim.SetBool("open", false);
    }

    // Update is called once per frame
    void Update()
    {
	//mit math.round ggf grenzwerte erhöhen damit nicht auf kommastelle genau sein muss, testen
        if(gameObject.transform.rotation.x == destinationRotation.x && gameObject.transform.rotation.y == destinationRotation.y && gameObject.transform.rotation.z == destinationRotation.z)
	    {
		    done = true;
		    projection.SetActive(false);
            anim.SetBool("open", true);
	    }

    }

}
