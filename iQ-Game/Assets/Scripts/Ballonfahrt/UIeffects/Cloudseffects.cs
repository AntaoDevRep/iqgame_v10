using UnityEngine;
using System.Collections;

public class Cloudseffects : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update ()
    {
        float newPosition = Mathf.Repeat(Time.time * 0.2f, 0.001f);
        Vector3 position = this.transform.position;
        position.x = position.x +newPosition;
        position.y = position.y +newPosition;
        this.transform.position = position;
    }
}
