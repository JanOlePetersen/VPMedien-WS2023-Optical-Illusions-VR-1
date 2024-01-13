using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class ImpossileObject : MonoBehaviour
{
    private bool done;
    public Vector3 destinationRotation = new Vector3(-170, 90, 43);
    public GameObject projection;
    public GameObject redGlass;
    public float timeToTurn = 5;


    // Start is called before the first frame update
    void Start()
    {
        done = false;
        redGlass.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float IOX = Mathf.Round(gameObject.transform.rotation.x * 360) % 360;
        float IOY = Mathf.Round(gameObject.transform.rotation.y * 360) % 360;
        float IOZ = Mathf.Round(gameObject.transform.rotation.z * 360) % 360;

        if (IOX < 0) { IOX = IOX + 360; }
        if (IOY < 0) { IOY = IOY + 360; }
        if (IOZ < 0) { IOZ = IOZ + 360; }

        if (IOX >= destinationRotation.x - 5 && IOX <= destinationRotation.x + 5 && IOY >= destinationRotation.y - 5 && IOY <= destinationRotation.y + 5 && IOZ >= destinationRotation.z - 5 && IOZ <= destinationRotation.z + 5)
        {
            done = true;
            StartCoroutine(Turn());
            redGlass.SetActive(true);
        }

    }
    private IEnumerator Turn()
    {
        float timeElapsed = 0;
        Quaternion currentRotation = transform.rotation;
        Quaternion newRotation = Quaternion.Euler(0f, 45f, 0f);

        while (timeElapsed < timeToTurn)
        {
            projection.transform.rotation = Quaternion.Lerp(currentRotation, newRotation, timeElapsed / timeToTurn);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
    }


}
