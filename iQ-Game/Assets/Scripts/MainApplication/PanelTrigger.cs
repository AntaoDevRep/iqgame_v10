using System;
using UnityEngine;

public class PanelTrigger : MonoBehaviour
{
    public PanelID pPanelID;
    public GameObject gTargetPanel;
    public InsolesManager iInsolesManager;
    // Use this for initialization
    void Start()
    {
        try
        {
            iInsolesManager = GameObject.Find("InsolesManagerPanel").GetComponentInChildren<InsolesManager>();
        }
        catch (Exception ex)
        {
            //Debug.LogException(ex, this);
        }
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
                    //Debug.Log(c.gameObject.GetComponent<PanelTrigger>().pPanelID + "panel trigger was clicked!");
                    if (c.gameObject.GetComponent<PanelTrigger>().pPanelID == PanelID.INSOLE_MANAGER)
                    {
                        //switch on or off the insole manager panel
                        if (gTargetPanel != null)
                        {
                            if (gTargetPanel.activeSelf)
                            {
                                gTargetPanel.SetActive(false);
                            }
                            else
                            {
                                gTargetPanel.SetActive(true);
                            }
                        }
                    }
                    else if (c.gameObject.GetComponent<PanelTrigger>().pPanelID == PanelID.SKIP_INSOLE_MANAGER)
                    {
                        //switch on or off the insole manager panel
                        if (gTargetPanel != null)
                        {
                            gTargetPanel.SetActive(false);
                        }
                        if (iInsolesManager != null)
                        {
                            iInsolesManager.bInsolesStatusIgnoredFlag = true;
                        }
                    }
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
                            //Debug.Log(c.gameObject.GetComponent<PanelTrigger>().pPanelID + "panel trigger was touched!");
                            if (c.gameObject.GetComponent<PanelTrigger>().pPanelID == PanelID.INSOLE_MANAGER)
                            {
                                //switch on or off the insole manager panel
                                if (gTargetPanel != null)
                                {
                                    if (gTargetPanel.activeSelf)
                                    {
                                        gTargetPanel.SetActive(false);
                                    }
                                    else
                                    {
                                        gTargetPanel.SetActive(true);
                                    }
                                }
                            }
                            else if (c.gameObject.GetComponent<PanelTrigger>().pPanelID == PanelID.SKIP_INSOLE_MANAGER)
                            {
                                //switch on or off the insole manager panel
                                if (gTargetPanel != null)
                                {
                                    gTargetPanel.SetActive(false);
                                }
                                if (iInsolesManager != null)
                                {
                                    iInsolesManager.bInsolesStatusIgnoredFlag = true;
                                }
                            }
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

public enum PanelID
{
    INSOLE_MANAGER,
    SKIP_INSOLE_MANAGER,
    OTHER
}
