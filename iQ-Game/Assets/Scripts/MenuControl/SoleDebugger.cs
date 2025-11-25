using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoleDebugger : MonoBehaviour
{
    public GameObject ThorsisSoleView;
    public GameObject IeeSoleView;

    public IeeSoleDataViewer ieeLeftSoleDataViewer;
    public IeeSoleDataViewer ieeRightSoleDataViewer;

    public ThorsisSoleDataViewer thorsisSoleDataViewer;

    public TextMesh leftMtkMax;
    public TextMesh leftMtkMin;
    public TextMesh leftMtkPre;

    public TextMesh leftCalMax;
    public TextMesh leftCalMin;
    public TextMesh leftCalPre;

    public TextMesh rightMtkMax;
    public TextMesh rightMtkMin;
    public TextMesh rightMtkPre;

    public TextMesh rightCalMax;
    public TextMesh rightCalMin;
    public TextMesh rightCalPre;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void showData(PressuresInput pressuresInput, Sole.SoleData thorsisSoleData, Sole.IeeSoleData ieeSoleDataLeft, Sole.IeeSoleData ieeSoleDataRight)
    {
        if (pressuresInput == PressuresInput.IEE_INSOLE)
        {
            ThorsisSoleView.SetActive(false);
            IeeSoleView.SetActive(true);

            if (ieeLeftSoleDataViewer != null)
            {
                ieeLeftSoleDataViewer.VisualizeSoleData(ieeSoleDataLeft);
            }

            if (ieeRightSoleDataViewer != null)
            {
                ieeRightSoleDataViewer.VisualizeSoleData(ieeSoleDataRight);
            }
        }
        else
        {
            ThorsisSoleView.SetActive(true);
            IeeSoleView.SetActive(false);

            if (thorsisSoleDataViewer != null)
            {
                thorsisSoleDataViewer.viewSoleData(thorsisSoleData);
            }
        }
    }


    public void setCalibrationThreshold(float mtkLeftMax, float mtkLeftMin, float calLeftMax, float calLeftMin, float mtkRightMax, float mtkRightMin, float calRightMax, float calRightMin)
    {
        leftMtkMax.text = Math.Round(mtkLeftMax, 1).ToString();
        leftMtkMin.text = Math.Round(mtkLeftMin, 1).ToString();

        leftCalMax.text = Math.Round(calLeftMax, 1).ToString();
        leftCalMin.text = Math.Round(calLeftMin, 1).ToString();

        rightMtkMax.text = Math.Round(mtkRightMax, 1).ToString();
        rightMtkMin.text = Math.Round(mtkRightMin, 1).ToString();

        rightCalMax.text = Math.Round(calRightMax, 1).ToString();
        rightCalMin.text = Math.Round(calRightMin, 1).ToString();
    }

    public void showAbsolutePre(float mtkLeft, float calLeft, float mtkRight, float calRight)
    {
        leftMtkPre.text = Math.Round(mtkLeft, 1).ToString();
        leftCalPre.text = Math.Round(calLeft, 1).ToString();

        rightMtkPre.text = Math.Round(mtkRight, 1).ToString();
        rightCalPre.text = Math.Round(calRight, 1).ToString();
    }

    public void showNormalizedPre(float mtkLeft, float calLeft, float mtkRight, float calRight)
    {
        leftMtkPre.text = Math.Round(mtkLeft, 1).ToString();
        leftCalPre.text = Math.Round(calLeft, 1).ToString();

        rightMtkPre.text = Math.Round(mtkRight, 1).ToString();
        rightCalPre.text = Math.Round(calRight, 1).ToString();
    }
}
