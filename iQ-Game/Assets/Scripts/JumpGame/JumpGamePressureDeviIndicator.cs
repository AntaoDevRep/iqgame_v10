using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JumpGamePressureDeviIndicator : JumpAppElement
{
    public GameObject LeftArrow;
    public GameObject RightArrow;
    public GameObject RedRect;

    // Use this for initialization
    void Start()
    {
        //Debug.Log("PressureBarController Start");
        //if ( PressureBar == null)
        //{
        //    PressureBar = GameObject.Find("PressureBar");
        //}
        //if (Rect == null)
        //{
        //    Rect = GameObject.Find("Rect");
        //}

        //if (RedRect != null)
        //{
        //    RedRect.gameObject.transform.localPosition.w
        //}

        if (LeftArrow != null)
        {
            Vector3 left_arrow_pos = LeftArrow.transform.localPosition;
            left_arrow_pos.x = -300;
            LeftArrow.transform.localPosition = left_arrow_pos;
            Vector3 right_arrow_pos = RightArrow.transform.localPosition;
            right_arrow_pos.x = 300;
            RightArrow.transform.localPosition = right_arrow_pos;
        }

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void EnablePressureIndicator()
    {
        this.gameObject.SetActive(true);
    }

    public void DisablePressureIndicator()
    {
        this.gameObject.SetActive(false);
    }

    public void SetRectToIdealPositionByPressure(float idealPressure)
    {
        Debug.Log("ideal pressure is " + idealPressure);

        //Vector3 pos = Rect.transform.localPosition;
        //pos.y = RECT_BOTTOM_POS + idealPressure / 0.9f * (RECT_TOP_POS - RECT_BOTTOM_POS); // this is because the RECT_TOP_POS = 760 equal to the slider value of 0.9f
        //Rect.transform.localPosition = pos;
    }

    //public void SetRectToIdealPosition(float percent)
    //{
    //    Debug.Log("ideal pressure percent " + percent);

    //    Vector3 pos = Rect.transform.localPosition;
    //    pos.y = RECT_BOTTOM_POS + percent * (RECT_TOP_POS - RECT_BOTTOM_POS);
    //    Rect.transform.localPosition = pos;
    //}

    private const float GREEN_RECT_SIZE = 160.0f;
    private const float YELLOW_RECT_SIZE = 300.0f;
    private const float RED_RECT_SIZE = 600.0f;
    public void SetArrowPosDueToPressureRate(float pre_rate)
    {
        float green_range = 0.1f;
        float yellow_range = 0.05f;
        float red_range = 0.85f;


        Vector3 left_arrow_pos = this.LeftArrow.transform.localPosition;
        Vector3 right_arrow_pos = this.RightArrow.transform.localPosition;

        if (pre_rate <= 1)
        {
            if (pre_rate <= red_range)
            {
                left_arrow_pos.x = (RED_RECT_SIZE / 2 - YELLOW_RECT_SIZE / 2) * (pre_rate / red_range) - RED_RECT_SIZE / 2;
                right_arrow_pos.x = RED_RECT_SIZE / 2 - (RED_RECT_SIZE / 2 - YELLOW_RECT_SIZE / 2) * (pre_rate / red_range);
            }
            else if (pre_rate <= red_range + yellow_range)
            {
                left_arrow_pos.x = (YELLOW_RECT_SIZE / 2 - GREEN_RECT_SIZE / 2) * ((pre_rate - red_range) / yellow_range) - YELLOW_RECT_SIZE / 2;
                right_arrow_pos.x = YELLOW_RECT_SIZE / 2 - (YELLOW_RECT_SIZE / 2 - GREEN_RECT_SIZE / 2) * ((pre_rate - red_range) / yellow_range);
            }
            else
            {
                left_arrow_pos.x = GREEN_RECT_SIZE / 2 * ((pre_rate - red_range - yellow_range) / green_range) - GREEN_RECT_SIZE / 2;
                right_arrow_pos.x = GREEN_RECT_SIZE / 2 - GREEN_RECT_SIZE / 2 * ((pre_rate - red_range - yellow_range) / green_range);
            }
        } else if (pre_rate <= 2)
        {
            pre_rate = 2.0f - pre_rate;
            if (pre_rate <= red_range)
            {
                left_arrow_pos.x = (RED_RECT_SIZE / 2 - YELLOW_RECT_SIZE / 2) * (pre_rate / red_range) - RED_RECT_SIZE / 2;
                right_arrow_pos.x = RED_RECT_SIZE / 2 - (RED_RECT_SIZE / 2 - YELLOW_RECT_SIZE / 2) * (pre_rate / red_range);
            }
            else if (pre_rate <= red_range + yellow_range)
            {
                left_arrow_pos.x = (YELLOW_RECT_SIZE / 2 - GREEN_RECT_SIZE / 2) * ((pre_rate - red_range) / yellow_range) - YELLOW_RECT_SIZE / 2;
                right_arrow_pos.x = YELLOW_RECT_SIZE / 2 - (YELLOW_RECT_SIZE / 2 - GREEN_RECT_SIZE / 2) * ((pre_rate - red_range) / yellow_range);
            }
            else
            {
                left_arrow_pos.x = GREEN_RECT_SIZE / 2 * ((pre_rate - red_range - yellow_range) / green_range) - GREEN_RECT_SIZE / 2;
                right_arrow_pos.x = GREEN_RECT_SIZE / 2 - GREEN_RECT_SIZE / 2 * ((pre_rate - red_range - yellow_range) / green_range);
            }
        }
        else
        {
            left_arrow_pos.x = - RED_RECT_SIZE / 2;
            right_arrow_pos.x = RED_RECT_SIZE / 2;
        }

        this.LeftArrow.transform.localPosition = left_arrow_pos;
        this.RightArrow.transform.localPosition = right_arrow_pos;

    }

    public void SetSliderDueToCurrentPressure(float pressure)
    {
        //if (pressure > 1.0f)
        //{
        //    PressureSlider.value = 1.0f;
        //}
        //else
        //{
        //    PressureSlider.value = pressure;
        //}

        //Debug.Log("Current pressure is: " + PressureSlider.value);
    }

    //public void SetSliderDueToCurrentPressure(float percent)
    //{
    //    Debug.Log("current pressure percent " + percent);
    //    PressureSlider.value = SLIDER_LOWER_LIMIT + percent * (SLIDER_UPPER_LIMIT - SLIDER_LOWER_LIMIT);
    //}
}
