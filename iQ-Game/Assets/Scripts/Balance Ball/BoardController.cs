using UnityEngine;

public class BoardController : MonoBehaviour
{

    public float rotationSpeed;
    public float maxRotation;
    public GameObject ball;
    private Rigidbody ballRb;
    public float ballMovingSpeed;
    public Vector3 ballMovingForce;
    // Use this for initialization
    void Start()
    {
        ballRb = ball.GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update()
    {

    }

    // physical update
    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        transform.Rotate(moveVertical * rotationSpeed, 0, 0);
        transform.Rotate(0, 0, moveHorizontal * rotationSpeed);
        Vector3 rotation = this.gameObject.transform.localRotation.eulerAngles;
        rotation.y = 0;
        this.gameObject.transform.localRotation = Quaternion.Euler(rotation);

        ////Debug.Log("moveHorizontal " + moveHorizontal + "  moveVertical " + moveVertical);

        //Vector3 movement = new Vector3(-transform.localRotation.z, 0.0f, transform.localRotation.x);


        //ballRb.AddForce(movement * ballMovingSpeed);

        //Vector3 rotation = this.gameObject.transform.localRotation.eulerAngles;


        //rotation.x += moveVertical * rotationSpeed;
        ////Debug.Log("x rotating " + rotation.x);

        //if (rotation.x >= maxRotation)
        //{
        //    rotation.x = maxRotation;
        //    //Debug.Log("x max " + rotation.x);

        //}
        //else if (rotation.x <= -maxRotation)
        //{
        //    rotation.x = -maxRotation;
        //    //Debug.Log("x min " + rotation.x);
        //}



        //rotation.z += moveHorizontal * rotationSpeed;
        ////Debug.Log("z rotating " + rotation.z);

        //if (rotation.z >= maxRotation)
        //{
        //    rotation.z = maxRotation;
        //    //Debug.Log("z max " + rotation.z);
        //}
        //else if (rotation.z <= -maxRotation)
        //{
        //    rotation.z = -maxRotation;
        //    //Debug.Log("z min " + rotation.z);
        //}

        ////Debug.Log(rotation);

        //this.gameObject.transform.localRotation = Quaternion.Euler(rotation);
    }
}
