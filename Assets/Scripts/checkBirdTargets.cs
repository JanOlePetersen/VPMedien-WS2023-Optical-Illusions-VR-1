using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ShowInteractables;
using UnityEngine.XR.Interaction.Toolkit;


public class CheckTargets : MonoBehaviour
{
    int i = 0;
    public Material baseTargetMat;
    void Update()
    {
        i++;
        //if (i >= 5)
        {
            i = 0;

            var targets = GameObject.FindGameObjectsWithTag("BirdTarget");
            float[] num = new float[targets.Length * 5];

            var instanciatedBirds = GameObject.FindGameObjectsWithTag("ClonedBird");

            if (instanciatedBirds != null && instanciatedBirds.Length > 0)
            {
                for (var i = 0; i < targets.Length; i++)
                {
                    bool isFree = true;
                    Vector3 target = new Vector3(targets[i].transform.position.x, targets[i].transform.position.y, targets[i].transform.position.z - 1f);
                    for (var k = 0; k < instanciatedBirds.Length - 1 || !isFree; k++)
                    {
                        if (instanciatedBirds[k] != null)
                        {
                            Vector3 diff = instanciatedBirds[k].transform.position - target;
                            num[i] = System.Math.Abs(diff.x) + System.Math.Abs(diff.y) + System.Math.Abs(diff.z);
                            if (num[i] <= 0.01f)
                            {
                                isFree = false;
                            }
                        }
                    }
                    if (isFree)
                    {
                        targets[i].GetComponent<CapsuleCollider>().enabled = true;
                        targets[i].GetComponent<MeshRenderer>().material = baseTargetMat;
                    }
                }
            }
        }
    }
}