using UnityEngine;

public class BFS_CameraController : BFS_Element
{
    public bool camera_move_flag = false;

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

    }

    /// <summary>
    /// move the camera from left to right
    /// </summary>
    /// <param name="MoveFlag"></param>
    /// <param name="speed"></param>
    public void MoveCameraHorizontally(bool MoveFlag, float speed)
    {
        if (MoveFlag)
        {
            Vector3 camera_pos = this.gameObject.transform.position;
            camera_pos.x += speed;
            this.gameObject.transform.position = camera_pos;
        }
    }

    /// <summary>
    /// move the camera to the reset position of the ballon after collision
    /// </summary>
    /// <param name="balloonResetPos">reset position of the ballon</param>
    public void ResetCameraInCollision(Vector3 balloonResetPos)
    {
        Vector3 cameraResetPos = new Vector3(0, 0, 0);
        cameraResetPos.x = balloonResetPos.x;
        this.gameObject.transform.position = cameraResetPos;
    }


    public void ResetCameraToStartPosition()
    {
        Debug.Log("ResetCameraToStartPosition " + this.gameObject.transform.position);
        Vector3 pos = this.gameObject.transform.position;
        pos.x = 0.0f;
        this.gameObject.transform.position = pos;
    }
}
