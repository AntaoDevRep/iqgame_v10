using UnityEngine;

public class BFS_MoveClouds : BFS_Element
{
    private float Target_moveto_Pos_y = 0.0f;
    private float Cloud_moved_distance = 0.0f;
    private float Cloud_move_step = 0.0f;

    private float Cloudmove_Timeinterval = 0.04f;
    private float Cloudmove_Waitedtime = 0.0f;

    public int MovetoLevel = 0;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Clouds_Moving_Func();
    }


    public void Clouds_Moving_Func()
    {
        if (MovetoLevel == 1)
        {
            Target_moveto_Pos_y = 0.0f;
            Cloud_move_step = 0.01f;
        }
        else if (MovetoLevel == 2)
        {
            Target_moveto_Pos_y = -0.25f;
            Cloud_move_step = 0.01f;
        }
        else if (MovetoLevel == 3)
        {
            Target_moveto_Pos_y = -0.5f;
            Cloud_move_step = 0.01f;
        }
        else
        {
            Target_moveto_Pos_y = 0.0f;
        }

        if (Cloudmove_Waitedtime < Cloudmove_Timeinterval)
        {
            Cloudmove_Waitedtime += Time.deltaTime;
        }
        else
        {
            Vector3 Localpos = this.gameObject.transform.localPosition;
            if (Localpos.y > Target_moveto_Pos_y + 0.01f)
            {
                Localpos.y -= Cloud_move_step;
                Cloudmove_Waitedtime = 0.0f;
            }
            else if (Localpos.y < Target_moveto_Pos_y - 0.01f)
            {
                Localpos.y += Cloud_move_step;
                Cloudmove_Waitedtime = 0.0f;
            }
            else
            {
                Localpos.y = Target_moveto_Pos_y;
                Cloudmove_Waitedtime = 0.0f;
                Cloud_moved_distance = 0.0f;
            }
            this.gameObject.transform.localPosition = Localpos;

        }
    }
}
