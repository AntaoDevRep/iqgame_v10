using UnityEngine;

public class Touch : MonoBehaviour
{
    public EventID eventID;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
#if UNITY_EDITOR
        //if it runs in Unity Editor 
        checkMouseAction();
#endif

#if UNITY_ANDROID
        checkTouchAction();
#endif
    }

    private void checkMouseAction()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Collider2D[] col = Physics2D.OverlapPointAll(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            if (col.Length > 0)
            {
                foreach (Collider2D c in col)
                {
                    //Debug.Log(c.gameObject.GetComponent<Touch>().eventID + "navigator trigger was clicked!");
                    Navigator.instance.navigator_eventer(c.gameObject.GetComponent<Touch>().eventID);


                    ////do what you want
                    //switch (c.gameObject.GetComponent<Touch>().eventID)
                    //{
                    //    case EventID.NAVIGATOR_TRIGGER:
                    //        //Debug.Log("navigator trigger was clicked!");
                    //        Navigator.instance.navigator_open_eventer();
                    //        break;
                    //    case EventID.NAVIGATOT_TO_AFS:
                    //        //Debug.Log("navigator to afs was clicked!");
                    //        Navigator.instance.navigator_to_afs_eventer();
                    //        break;
                    //    case EventID.NAVIGATOT_TO_BFS:
                    //        //Debug.Log("navigator to bfs was clicked!");
                    //        Navigator.instance.navigator_to_bfs_eventer();
                    //        break;
                    //    case EventID.NAVIGATOT_TO_FBS:
                    //        //Debug.Log("navigator to fbs was clicked!");
                    //        Navigator.instance.navigator_to_fbs_eventer();
                    //        break;
                    //}
                }
            }

        }

    }


    private void checkTouchAction()
    {
        if (Input.touches.Length > 0)
        {
            for (int i = 0; i < Input.touchCount; ++i)
            {
                if (Input.GetTouch(i).phase == TouchPhase.Began)
                {
                    //Debug.Log("touch began");

                    Collider2D[] col = Physics2D.OverlapPointAll(Camera.main.ScreenToWorldPoint(Input.GetTouch(i).position));
                    if (col.Length > 0)
                    {
                        foreach (Collider2D c in col)
                        {
                            //Debug.Log(c.name);
                            //Debug.Log(c.gameObject.GetComponent<Touch>().eventID + "navigator trigger was touched!");
                            Navigator.instance.navigator_eventer(c.gameObject.GetComponent<Touch>().eventID);
                        }
                    }
                }
                if (Input.GetTouch(i).phase == TouchPhase.Moved)
                {
                    //Debug.Log("touch moved");

                }
                if (Input.GetTouch(i).phase == TouchPhase.Ended)
                {
                    //Debug.Log("touch ended");

                }


            }





        }
    }
}


public enum EventID
{
    NAVIGATOR_TRIGGER,
    NAVIGATOR_TO_NEXT_TEST,
    NAVIGATOT_TO_BFS,
    NAVIGATOT_TO_AFS,
    NAVIGATOT_TO_FBS,
    NAVIGATOT_TO_BFS_SHORT,
    NAVIGATOT_TO_AFS_SHORT,
    NAVIGATOT_TO_FBS_SHORT,

    NAVIGATOT_TO_BFS_MIDDLE,
    NAVIGATOT_TO_AFS_MIDDLE,
    NAVIGATOT_TO_FBS_MIDDLE,

    NAVIGATOT_TO_BFS_LONG,
    NAVIGATOT_TO_AFS_LONG,
    NAVIGATOT_TO_FBS_LONG,

    NAVIGATOT_TO_BFS_EXTRA,
    NAVIGATOT_TO_AFS_EXTRA,
    NAVIGATOT_TO_FBS_EXTRA,

    NAVIGATOT_TO_HM
}