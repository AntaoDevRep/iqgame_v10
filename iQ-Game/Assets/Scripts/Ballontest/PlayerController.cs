using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    float moveHorizontal;
    public MyReceiver myreceiver;
    // Use this for initialization
    void Start()
    {

        ////Debug.Log("Time.time" + Time.time);
        ////Debug.Log("Time.deltaTime" + Time.deltaTime);
        ////Debug.Log("Time.fixedDeltaTime" + Time.fixedDeltaTime);
        myreceiver.DataReceiver_Initialization();

        moveHorizontal = 1.0f;

    }

    // Update is called once per frame
    void Update()
    {
        myreceiver.GetThorsisSole1Data();
        //Debug.Log("Time.deltaTime" + Time.deltaTime);
        //Debug.Log("Time.fixedDeltaTime" + Time.fixedDeltaTime);
    }

    void FixedUpdate()
    {




        //Debug.Log("Time.deltaTime" + Time.deltaTime);
        //Debug.Log("Time.fixedDeltaTime" + Time.fixedDeltaTime);

        //float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        //float moveVertical = -1.0f + myreceiver.SoledataSaver.GetRightFrontAverageValue / 2048.0f;

        Vector3 movement = new Vector3(moveHorizontal, moveVertical, 0.0f);
        Rigidbody2D rid_player = this.GetComponent<Rigidbody2D>();
        rid_player.velocity = movement * speed;





    }



    public void OnCollisionEnter2D(Collision2D coll)
    {
        moveHorizontal = 0.0f;
        //Debug.Log("moveHorizontal = 0.0f");
    }

    public void OnCollisionExit2D(Collision2D coll)
    {
        moveHorizontal = 1.0f;
        //Debug.Log("moveHorizontal = 1.0f");

    }
}
