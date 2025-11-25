using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PressureBarController : JumpAppElement {
    private const float SLIDER_UPPER_LIMIT = 0.90f;
    private const float SLIDER_LOWER_LIMIT = 0.00f;
    private const float RECT_TOP_POS = 490.0f;
    private const float RECT_BOTTOM_POS = 90.0f;

    public GameObject Rect;
    public Slider PressureSlider;

    private float maxPressure;
    private float minPressure;

    public float MinPressure
    {
        get
        {
            return minPressure;
        }

        set
        {
            minPressure = value;
        }
    }

    public float MaxPressure
    {
        get
        {
            return maxPressure;
        }

        set
        {
            maxPressure = value;
        }
    }

    // Use this for initialization
    void Start () {
        //Debug.Log("PressureBarController Start");
        //if ( PressureBar == null)
        //{
        //    PressureBar = GameObject.Find("PressureBar");
        //}
        //if (Rect == null)
        //{
        //    Rect = GameObject.Find("Rect");
        //}
    }
	
	// Update is called once per frame
	void Update () {
		
	}

    public void EnablePressureIndicator()
    {
        this.gameObject.SetActive(true);
    }

    public void DisablePressureIndicator()
    {
        this.gameObject.SetActive(false);
    }

    public void SetPressureIndicatorPosition(JumpDirection nextJumpDirection)
    {
        if (nextJumpDirection == JumpDirection.RIGHT)
        {
            //more the pressure indicator to the left
            Vector3 locaPos = this.gameObject.transform.localPosition;
            locaPos.x = -360.0f;
            this.gameObject.transform.localPosition = locaPos;
        } else
        {
            Vector3 locaPos = this.gameObject.transform.localPosition;
            locaPos.x = 0.0f;
            this.gameObject.transform.localPosition = locaPos;
        }
    }

    public void SetRectToIdealPositionByPressure( float idealPressure)
    {
        Debug.Log("ideal pressure is " + idealPressure);

        Vector3 pos = Rect.transform.localPosition;
        pos.y = RECT_BOTTOM_POS + idealPressure/0.9f * (RECT_TOP_POS - RECT_BOTTOM_POS); // this is because the RECT_TOP_POS = 760 equal to the slider value of 0.9f
        Rect.transform.localPosition = pos;
    }

    //public void SetRectToIdealPosition(float percent)
    //{
    //    Debug.Log("ideal pressure percent " + percent);

    //    Vector3 pos = Rect.transform.localPosition;
    //    pos.y = RECT_BOTTOM_POS + percent * (RECT_TOP_POS - RECT_BOTTOM_POS);
    //    Rect.transform.localPosition = pos;
    //}


    public void SetSliderDueToCurrentPressure(float pressure)
    {
        if (pressure > 1.0f)
        {
            PressureSlider.value = 1.0f;
        } else
        {
            PressureSlider.value = pressure;
        }

        Debug.Log("Current pressure is: " + PressureSlider.value);
    }

    //public void SetSliderDueToCurrentPressure(float percent)
    //{
    //    Debug.Log("current pressure percent " + percent);
    //    PressureSlider.value = SLIDER_LOWER_LIMIT + percent * (SLIDER_UPPER_LIMIT - SLIDER_LOWER_LIMIT);
    //}
}
