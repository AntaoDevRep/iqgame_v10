using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgressBarTouch : MonoBehaviour {
    public bool progressBarIsTouching = false;
    public float touchedTime = 0.0f;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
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
                    //Debug.Log(c.gameObject.GetComponent<ProgressBarTouch>().name + "navigator trigger was clicked!");
                    progressBarIsTouching = true;
                    touchedTime = 0.0f;
                }
            }

        }
        else if(Input.GetMouseButtonUp(0))
        {
            Collider2D[] col = Physics2D.OverlapPointAll(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            if (col.Length > 0)
            {
                foreach (Collider2D c in col)
                {
                    //Debug.Log(c.gameObject.GetComponent<ProgressBarTouch>().name + "navigator trigger was clicked!");
                    progressBarIsTouching = false;
                }
            }

        }

        if (progressBarIsTouching)
        {
            if (touchedTime < 5.0f)
            {
                touchedTime += Time.deltaTime;
            }
            else
            {
                progressBarIsTouching = false;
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
                            //Debug.Log(c.gameObject.GetComponent<ProgressBarTouch>().name + "navigator trigger was touched!");
                            progressBarIsTouching = true;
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
                    progressBarIsTouching = false;


                }


            }





        }
    }
}
