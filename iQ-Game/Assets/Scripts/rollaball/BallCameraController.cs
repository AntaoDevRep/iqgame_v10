using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallCameraController : MonoBehaviour {

    public GameObject player;

    private Vector3 offset;

	// Use this for initialization
	void Start () {
        offset = transform.position - player.transform.position;

    }

    // LateUpdate is called after everyting are updated
    void LateUpdate () {
        transform.position = player.transform.position + offset;
    }
}
