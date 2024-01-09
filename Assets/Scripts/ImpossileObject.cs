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
    public GameObject redGlass;

	
    // Start is called before the first frame update
    void Start()
    {
        done = false;
        //anim.SetBool("open", false);
        redGlass.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float IOX = Mathf.Round(gameObject.transform.rotation.x) % 360;
        float IOY = Mathf.Round(gameObject.transform.rotation.y) % 360;
        float IOZ = Mathf.Round(gameObject.transform.rotation.z) % 360;

        if (IOX < 0) { IOX = IOX + 360; }
        if (IOY < 0) { IOY = IOY + 360; }
        if (IOZ < 0) { IOZ = IOZ + 360; }

        //mit math.round ggf grenzwerte erhöhen damit nicht auf kommastelle genau sein muss, testen
        if (IOX >= destinationRotation.x - 5 && IOX <= destinationRotation.x + 5 && IOY >= destinationRotation.y - 5 && IOY <= destinationRotation.y + 5 && IOZ >= destinationRotation.z - 5 && IOZ <= destinationRotation.z + 5)
	    {
		    done = true;
		    projection.SetActive(false);
            //anim.SetBool("open", true);

            redGlass.SetActive(true);
        }

    }

}
