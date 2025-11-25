using UnityEngine;
using UnityEngine.UI;

public class BFS_PlayerController : BFS_Element
{
    public Text balloonspeedconsole;

    public float speed;
    public float moveHorizontal;

    public float vertical;
    public float BalloonTargetPosY;
    public float BalloonTargetDistance;

    private Vector3 Balloon_ResetPos = new Vector3(0, -440.0f, -100.0f);
    public Rigidbody2D rigid_player;
    public RectTransform BalloonRectRrans;

    public GameObject UpArrow1;
    public GameObject UpArrow2;
    public GameObject DownArrow1;
    public GameObject DownArrow2;

    // Use this for initialization
    void Start()
    {
        //rigid_player = this.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// reset the balloon position by start
    /// </summary>
    public void SetBalloonToStartPos()
    {
        Debug.Log("SetBalloonToStartPos " + this.gameObject.transform.position);
        BalloonRectRrans = this.GetComponent<RectTransform>();
        //Vector3 pos = this.gameObject.transform.position;
        //pos.x = 0.0f;
        //this.gameObject.transform.position = pos;
        BalloonRectRrans.rotation = Quaternion.Euler(0, 0, 0);
    }

    /// <summary>
    /// set up the two arrows that indicating the collision directions
    /// </summary>
    /// <param name="up"></param>
    /// <param name="down"></param>
    public void SetUpGuidanceArrows(bool up, bool down)
    {
        UpArrow1.SetActive(up);
        UpArrow2.SetActive(up);
        DownArrow1.SetActive(down);
        DownArrow2.SetActive(down);
    }

    /// <summary>
    /// update the position of the balloon with normalized pressure values ranging from 0 to 4096
    /// </summary>
    /// <param name="up_movement_flag">moving toward up edge is enabled?</param>
    /// <param name="down_movement_flag">moving toward bottom edge is enabled?</param>
    /// <param name="preLeft">normalized pressure of the left forefoot</param>
    /// <param name="preRight">normalized pressure of the right forefoot</param>
    public void UpdateBalloonPosWithNormalizedPressures(bool up_movement_flag, bool down_movement_flag, float preLeft, float preRight)
    {
        if (BfsApp.Controller.ControlFootArea == Score.FootArea.LM)
        {
            BalloonTargetPosY = preLeft / 4096.0f * 1200.0f - 600.0f;
        }
        else if (BfsApp.Controller.ControlFootArea == Score.FootArea.RM)
        {
            BalloonTargetPosY = preRight / 4096.0f * 1200.0f - 600.0f;
        } else
        {
            Debug.LogError("wrong defined control foot area by updating balloon positions ... ");
            return;
        }

        BalloonTargetDistance = BalloonTargetPosY - this.gameObject.transform.localPosition.y;
        float velocity_scale_up = 0.0016f;
        float velocity_scale_down = 0.0008f;

        if (up_movement_flag)
        {
            if (BalloonTargetDistance > 0)
            {
                rigid_player.velocity = new Vector2(0.0f, BfsApp.Model.BalloonVerticalFlyingSpeed * BalloonTargetDistance * velocity_scale_up);
            }
        }
        else
        {
        }


        if (down_movement_flag)
        {
            if (BalloonTargetDistance < 0)
            {
                rigid_player.velocity = new Vector2(0.0f, BfsApp.Model.BalloonVerticalFlyingSpeed * BalloonTargetDistance * velocity_scale_down);
            }
        }
        else
        {

        }
    }


    public void ResetBalloonInCollision(Vector3 balloonResetPos)
    {
        this.gameObject.transform.position = balloonResetPos;
        BalloonRectRrans.rotation = Quaternion.Euler(0, 0, 0);
    }


    private int RotatedAngle = 0;
    /// <summary>
    /// rotate the ballon if it is collised with the obstacles
    /// </summary>
    /// <param name="ClockwiseMoveFlag"></param>
    /// <param name="AnticlockwiseMoveFlag"></param>
    public void RotateBalloonInCollision(bool ClockwiseMoveFlag, bool AnticlockwiseMoveFlag)
    {

        if (ClockwiseMoveFlag == true && AnticlockwiseMoveFlag == false)
        {
            if (RotatedAngle > -30)
            {
                RotatedAngle = RotatedAngle - 2;
            }
            else
            {
                RotatedAngle = -30;
            }
            BalloonRectRrans.rotation = Quaternion.Euler(0, 0, RotatedAngle);
        }
        else if (ClockwiseMoveFlag == false && AnticlockwiseMoveFlag == true)
        {
            if (RotatedAngle < 30)
            {
                RotatedAngle = RotatedAngle + 2;
            }
            else
            {
                RotatedAngle = 30;
            }
            BalloonRectRrans.rotation = Quaternion.Euler(0, 0, RotatedAngle);
        }
        else
        {
            BalloonRectRrans.rotation = Quaternion.Euler(0, 0, 0);
            RotatedAngle = 0;
        }
    }

    /// <summary>
    /// Override event function that will be called once when this gameobject firstly enters into a collider
    /// </summary>
    /// <param name="coll"></param>
    public void OnCollisionEnter2D(Collision2D coll)
    {
        PlayerEnterCollisionHandler(coll);
    }

    /// <summary>
    /// Override event function that will be called once when this gameobject exits from a collider
    /// </summary>
    /// <param name="coll"></param>
    public void OnCollisionExit2D(Collision2D coll)
    {
        PlayerExitCollisionHandler(coll);
    }

    /// <summary>
    /// A method to update the collision flags when the balloon enters into a new collider
    /// </summary>
    /// <param name="CollisedObject">collised object</param>
    private void PlayerEnterCollisionHandler(Collision2D CollisedObject)    {

        switch (CollisedObject.gameObject.name)
        {
            case ColliderNames.UpEdge:
                BfsApp.Controller.OnBalloonCollisedWithTopEdge();
                rigid_player.gravityScale = 0.0f;
                break;
            case ColliderNames.DownEdge:
                BfsApp.Controller.OnBalloonCollisedWithBottomEdge();
                rigid_player.gravityScale = 0.0f;
                break;
            case ColliderNames.StartLine:
                BfsApp.Controller.OnBalloonTakenOff();
                Destroy(CollisedObject.gameObject);
                break;
            case ColliderNames.FinishLine:
                BfsApp.Controller.OnBalloonArrivesToEnd();
                //BfsApp.Controller.OnBalloonArrivesToEndNew();
                break;
        }
    }

    /// <summary>
    /// A method to update the collision flags when the balloon exits from a collider
    /// </summary>
    /// <param name="CollisedObject">collised object</param>
    private void PlayerExitCollisionHandler(Collision2D CollisedObject)
    {

        switch (CollisedObject.gameObject.name)
        {
            case ColliderNames.UpEdge:
                BfsApp.Controller.OnBalloonCollisionStopped();
                rigid_player.gravityScale = 0.0f;
                break;
            case ColliderNames.DownEdge:
                BfsApp.Controller.OnBalloonCollisionStopped();
                rigid_player.gravityScale = 0.0f;
                break;
        }
    }


}

public class ColliderNames
{
    public const string UpEdge = "Upedge";
    public const string DownEdge = "Downedge";
    public const string StartLine = "StartLine";
    public const string FinishLine = "FinishLine";
    public const string BalloonPlayer = "BalloonPlayer";
}


