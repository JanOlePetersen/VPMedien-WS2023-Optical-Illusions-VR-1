using UnityEngine;
public class ChangeScale : MonoBehaviour {
    private Vector3 defScale = new Vector3(0.119f, 27.84f, 12.84f);

    public void setScale() {
        gameObject.transform.localScale = defScale;
    }
}