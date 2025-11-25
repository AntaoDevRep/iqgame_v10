using UnityEngine;

public class CameraController : MonoBehaviour
{

    public GameObject player;
    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        Rigidbody2D rid_camera = this.GetComponent<Rigidbody2D>();
        Vector2 vect2_camera = rid_camera.velocity;
        vect2_camera.x = player.GetComponent<Rigidbody2D>().velocity.x;
        rid_camera.velocity = vect2_camera;
    }

}
