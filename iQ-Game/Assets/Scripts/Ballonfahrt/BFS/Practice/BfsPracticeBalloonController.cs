using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BfsPracticeBalloonController : BFS_Element
{
    public float vertical;
    public float Balloon_targeted_Pos_y;
    public float Balloon_targeted_Distance;

    private Vector3 Balloon_ResetPos = new Vector3(0, -440.0f, -100.0f);
    public Rigidbody2D rigid_player;

    public Score.FootArea FootArea;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// A method to adjust linear velocity on the balloon depending on the measured foot pressure values
    /// </summary>
    /// <param name="up_movement_flag">whether the upward movement of the balloon is enabled or not</param>
    /// <param name="down_movement_flag">whether the upward movement of the balloon is enabled or not</param>
    /// <param name="preLeft">the pressure value of the left forefoot</param>
    /// <param name="preRight">the pressure value of the right forefoot</param>  
    public void UpdateBallonYPosition(bool up_movement_flag, bool down_movement_flag, float preLeft, float preRight)
    {
        if (FootArea == Score.FootArea.RM)
        {
            Balloon_targeted_Pos_y = preRight / 4096.0f * 1200.0f - 600.0f;
        }
        else if (FootArea == Score.FootArea.LM)
        {
            Balloon_targeted_Pos_y = preLeft / 4096.0f * 1200.0f - 600.0f;
        }

        Balloon_targeted_Distance = Balloon_targeted_Pos_y - this.gameObject.transform.localPosition.y;
        float velocity_scale_up = 0.0016f;
        float velocity_scale_down = 0.0005f;

        if (up_movement_flag)
        {
            if (Balloon_targeted_Distance > 0)
            {
                rigid_player.velocity = new Vector2(0.0f, BfsApp.Model.BalloonVerticalFlyingSpeed * Balloon_targeted_Distance * velocity_scale_up);
            }
        }

        if (down_movement_flag)
        {
            if (Balloon_targeted_Distance < 0)
            {
                rigid_player.velocity = new Vector2(0.0f, BfsApp.Model.BalloonVerticalFlyingSpeed * Balloon_targeted_Distance * velocity_scale_down);
            }
        }
    }

    public void LockBalloonPosition()
    {
        rigid_player.velocity = new Vector2(0, 0);
    }
}
