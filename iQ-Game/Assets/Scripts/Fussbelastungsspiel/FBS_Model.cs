using System;
using UnityEngine;

public struct Balance
{
    public double LeftFrontFoot_BalanceValue;
    public double RightFrontFoot_BalanceValue;
    public double LeftBackFoot_BalanceValue;
    public double RightBackFoot_BalanceValue;
    public int BalancedFrameNumber;
    public float Balance_Time;
}
public struct FootAreasInputData
{
    public float Timeframe;
    public float LeftFront_InputValue;
    public float LeftBack_InputValue;
    public float RightFront_InputValue;
    public float RightBack_InputValue;

    public void Update(Sole.SoleData SoledataReceiver)
    {
        if (SoledataReceiver == null || SoledataReceiver.GetlSensorDataList.Count != 18) //changed from 16 to 18 for new insole
        {
            ////Debug.Log("Received sole data is abnormal!!");
        }
        else
        {
            this.Timeframe = SoledataReceiver.GetiTimeStamp;
            //this.LeftFront_InputValue = Convert.ToSingle(Math.Round(SoledataReceiver.GetdLF_LinearAve_P /*/ 100.0f*/, 2));
            //this.LeftBack_InputValue = Convert.ToSingle(Math.Round(SoledataReceiver.GetdLB_LinearAve_P /*/ 100.0f*/, 2));
            //this.RightFront_InputValue = Convert.ToSingle(Math.Round(SoledataReceiver.GetdRF_LinearAve_P /*/ 100.0f*/, 2));
            //this.RightBack_InputValue = Convert.ToSingle(Math.Round(SoledataReceiver.GetdRB_LinearAve_P /*/ 100.0f*/, 2));
            this.LeftFront_InputValue = SoledataReceiver.GetLeftFrontAverageValue;
            this.LeftBack_InputValue = SoledataReceiver.GetLeftBackAverageValue;
            this.RightFront_InputValue = SoledataReceiver.GetRightFrontAverageValue;
            this.RightBack_InputValue = SoledataReceiver.GetRightBackAverageValue;
        }

    }

    /**data updater with the default scaling*/
    public void TestUpdate(int test, Sole.SoleData SoledataReceiver)
    {

        if (SoledataReceiver == null || SoledataReceiver.GetlSensorDataList.Count != 18) //changed from 16 to 18 for new insole
        {
            ////Debug.Log("Received sole data is abnormal!!");
        }
        else
        {
            this.Timeframe = SoledataReceiver.GetiTimeStamp;

            if (test == 1)//balloon test
            {
                //A calibration part to change the sensitive of new insole
                //left mtk area
                if (SoledataReceiver.GetLeftFrontAverageValue < Const.BALLOON_TEST_LEFT_MTK_MIN)
                {
                    this.LeftFront_InputValue = Const.BALLOON_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftFrontAverageValue > Const.BALLOON_TEST_LEFT_MTK_MAX)
                {
                    this.LeftFront_InputValue = Const.BALLOON_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftFront_InputValue = (SoledataReceiver.GetLeftFrontAverageValue - Const.BALLOON_TEST_LEFT_MTK_MIN)
                        / (Const.BALLOON_TEST_LEFT_MTK_MAX - Const.BALLOON_TEST_LEFT_MTK_MIN)
                        * (Const.BALLOON_TEST_MAX_VALUE - Const.BALLOON_TEST_MIN_VALUE)
                        + Const.BALLOON_TEST_MIN_VALUE;

                }
                //left heel area
                if (SoledataReceiver.GetLeftBackAverageValue < Const.BALLOON_TEST_LEFT_HEEL_MIN)
                {
                    this.LeftBack_InputValue = Const.BALLOON_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftBackAverageValue > Const.BALLOON_TEST_LEFT_HEEL_MAX)
                {
                    this.LeftBack_InputValue = Const.BALLOON_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftBack_InputValue = (SoledataReceiver.GetLeftBackAverageValue - Const.BALLOON_TEST_LEFT_HEEL_MIN)
                        / (Const.BALLOON_TEST_LEFT_HEEL_MAX - Const.BALLOON_TEST_LEFT_HEEL_MIN)
                        * (Const.BALLOON_TEST_MAX_VALUE - Const.BALLOON_TEST_MIN_VALUE)
                        + Const.BALLOON_TEST_MIN_VALUE;

                }


                //right mtk area
                if (SoledataReceiver.GetRightFrontAverageValue < Const.BALLOON_TEST_RIGHT_MTK_MIN)
                {
                    this.RightFront_InputValue = Const.BALLOON_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightFrontAverageValue > Const.BALLOON_TEST_RIGHT_MTK_MAX)
                {
                    this.RightFront_InputValue = Const.BALLOON_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightFront_InputValue = (SoledataReceiver.GetRightFrontAverageValue - Const.BALLOON_TEST_RIGHT_MTK_MIN)
                        / (Const.BALLOON_TEST_RIGHT_MTK_MAX - Const.BALLOON_TEST_RIGHT_MTK_MIN)
                        * (Const.BALLOON_TEST_MAX_VALUE - Const.BALLOON_TEST_MIN_VALUE)
                        + Const.BALLOON_TEST_MIN_VALUE;

                }
                //Right heel area
                if (SoledataReceiver.GetRightBackAverageValue < Const.BALLOON_TEST_RIGHT_HEEL_MIN)
                {
                    this.RightBack_InputValue = Const.BALLOON_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightBackAverageValue > Const.BALLOON_TEST_RIGHT_HEEL_MAX)
                {
                    this.RightBack_InputValue = Const.BALLOON_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightBack_InputValue = (SoledataReceiver.GetRightBackAverageValue - Const.BALLOON_TEST_RIGHT_HEEL_MIN)
                        / (Const.BALLOON_TEST_RIGHT_HEEL_MAX - Const.BALLOON_TEST_RIGHT_HEEL_MIN)
                        * (Const.BALLOON_TEST_MAX_VALUE - Const.BALLOON_TEST_MIN_VALUE)
                        + Const.BALLOON_TEST_MIN_VALUE;

                }

            }/************************************************************/
            else if (test == 2)//Apple test
            {
                //A calibration part to change the sensitive of new insole
                //left mtk area
                if (SoledataReceiver.GetLeftFrontAverageValue < Const.APPLE_TEST_LEFT_MTK_MIN)
                {
                    this.LeftFront_InputValue = Const.APPLE_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftFrontAverageValue > Const.APPLE_TEST_LEFT_MTK_MAX)
                {
                    this.LeftFront_InputValue = Const.APPLE_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftFront_InputValue = (SoledataReceiver.GetLeftFrontAverageValue - Const.APPLE_TEST_LEFT_MTK_MIN)
                        / (Const.APPLE_TEST_LEFT_MTK_MAX - Const.APPLE_TEST_LEFT_MTK_MIN)
                        * (Const.APPLE_TEST_MAX_VALUE - Const.APPLE_TEST_MIN_VALUE)
                        + Const.APPLE_TEST_MIN_VALUE;

                }
                //left heel area
                if (SoledataReceiver.GetLeftBackAverageValue < Const.APPLE_TEST_LEFT_HEEL_MIN)
                {
                    this.LeftBack_InputValue = Const.APPLE_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftBackAverageValue > Const.APPLE_TEST_LEFT_HEEL_MAX)
                {
                    this.LeftBack_InputValue = Const.APPLE_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftBack_InputValue = (SoledataReceiver.GetLeftBackAverageValue - Const.APPLE_TEST_LEFT_HEEL_MIN)
                        / (Const.APPLE_TEST_LEFT_HEEL_MAX - Const.APPLE_TEST_LEFT_HEEL_MIN)
                        * (Const.APPLE_TEST_MAX_VALUE - Const.APPLE_TEST_MIN_VALUE)
                        + Const.APPLE_TEST_MIN_VALUE;

                }


                //right mtk area
                if (SoledataReceiver.GetRightFrontAverageValue < Const.APPLE_TEST_RIGHT_MTK_MIN)
                {
                    this.RightFront_InputValue = Const.APPLE_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightFrontAverageValue > Const.APPLE_TEST_RIGHT_MTK_MAX)
                {
                    this.RightFront_InputValue = Const.APPLE_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightFront_InputValue = (SoledataReceiver.GetRightFrontAverageValue - Const.APPLE_TEST_RIGHT_MTK_MIN)
                        / (Const.APPLE_TEST_RIGHT_MTK_MAX - Const.APPLE_TEST_RIGHT_MTK_MIN)
                        * (Const.APPLE_TEST_MAX_VALUE - Const.APPLE_TEST_MIN_VALUE)
                        + Const.APPLE_TEST_MIN_VALUE;

                }
                //Right heel area
                if (SoledataReceiver.GetRightBackAverageValue < Const.APPLE_TEST_RIGHT_HEEL_MIN)
                {
                    this.RightBack_InputValue = Const.APPLE_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightBackAverageValue > Const.APPLE_TEST_RIGHT_HEEL_MAX)
                {
                    this.RightBack_InputValue = Const.APPLE_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightBack_InputValue = (SoledataReceiver.GetRightBackAverageValue - Const.APPLE_TEST_RIGHT_HEEL_MIN)
                        / (Const.APPLE_TEST_RIGHT_HEEL_MAX - Const.APPLE_TEST_RIGHT_HEEL_MIN)
                        * (Const.APPLE_TEST_MAX_VALUE - Const.APPLE_TEST_MIN_VALUE)
                        + Const.APPLE_TEST_MIN_VALUE;

                }

            } /************************************************************/
            else if (test == 3) //color game
            {
                //A calibration part to change the sensitive of new insole
                //left mtk area
                if (SoledataReceiver.GetLeftFrontAverageValue < Const.COLOR_TEST_LEFT_MTK_MIN)
                {
                    this.LeftFront_InputValue = Const.COLOR_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftFrontAverageValue > Const.COLOR_TEST_LEFT_MTK_MAX)
                {
                    this.LeftFront_InputValue = Const.COLOR_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftFront_InputValue = (SoledataReceiver.GetLeftFrontAverageValue - Const.COLOR_TEST_LEFT_MTK_MIN)
                        / (Const.COLOR_TEST_LEFT_MTK_MAX - Const.COLOR_TEST_LEFT_MTK_MIN)
                        * (Const.COLOR_TEST_MAX_VALUE - Const.COLOR_TEST_MIN_VALUE)
                        + Const.COLOR_TEST_MIN_VALUE;

                }
                //left heel area
                if (SoledataReceiver.GetLeftBackAverageValue < Const.COLOR_TEST_LEFT_HEEL_MIN)
                {
                    this.LeftBack_InputValue = Const.COLOR_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftBackAverageValue > Const.COLOR_TEST_LEFT_HEEL_MAX)
                {
                    this.LeftBack_InputValue = Const.COLOR_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftBack_InputValue = (SoledataReceiver.GetLeftBackAverageValue - Const.COLOR_TEST_LEFT_HEEL_MIN)
                        / (Const.COLOR_TEST_LEFT_HEEL_MAX - Const.COLOR_TEST_LEFT_HEEL_MIN)
                        * (Const.COLOR_TEST_MAX_VALUE - Const.COLOR_TEST_MIN_VALUE)
                        + Const.COLOR_TEST_MIN_VALUE;

                }


                //right mtk area
                if (SoledataReceiver.GetRightFrontAverageValue < Const.COLOR_TEST_RIGHT_MTK_MIN)
                {
                    this.RightFront_InputValue = Const.COLOR_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightFrontAverageValue > Const.COLOR_TEST_RIGHT_MTK_MAX)
                {
                    this.RightFront_InputValue = Const.COLOR_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightFront_InputValue = (SoledataReceiver.GetRightFrontAverageValue - Const.COLOR_TEST_RIGHT_MTK_MIN)
                        / (Const.COLOR_TEST_RIGHT_MTK_MAX - Const.COLOR_TEST_RIGHT_MTK_MIN)
                        * (Const.COLOR_TEST_MAX_VALUE - Const.COLOR_TEST_MIN_VALUE)
                        + Const.COLOR_TEST_MIN_VALUE;

                }
                //Right heel area
                if (SoledataReceiver.GetRightBackAverageValue < Const.COLOR_TEST_RIGHT_HEEL_MIN)
                {
                    this.RightBack_InputValue = Const.COLOR_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightBackAverageValue > Const.COLOR_TEST_RIGHT_HEEL_MAX)
                {
                    this.RightBack_InputValue = Const.COLOR_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightBack_InputValue = (SoledataReceiver.GetRightBackAverageValue - Const.COLOR_TEST_RIGHT_HEEL_MIN)
                        / (Const.COLOR_TEST_RIGHT_HEEL_MAX - Const.COLOR_TEST_RIGHT_HEEL_MIN)
                        * (Const.COLOR_TEST_MAX_VALUE - Const.COLOR_TEST_MIN_VALUE)
                        + Const.COLOR_TEST_MIN_VALUE;
                }
            }
        }
    }

    public void CalibratedUpdate(int test, Sole.SoleData SoledataReceiver, float left_mtk_max, float left_mtk_min, float left_heel_max, float left_heel_min, float right_mtk_max, float right_mtk_min, float right_heel_max, float right_heel_min)
    {
        if (SoledataReceiver == null || SoledataReceiver.GetlSensorDataList.Count != 18) //changed from 16 to 18 for new insole
        {
            ////Debug.Log("Received sole data is abnormal!!");
        }
        else
        {
            this.Timeframe = SoledataReceiver.GetiTimeStamp;

            if (test == 1)//balloon test
            {
                //A calibration part to change the sensitive of new insole
                //left mtk area
                if (SoledataReceiver.GetLeftFrontAverageValue < left_mtk_min)
                {
                    this.LeftFront_InputValue = Const.BALLOON_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftFrontAverageValue > left_mtk_max)
                {
                    this.LeftFront_InputValue = Const.BALLOON_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftFront_InputValue = (SoledataReceiver.GetLeftFrontAverageValue - left_mtk_min)
                        / (left_mtk_max - left_mtk_min)
                        * (Const.BALLOON_TEST_MAX_VALUE - Const.BALLOON_TEST_MIN_VALUE)
                        + Const.BALLOON_TEST_MIN_VALUE;

                }
                //left heel area
                if (SoledataReceiver.GetLeftBackAverageValue < left_heel_min)
                {
                    this.LeftBack_InputValue = Const.BALLOON_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftBackAverageValue > left_heel_max)
                {
                    this.LeftBack_InputValue = Const.BALLOON_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftBack_InputValue = (SoledataReceiver.GetLeftBackAverageValue - left_heel_min)
                        / (left_heel_max - left_heel_min)
                        * (Const.BALLOON_TEST_MAX_VALUE - Const.BALLOON_TEST_MIN_VALUE)
                        + Const.BALLOON_TEST_MIN_VALUE;

                }

                //right mtk area
                if (SoledataReceiver.GetRightFrontAverageValue < right_mtk_min)
                {
                    this.RightFront_InputValue = Const.BALLOON_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightFrontAverageValue > right_mtk_max)
                {
                    this.RightFront_InputValue = Const.BALLOON_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightFront_InputValue = (SoledataReceiver.GetRightFrontAverageValue - right_mtk_min)
                        / (right_mtk_max - right_mtk_min)
                        * (Const.BALLOON_TEST_MAX_VALUE - Const.BALLOON_TEST_MIN_VALUE)
                        + Const.BALLOON_TEST_MIN_VALUE;

                }
                //Right heel area
                if (SoledataReceiver.GetRightBackAverageValue < right_heel_min)
                {
                    this.RightBack_InputValue = Const.BALLOON_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightBackAverageValue > right_heel_max)
                {
                    this.RightBack_InputValue = Const.BALLOON_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightBack_InputValue = (SoledataReceiver.GetRightBackAverageValue - right_heel_min)
                        / (right_heel_max - right_heel_min)
                        * (Const.BALLOON_TEST_MAX_VALUE - Const.BALLOON_TEST_MIN_VALUE)
                        + Const.BALLOON_TEST_MIN_VALUE;

                }
            }/************************************************************/
            else if (test == 2)//Apple test
            {

                //A calibration part to change the sensitive of new insole
                //left mtk area
                if (SoledataReceiver.GetLeftFrontAverageValue < left_mtk_min)
                {
                    this.LeftFront_InputValue = Const.APPLE_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftFrontAverageValue > left_mtk_max)
                {
                    this.LeftFront_InputValue = Const.APPLE_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftFront_InputValue = (SoledataReceiver.GetLeftFrontAverageValue - left_mtk_min)
                        / (left_mtk_max - left_mtk_min)
                        * (Const.APPLE_TEST_MAX_VALUE - Const.APPLE_TEST_MIN_VALUE)
                        + Const.APPLE_TEST_MIN_VALUE;

                }
                //left heel area
                if (SoledataReceiver.GetLeftBackAverageValue < left_heel_min)
                {
                    this.LeftBack_InputValue = Const.APPLE_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftBackAverageValue > left_heel_max)
                {
                    this.LeftBack_InputValue = Const.APPLE_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftBack_InputValue = (SoledataReceiver.GetLeftBackAverageValue - left_heel_min)
                        / (left_heel_max - left_heel_min)
                        * (Const.APPLE_TEST_MAX_VALUE - Const.APPLE_TEST_MIN_VALUE)
                        + Const.APPLE_TEST_MIN_VALUE;

                }


                //right mtk area
                if (SoledataReceiver.GetRightFrontAverageValue < right_mtk_min)
                {
                    this.RightFront_InputValue = Const.APPLE_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightFrontAverageValue > right_mtk_max)
                {
                    this.RightFront_InputValue = Const.APPLE_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightFront_InputValue = (SoledataReceiver.GetRightFrontAverageValue - right_mtk_min)
                        / (right_mtk_max - right_mtk_min)
                        * (Const.APPLE_TEST_MAX_VALUE - Const.APPLE_TEST_MIN_VALUE)
                        + Const.APPLE_TEST_MIN_VALUE;

                }
                //Right heel area
                if (SoledataReceiver.GetRightBackAverageValue < right_heel_min)
                {
                    this.RightBack_InputValue = Const.APPLE_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightBackAverageValue > right_heel_max)
                {
                    this.RightBack_InputValue = Const.APPLE_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightBack_InputValue = (SoledataReceiver.GetRightBackAverageValue - right_heel_min)
                        / (right_heel_max - right_heel_min)
                        * (Const.APPLE_TEST_MAX_VALUE - Const.APPLE_TEST_MIN_VALUE)
                        + Const.APPLE_TEST_MIN_VALUE;

                }
            } /************************************************************/
            else if (test == 3) //color game
            {
                //A calibration part to change the sensitive of new insole
                //left mtk area
                if (SoledataReceiver.GetLeftFrontAverageValue < left_mtk_min)
                {
                    this.LeftFront_InputValue = Const.COLOR_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftFrontAverageValue > left_mtk_max)
                {
                    this.LeftFront_InputValue = Const.COLOR_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftFront_InputValue = (SoledataReceiver.GetLeftFrontAverageValue - left_mtk_min)
                        / (left_mtk_max - left_mtk_min)
                        * (Const.COLOR_TEST_MAX_VALUE - Const.COLOR_TEST_MIN_VALUE)
                        + Const.COLOR_TEST_MIN_VALUE;

                }
                //left heel area
                if (SoledataReceiver.GetLeftBackAverageValue < left_heel_min)
                {
                    this.LeftBack_InputValue = Const.COLOR_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftBackAverageValue > left_heel_max)
                {
                    this.LeftBack_InputValue = Const.COLOR_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftBack_InputValue = (SoledataReceiver.GetLeftBackAverageValue - left_heel_min)
                        / (left_heel_max - left_heel_min)
                        * (Const.COLOR_TEST_MAX_VALUE - Const.COLOR_TEST_MIN_VALUE)
                        + Const.COLOR_TEST_MIN_VALUE;

                }


                //right mtk area
                if (SoledataReceiver.GetRightFrontAverageValue < right_mtk_min)
                {
                    this.RightFront_InputValue = Const.COLOR_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightFrontAverageValue > right_mtk_max)
                {
                    this.RightFront_InputValue = Const.COLOR_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightFront_InputValue = (SoledataReceiver.GetRightFrontAverageValue - right_mtk_min)
                        / (right_mtk_max - right_mtk_min)
                        * (Const.COLOR_TEST_MAX_VALUE - Const.COLOR_TEST_MIN_VALUE)
                        + Const.COLOR_TEST_MIN_VALUE;

                }
                //Right heel area
                if (SoledataReceiver.GetRightBackAverageValue < right_heel_min)
                {
                    this.RightBack_InputValue = Const.COLOR_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightBackAverageValue > right_heel_max)
                {
                    this.RightBack_InputValue = Const.COLOR_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightBack_InputValue = (SoledataReceiver.GetRightBackAverageValue - right_heel_min)
                        / (right_heel_max - right_heel_min)
                        * (Const.COLOR_TEST_MAX_VALUE - Const.COLOR_TEST_MIN_VALUE)
                        + Const.COLOR_TEST_MIN_VALUE;
                }
            }
            else if (test == 4) //roll a ball game
            {
                //A calibration part to change the sensitive of new insole
                //left mtk area
                if (SoledataReceiver.GetLeftFrontAverageValue < left_mtk_min)
                {
                    this.LeftFront_InputValue = Const.BALL_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftFrontAverageValue > left_mtk_max)
                {
                    this.LeftFront_InputValue = Const.BALL_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftFront_InputValue = (SoledataReceiver.GetLeftFrontAverageValue - left_mtk_min)
                        / (left_mtk_max - left_mtk_min)
                        * (Const.BALL_TEST_MAX_VALUE - Const.BALL_TEST_MIN_VALUE)
                        + Const.BALL_TEST_MIN_VALUE;

                }
                //left heel area
                if (SoledataReceiver.GetLeftBackAverageValue < left_heel_min)
                {
                    this.LeftBack_InputValue = Const.BALL_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetLeftBackAverageValue > left_heel_max)
                {
                    this.LeftBack_InputValue = Const.BALL_TEST_MAX_VALUE;
                }
                else
                {
                    this.LeftBack_InputValue = (SoledataReceiver.GetLeftBackAverageValue - left_heel_min)
                        / (left_heel_max - left_heel_min)
                        * (Const.BALL_TEST_MAX_VALUE - Const.BALL_TEST_MIN_VALUE)
                        + Const.BALL_TEST_MIN_VALUE;

                }


                //right mtk area
                if (SoledataReceiver.GetRightFrontAverageValue < right_mtk_min)
                {
                    this.RightFront_InputValue = Const.BALL_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightFrontAverageValue > right_mtk_max)
                {
                    this.RightFront_InputValue = Const.BALL_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightFront_InputValue = (SoledataReceiver.GetRightFrontAverageValue - right_mtk_min)
                        / (right_mtk_max - right_mtk_min)
                        * (Const.BALL_TEST_MAX_VALUE - Const.BALL_TEST_MIN_VALUE)
                        + Const.BALL_TEST_MIN_VALUE;

                }
                //Right heel area
                if (SoledataReceiver.GetRightBackAverageValue < right_heel_min)
                {
                    this.RightBack_InputValue = Const.BALL_TEST_MIN_VALUE;
                }
                else if (SoledataReceiver.GetRightBackAverageValue > right_heel_max)
                {
                    this.RightBack_InputValue = Const.BALL_TEST_MAX_VALUE;
                }
                else
                {
                    this.RightBack_InputValue = (SoledataReceiver.GetRightBackAverageValue - right_heel_min)
                        / (right_heel_max - right_heel_min)
                        * (Const.BALL_TEST_MAX_VALUE - Const.BALL_TEST_MIN_VALUE)
                        + Const.BALL_TEST_MIN_VALUE;
                }
            }
            ////Debug.Log("TEST LEFT MTK" + this.LeftFront_InputValue);
            ////Debug.Log("TEST LEFT HEEL" + this.LeftBack_InputValue);
            ////Debug.Log("TEST RIGHT MTK" + this.RightFront_InputValue);
            ////Debug.Log("TEST RIGHT HEEL" + this.RightBack_InputValue);
        }
    }

    public void Simulation_Update(float lf, float lb, float rf, float rb)
    {
        this.LeftFront_InputValue = Convert.ToSingle(Math.Round(lf, 2));
        this.LeftBack_InputValue = Convert.ToSingle(Math.Round(lb, 2));
        this.RightFront_InputValue = Convert.ToSingle(Math.Round(rf, 2));
        this.RightBack_InputValue = Convert.ToSingle(Math.Round(rb, 2));

    }

}


public struct BalanceData
{
    public float LeftFrontFoot_BalanceValue;
    public float RightFrontFoot_BalanceValue;
    public float LeftBackFoot_BalanceValue;
    public float RightBackFoot_BalanceValue;
    public int BalancedFrameNumber;
    public float LeftFrontFoot_Balance_SumValue;
    public float LeftBackFoot_Balance_SumValue;
    public float RightFrontFoot_Balance_SumValue;
    public float RightBackFoot_Balance_SumValue;
    public float Balance_Time;

    public void BalanceData_Init()
    {
        this.BalancedFrameNumber = PublicConstance.Int_Null;
        this.Balance_Time = PublicConstance.Float_Null;
        //this.LeftFrontFoot_BalanceValue = PublicConstance.Float_Null;
        //this.LeftBackFoot_BalanceValue = PublicConstance.Float_Null;
        //this.RightFrontFoot_BalanceValue = PublicConstance.Float_Null;
        //this.RightBackFoot_BalanceValue = PublicConstance.Float_Null;
        //this.LeftFrontFoot_Balance_SumValue = PublicConstance.Float_Null;
        //this.LeftBackFoot_Balance_SumValue = PublicConstance.Float_Null;
        //this.RightFrontFoot_Balance_SumValue = PublicConstance.Float_Null;
        //this.RightBackFoot_Balance_SumValue = PublicConstance.Float_Null;
    }
    public void BalanceData_Update(int tasknum, bool Balance_Flag, FootAreasInputData Inputdata)
    {
        if (tasknum == 1)
        {
            if (Balance_Flag == true)
            {
                Balance_Time += Time.deltaTime;
                BalancedFrameNumber++;
                LeftFrontFoot_Balance_SumValue += Inputdata.LeftFront_InputValue;
                LeftBackFoot_Balance_SumValue += Inputdata.LeftBack_InputValue;
                RightFrontFoot_Balance_SumValue += Inputdata.RightFront_InputValue;
                RightBackFoot_Balance_SumValue += Inputdata.RightBack_InputValue;
            }
            else
            {
                LeftFrontFoot_BalanceValue = LeftFrontFoot_Balance_SumValue / BalancedFrameNumber;
                LeftBackFoot_BalanceValue = LeftBackFoot_Balance_SumValue / BalancedFrameNumber;
                RightFrontFoot_BalanceValue = RightFrontFoot_Balance_SumValue / BalancedFrameNumber;
                RightBackFoot_BalanceValue = RightBackFoot_Balance_SumValue / BalancedFrameNumber;
                BalanceData_Init();
            }

        }
        else
        {
            if (Balance_Flag == true)
            {
                Balance_Time += Time.deltaTime;
                BalancedFrameNumber++;
            }
            else
            {
                BalanceData_Init();
            }

        }



    }

    public void BalancedDataInitWithSoleData(Sole.SoleData soleData)
    {
        this.LeftFrontFoot_BalanceValue = soleData.GetLeftFrontAverageValue;
        this.LeftBackFoot_BalanceValue = soleData.GetLeftBackAverageValue;
        this.RightFrontFoot_BalanceValue = soleData.GetRightFrontAverageValue;
        this.RightBackFoot_BalanceValue = soleData.GetRightBackAverageValue;
    }

    public void BalancedDataInit(float leftMtkBalance, float leftHeelBalance, float rightMtkBalance, float rightHeelBalance)
    {
        this.LeftFrontFoot_BalanceValue = leftMtkBalance;
        this.LeftBackFoot_BalanceValue = leftHeelBalance;
        this.RightFrontFoot_BalanceValue = rightMtkBalance;
        this.RightBackFoot_BalanceValue = rightHeelBalance;

    }
}


//public partial class FBS_Model : FBS_MainAppElement
//{
//    public int Game_Step = PublicConstance.Int_Null;
//    public string Game_Status = PublicConstance.String_Null;
//    public int Task_Num = PublicConstance.Int_Null;
//    public int Task_TotalNum = 36;
//    public bool Game_Pause_Resume_Flag = false;
//    //the FootAreas_InputData
//    public FootAreas_InputData FootAreas_InputData = new FootAreas_InputData();
//    //the score data of all missions
//    //  public Score.FBS_ScoreData = new Score.FBS_ScoreData();
//    //the score data of every mission
//    public Score.FBS_MissionData FBS_ScoreMissionData = new Score.FBS_MissionData();
//    //the input sole data during the game 
//    public List<Sole.SoleData> Inputsoledatalist = new List<Sole.SoleData>();
//    //the balance class
//    public BalanceData NullInput_Balance = new BalanceData();
//    //
//    public bool test_flag = false;
//    public bool release_test_flag = false;
//}

//public partial class FBS_Model : FBS_MainAppElement
//{
//    //contains  the variables of farbspiel
//    private float Max_Input_Value = 3800.0f;
//    private float Min_Input_Value = 500.0f;
//    private float Band_Level = 1.0f;

//    public float Get_Max_Input_Value { get { return this.Max_Input_Value; } }
//    public float Get_Min_Input_Value { get { return this.Min_Input_Value; } }
//    public float Get_Band_Level { get { return this.Band_Level; } }
//    public float Set_Max_Input_Value { set { this.Max_Input_Value = value; } }
//    public float Set_Min_Input_Value { set { this.Min_Input_Value = value; } }
//    public float Set_Band_Level { set { this.Band_Level = value; } }
//    public float Pressurebar_Min_Value = 0.0f;
//    public float Pressurebar_Max_Value = 4096.0f;

//    public float Get_Max_Redlevel_Value { get { return this.Max_Input_Value; } }
//    public float Get_Min_Redlevel_Value { get { return (this.Max_Input_Value - this.Band_Level * (this.Max_Input_Value - this.Min_Input_Value) / 3.0f); } }
//    public float Get_Max_Yellowlevel_Value { get { return (this.Max_Input_Value - (this.Max_Input_Value - this.Min_Input_Value) / 3.0f); } }
//    public float Get_Min_Yellowlevel_Value { get { return ((this.Max_Input_Value - (this.Max_Input_Value - this.Min_Input_Value) / 3.0f) - this.Band_Level * (this.Max_Input_Value - this.Min_Input_Value) / 3.0f); } }
//    public float Get_Max_Greenlevel_Value { get { return (this.Max_Input_Value - (this.Max_Input_Value - this.Min_Input_Value) / 3.0f * 2.0f); } }
//    public float Get_Min_Greenlevel_Value { get { return ((this.Max_Input_Value - (this.Max_Input_Value - this.Min_Input_Value) / 3.0f * 2.0f) - this.Band_Level * (this.Max_Input_Value - this.Min_Input_Value) / 3.0f); } }

//    public List<float> Left_InputSlopeChecklist = new List<float>();
//    public List<float> Right_InputSlopeChecklist = new List<float>();
//    public const float SlopeCheck_Threshold = 50.0f;
//    public bool rightfoot_right_input_flag = false;
//    public bool leftfoot_right_input_flag = false;


//    public bool Check_Right_Input(FootAreas_InputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        bool right_input_flag = false;

//        switch (Missiondata.Score_Type)
//        {
//            //{ "LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV" };
//            case "LV":
//                right_input_flag = (Inputdata.LeftFront_InputValue > Missiondata.LeftFoot_Command.Ideal_Min_Druck && Inputdata.LeftFront_InputValue <= Missiondata.LeftFoot_Command.Ideal_Max_Druck);
//                break;
//            case "LH":
//                right_input_flag = (Inputdata.LeftBack_InputValue > Missiondata.LeftFoot_Command.Ideal_Min_Druck && Inputdata.LeftBack_InputValue <= Missiondata.LeftFoot_Command.Ideal_Max_Druck);
//                break;
//            case "RV":
//                right_input_flag = (Inputdata.RightFront_InputValue > Missiondata.RightFoot_Command.Ideal_Min_Druck && Inputdata.RightFront_InputValue <= Missiondata.RightFoot_Command.Ideal_Max_Druck);
//                break;
//            case "RH":
//                right_input_flag = (Inputdata.RightBack_InputValue > Missiondata.RightFoot_Command.Ideal_Min_Druck && Inputdata.RightBack_InputValue <= Missiondata.RightFoot_Command.Ideal_Max_Druck);
//                break;
//            case "LV_RV":
//                right_input_flag = (Inputdata.LeftFront_InputValue > Missiondata.LeftFoot_Command.Ideal_Min_Druck && Inputdata.LeftFront_InputValue <= Missiondata.LeftFoot_Command.Ideal_Max_Druck) && (Inputdata.RightFront_InputValue > Missiondata.RightFoot_Command.Ideal_Min_Druck && Inputdata.RightFront_InputValue <= Missiondata.RightFoot_Command.Ideal_Max_Druck);
//                break;
//            case "LH_RH":
//                right_input_flag = (Inputdata.LeftBack_InputValue > Missiondata.LeftFoot_Command.Ideal_Min_Druck && Inputdata.LeftBack_InputValue <= Missiondata.LeftFoot_Command.Ideal_Max_Druck) && (Inputdata.RightBack_InputValue > Missiondata.RightFoot_Command.Ideal_Min_Druck && Inputdata.RightBack_InputValue <= Missiondata.RightFoot_Command.Ideal_Max_Druck);
//                break;
//            case "LV_RH":
//                right_input_flag = (Inputdata.LeftFront_InputValue > Missiondata.LeftFoot_Command.Ideal_Min_Druck && Inputdata.LeftFront_InputValue <= Missiondata.LeftFoot_Command.Ideal_Max_Druck) && (Inputdata.RightBack_InputValue > Missiondata.RightFoot_Command.Ideal_Min_Druck && Inputdata.RightBack_InputValue <= Missiondata.RightFoot_Command.Ideal_Max_Druck);
//                break;
//            case "LH_RV":
//                right_input_flag = (Inputdata.LeftBack_InputValue > Missiondata.LeftFoot_Command.Ideal_Min_Druck && Inputdata.LeftBack_InputValue <= Missiondata.LeftFoot_Command.Ideal_Max_Druck) && (Inputdata.RightFront_InputValue > Missiondata.RightFoot_Command.Ideal_Min_Druck && Inputdata.RightFront_InputValue <= Missiondata.RightFoot_Command.Ideal_Max_Druck);
//                break;
//            default: break;


//        }
//        return right_input_flag;
//    }

//    public void InputSlopeChecklist_Init()
//    {
//        leftfoot_right_input_flag = false;
//        Left_InputSlopeChecklist = new List<float>();
//        rightfoot_right_input_flag = false;
//        Right_InputSlopeChecklist = new List<float>();
//    }


//    public bool Check_Right_InputSlope(FootAreas_InputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        float leftinputvalue = 0.0f;
//        float rightinputvalue = 0.0f;

//        switch (Missiondata.Score_Type)
//        {
//            //{ "LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV" };
//            case "LV":
//                leftinputvalue = Inputdata.LeftFront_InputValue;
//                break;
//            case "LH":
//                leftinputvalue = Inputdata.LeftBack_InputValue;
//                break;
//            case "RV":
//                rightinputvalue = Inputdata.RightFront_InputValue;
//                break;
//            case "RH":
//                rightinputvalue = Inputdata.RightBack_InputValue;
//                break;
//            case "LV_RV":
//                leftinputvalue = Inputdata.LeftFront_InputValue;
//                rightinputvalue = Inputdata.RightFront_InputValue;
//                break;
//            case "LH_RH":
//                leftinputvalue = Inputdata.LeftBack_InputValue;
//                rightinputvalue = Inputdata.RightBack_InputValue;
//                break;
//            case "LV_RH":
//                leftinputvalue = Inputdata.LeftFront_InputValue;
//                rightinputvalue = Inputdata.RightBack_InputValue;
//                break;
//            case "LH_RV":
//                leftinputvalue = Inputdata.LeftBack_InputValue;
//                rightinputvalue = Inputdata.RightFront_InputValue;
//                break;
//            default: break;


//        }


//        if (Missiondata.Score_Type == "LV" && Missiondata.Score_Type == "LH")
//        {
//            rightfoot_right_input_flag = true;
//            if (leftfoot_right_input_flag == false)
//            {
//                if (Left_InputSlopeChecklist.Count < 3)
//                {
//                    Left_InputSlopeChecklist.Add(leftinputvalue);
//                    leftfoot_right_input_flag = false;
//                }
//                else if (Left_InputSlopeChecklist.Count == 3)
//                {
//                    ////Debug.Log("Leftfoot" + (Left_InputSlopeChecklist[2] - Left_InputSlopeChecklist[1]).ToString());
//                    if (Left_InputSlopeChecklist[2] - Left_InputSlopeChecklist[1] > SlopeCheck_Threshold && Left_InputSlopeChecklist[1] - Left_InputSlopeChecklist[0] > SlopeCheck_Threshold)
//                    {
//                        //right reaction
//                        leftfoot_right_input_flag = true;

//                    }
//                    else
//                    {
//                        Left_InputSlopeChecklist.RemoveAt(0);
//                        Left_InputSlopeChecklist.Add(leftinputvalue);
//                        leftfoot_right_input_flag = false;
//                    }

//                }
//                else //more than 3 elements
//                {
//                    //Debug.Log("Slope check is wrong!");

//                }
//            }
//            else
//            {
//                //Debug.Log(Missiondata.Score_Type + "left foot has right reacted!");
//            }


//        }
//        else if (Missiondata.Score_Type == "RV" && Missiondata.Score_Type == "RH")
//        {
//            leftfoot_right_input_flag = true;
//            if (rightfoot_right_input_flag == false)
//            {
//                if (Right_InputSlopeChecklist.Count < 3)
//                {
//                    Right_InputSlopeChecklist.Add(rightinputvalue);
//                    rightfoot_right_input_flag = false;
//                }
//                else if (Right_InputSlopeChecklist.Count == 3)
//                {
//                    ////Debug.Log("Rightfoot" + (Right_InputSlopeChecklist[2] - Right_InputSlopeChecklist[1]).ToString());
//                    if (Right_InputSlopeChecklist[2] - Right_InputSlopeChecklist[1] > SlopeCheck_Threshold && Right_InputSlopeChecklist[1] - Right_InputSlopeChecklist[0] > SlopeCheck_Threshold)
//                    {
//                        //right reaction
//                        rightfoot_right_input_flag = true;

//                    }
//                    else
//                    {
//                        Right_InputSlopeChecklist.RemoveAt(0);
//                        Right_InputSlopeChecklist.Add(rightinputvalue);
//                        rightfoot_right_input_flag = false;
//                    }

//                }
//                else //more than 3 elements
//                {
//                    //Debug.Log("Slope check is wrong!");

//                }
//            }
//            else
//            {
//                //Debug.Log(Missiondata.Score_Type + "right foot has right reacted!");
//            }

//        }
//        else
//        {
//            /*****************************************************************/
//            if (leftfoot_right_input_flag == false)
//            {
//                if (Left_InputSlopeChecklist.Count < 3)
//                {
//                    Left_InputSlopeChecklist.Add(leftinputvalue);
//                    leftfoot_right_input_flag = false;
//                }
//                else if (Left_InputSlopeChecklist.Count == 3)
//                {
//                    ////Debug.Log("Leftfoot" + (Left_InputSlopeChecklist[2] - Left_InputSlopeChecklist[1]).ToString());
//                    if (Left_InputSlopeChecklist[2] - Left_InputSlopeChecklist[1] > SlopeCheck_Threshold && Left_InputSlopeChecklist[1] - Left_InputSlopeChecklist[0] > SlopeCheck_Threshold)
//                    {
//                        //right reaction
//                        leftfoot_right_input_flag = true;

//                    }
//                    else
//                    {
//                        Left_InputSlopeChecklist.RemoveAt(0);
//                        Left_InputSlopeChecklist.Add(leftinputvalue);
//                        leftfoot_right_input_flag = false;
//                    }

//                }
//                else //more than 3 elements
//                {
//                    //Debug.Log("Slope check is wrong!");

//                }
//            }
//            else
//            {
//                //Debug.Log(Missiondata.Score_Type + "left foot has right reacted!");
//            }

//            /*****************************************************************/
//            if (rightfoot_right_input_flag == false)
//            {
//                if (Right_InputSlopeChecklist.Count < 3)
//                {
//                    Right_InputSlopeChecklist.Add(rightinputvalue);
//                    rightfoot_right_input_flag = false;
//                }
//                else if (Right_InputSlopeChecklist.Count == 3)
//                {
//                    ////Debug.Log("Rightfoot" + (Right_InputSlopeChecklist[2] - Right_InputSlopeChecklist[1]).ToString());
//                    if (Right_InputSlopeChecklist[2] - Right_InputSlopeChecklist[1] > SlopeCheck_Threshold && Right_InputSlopeChecklist[1] - Right_InputSlopeChecklist[0] > SlopeCheck_Threshold)
//                    {
//                        //right reaction
//                        rightfoot_right_input_flag = true;

//                    }
//                    else
//                    {
//                        Right_InputSlopeChecklist.RemoveAt(0);
//                        Right_InputSlopeChecklist.Add(rightinputvalue);
//                        rightfoot_right_input_flag = false;
//                    }

//                }
//                else //more than 3 elements
//                {
//                    //Debug.Log("Slope check is wrong!");

//                }
//            }
//            else
//            {
//                //Debug.Log(Missiondata.Score_Type + "right foot has right reacted!");
//            }
//        }

//        if (leftfoot_right_input_flag == true && rightfoot_right_input_flag == true)
//        {
//            return true;
//        }
//        else
//        {
//            return false;
//        }

//    }




//    public bool Check_Right_Release(FootAreas_InputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        bool right_release_flag = false;

//        switch (Missiondata.Score_Type)
//        {
//            //{ "LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV" };
//            case "LV":
//                right_release_flag = Inputdata.LeftFront_InputValue <= Missiondata.LeftFoot_Command.Null_Druck;
//                break;
//            case "LH":
//                right_release_flag = Inputdata.LeftBack_InputValue <= Missiondata.LeftFoot_Command.Null_Druck;
//                break;
//            case "RV":
//                right_release_flag = Inputdata.RightFront_InputValue <= Missiondata.RightFoot_Command.Null_Druck;
//                break;
//            case "RH":
//                right_release_flag = Inputdata.RightBack_InputValue <= Missiondata.RightFoot_Command.Null_Druck;
//                break;
//            case "LV_RV":
//                right_release_flag = (Inputdata.LeftFront_InputValue <= Missiondata.LeftFoot_Command.Null_Druck) && (Inputdata.RightFront_InputValue <= Missiondata.RightFoot_Command.Null_Druck);
//                break;
//            case "LH_RH":
//                right_release_flag = (Inputdata.LeftBack_InputValue <= Missiondata.LeftFoot_Command.Null_Druck) && (Inputdata.RightBack_InputValue <= Missiondata.RightFoot_Command.Null_Druck);
//                break;
//            case "LV_RH":
//                right_release_flag = (Inputdata.LeftFront_InputValue <= Missiondata.LeftFoot_Command.Null_Druck) && (Inputdata.RightBack_InputValue <= Missiondata.RightFoot_Command.Null_Druck);
//                break;
//            case "LH_RV":
//                right_release_flag = (Inputdata.LeftBack_InputValue <= Missiondata.LeftFoot_Command.Null_Druck) && (Inputdata.RightFront_InputValue <= Missiondata.RightFoot_Command.Null_Druck);
//                break;
//            default: break;


//        }
//        return right_release_flag;
//    }



//}

//public partial class FBS_Model : FBS_MainAppElement
//{
//    private List<string> Task_Parts1 = new List<string> { "LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV" };
//    private List<string> Task_Parts2 = new List<string> { "LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV" };
//    private List<string> Task_Parts3 = new List<string> { "RV", "LV", "LH_RH", "LV_RV", "LH_RV", "RH", "LV_RH", "LH" };
//    private List<string> Task_Parts4 = new List<string> { "LH_RV", "LH_RH", "LV_RH", "LH_RV", "LV_RV", "LH_RH", "LV_RH", "LV_RV" };
//    private List<string> Task_Parts5 = new List<string> { "LH_RV", "LV_RV", "LV_RH", "LH_RH" };
//    private List<int> Task_Parts3_Level = new List<int> { 3, 2, 1, 3, 2, 1, 3, 2 };
//    private List<int> Task_Parts4_Level = new List<int> { 3, 2, 1, 3, 3, 2, 3, 1, 1, 3, 3, 2, 1, 3, 2, 1 };



//    public int Tutorial_Step11_TaskNum = 0;


//    public void FBS_Missions_ReStart_Init()
//    {

//        FBS_MainApp.FBS_model.Task_Num = 0;
//        FBS_MainApp.FBS_model.Game_Status = "Init";

//        Task_Parts1 = new List<string> { "LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV" };
//        Task_Parts2 = new List<string> { "LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV" };
//        Task_Parts3 = new List<string> { "RV", "LV", "LH_RH", "LV_RV", "LH_RV", "RH", "LV_RH", "LH" };
//        Task_Parts4 = new List<string> { "LH_RV", "LH_RH", "LV_RH", "LH_RV", "LV_RV", "LH_RH", "LV_RH", "LV_RV" };
//        Task_Parts5 = new List<string> { "LH_RV", "LV_RV", "LV_RH", "LH_RH" };

//        Task_Parts3_Level = new List<int> { 3, 2, 1, 3, 2, 1, 3, 2 };
//        Task_Parts4_Level = new List<int> { 3, 2, 1, 3, 3, 2, 3, 1, 1, 3, 3, 2, 1, 3, 2, 1 };
//    }


//    public void FBS_Mission_Creation_Fun()
//    {
//        Score.Command LeftfootCommand = new Score.Command();
//        Score.Command RightfootCommand = new Score.Command();
//        int index = 0;
//        string task_footarea = string.Empty;
//        if (FBS_MainApp.FBS_model.Task_Num >= 1 && FBS_MainApp.FBS_model.Task_Num <= 8)
//        {
//            index = Task_Num - 1;
//            //index = UnityEngine.Random.Range(0, FBS_MainApp.FBS_model.Task_Parts1.Count);
//            task_footarea = FBS_MainApp.FBS_model.Task_Parts1[index];
//            switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//            {
//                case "LV":
//                    LeftfootCommand.Command_Init("LV", 1, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    break;
//                case "LH":
//                    LeftfootCommand.Command_Init("LH", 1, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    break;
//                case "RV":
//                    RightfootCommand.Command_Init("RV", 1, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    break;
//                case "RH":
//                    RightfootCommand.Command_Init("RH", 1, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    break;
//                case "LV_RV":
//                    LeftfootCommand.Command_Init("LV", 1, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    RightfootCommand.Command_Init("RV", 1, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    break;
//                case "LH_RH":
//                    LeftfootCommand.Command_Init("LH", 1, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    RightfootCommand.Command_Init("RH", 1, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    break;
//                case "LV_RH":
//                    LeftfootCommand.Command_Init("LV", 1, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    RightfootCommand.Command_Init("RH", 1, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    break;
//                case "LH_RV":
//                    LeftfootCommand.Command_Init("LH", 1, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    RightfootCommand.Command_Init("RV", 1, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                    break;
//                default:
//                    break;
//            }
//            FBS_MainApp.FBS_model.FBS_ScoreMissionData = new Score.FBS_MissionData(FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_Parts1[index], LeftfootCommand, RightfootCommand);
//            //FBS_MainApp.FBS_model.Task_Parts1.Remove(task_footarea);
//        }
//        else if (FBS_MainApp.FBS_model.Task_Num >= 9 && FBS_MainApp.FBS_model.Task_Num <= 16)
//        {
//            index = Task_Num - 9;

//            //index = UnityEngine.Random.Range(0, FBS_MainApp.FBS_model.Task_Parts2.Count);
//            task_footarea = FBS_MainApp.FBS_model.Task_Parts2[index];
//            switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//            {
//                case "LV":
//                    LeftfootCommand.Command_Init("LV", 2, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    break;
//                case "LH":
//                    LeftfootCommand.Command_Init("LH", 2, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    break;
//                case "RV":
//                    RightfootCommand.Command_Init("RV", 2, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    break;
//                case "RH":
//                    RightfootCommand.Command_Init("RH", 2, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    break;
//                case "LV_RV":
//                    LeftfootCommand.Command_Init("LV", 2, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    RightfootCommand.Command_Init("RV", 2, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    break;
//                case "LH_RH":
//                    LeftfootCommand.Command_Init("LH", 2, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    RightfootCommand.Command_Init("RH", 2, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    break;
//                case "LV_RH":
//                    LeftfootCommand.Command_Init("LV", 2, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    RightfootCommand.Command_Init("RH", 2, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    break;
//                case "LH_RV":
//                    LeftfootCommand.Command_Init("LH", 2, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    RightfootCommand.Command_Init("RV", 2, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                    break;
//                default:
//                    break;
//            }

//            FBS_MainApp.FBS_model.FBS_ScoreMissionData = new Score.FBS_MissionData(FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_Parts2[index], LeftfootCommand, RightfootCommand);
//            //FBS_MainApp.FBS_model.Task_Parts2.Remove(task_footarea);


//        }
//        else if (FBS_MainApp.FBS_model.Task_Num >= 17 && FBS_MainApp.FBS_model.Task_Num <= 24)
//        {
//            index = Task_Num - 17;

//            //index = UnityEngine.Random.Range(0, FBS_MainApp.FBS_model.Task_Parts3.Count);
//            task_footarea = FBS_MainApp.FBS_model.Task_Parts3[index];

//            //int level_index_1 = UnityEngine.Random.Range(0, FBS_MainApp.FBS_model.Task_Parts3_Level.Count);
//            int level_index_1 = Task_Num - 17;
//            int level_3 = FBS_MainApp.FBS_model.Task_Parts3_Level[level_index_1];

//            if (level_3 == 1)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LH":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "RV":
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "RH":
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LV_RV":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LH_RH":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LV_RH":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LH_RV":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }
//            else if (level_3 == 2)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LH":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "RV":
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "RH":
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LV_RV":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LH_RH":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LV_RH":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LH_RV":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }
//            else if (level_3 == 3)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LH":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "RV":
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "RH":
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LV_RV":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LH_RH":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LV_RH":
//                        LeftfootCommand.Command_Init("LV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        RightfootCommand.Command_Init("RH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LH_RV":
//                        LeftfootCommand.Command_Init("LH", level_3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        RightfootCommand.Command_Init("RV", level_3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }

//            FBS_MainApp.FBS_model.FBS_ScoreMissionData = new Score.FBS_MissionData(FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_Parts3[index], LeftfootCommand, RightfootCommand);
//            //FBS_MainApp.FBS_model.Task_Parts3.Remove(task_footarea);
//            //FBS_MainApp.FBS_model.Task_Parts3_Level.Remove(level_3);


//        }
//        else if (FBS_MainApp.FBS_model.Task_Num >= 25 && FBS_MainApp.FBS_model.Task_Num <= 32)
//        {
//            index = Task_Num - 25;

//            //index = UnityEngine.Random.Range(0, FBS_MainApp.FBS_model.Task_Parts4.Count);
//            task_footarea = FBS_MainApp.FBS_model.Task_Parts4[index];

//            //int level_index_2 = UnityEngine.Random.Range(0, FBS_MainApp.FBS_model.Task_Parts4_Level.Count / 2);
//            int level_index_2 = Task_Num - 25;
//            int level_4_left = FBS_MainApp.FBS_model.Task_Parts4_Level[level_index_2 * 2];
//            int level_4_right = FBS_MainApp.FBS_model.Task_Parts4_Level[level_index_2 * 2 + 1];

//            if (level_4_left == 1)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV_RV":
//                        LeftfootCommand.Command_Init("LV", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LH_RH":
//                        LeftfootCommand.Command_Init("LH", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LV_RH":
//                        LeftfootCommand.Command_Init("LV", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LH_RV":
//                        LeftfootCommand.Command_Init("LH", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }
//            else if (level_4_left == 2)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV_RV":
//                        LeftfootCommand.Command_Init("LV", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LH_RH":
//                        LeftfootCommand.Command_Init("LH", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LV_RH":
//                        LeftfootCommand.Command_Init("LV", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LH_RV":
//                        LeftfootCommand.Command_Init("LH", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }
//            else if (level_4_left == 3)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV_RV":
//                        LeftfootCommand.Command_Init("LV", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LH_RH":
//                        LeftfootCommand.Command_Init("LH", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LV_RH":
//                        LeftfootCommand.Command_Init("LV", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LH_RV":
//                        LeftfootCommand.Command_Init("LH", level_4_left, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }

//            if (level_4_right == 1)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV_RV":
//                        RightfootCommand.Command_Init("RV", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LH_RH":
//                        RightfootCommand.Command_Init("RH", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LV_RH":
//                        RightfootCommand.Command_Init("RH", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case "LH_RV":
//                        RightfootCommand.Command_Init("RV", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }
//            else if (level_4_right == 2)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV_RV":
//                        RightfootCommand.Command_Init("RV", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LH_RH":
//                        RightfootCommand.Command_Init("RH", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LV_RH":
//                        RightfootCommand.Command_Init("RH", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case "LH_RV":
//                        RightfootCommand.Command_Init("RV", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }
//            else if (level_4_right == 3)
//            {
//                switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//                {
//                    case "LV_RV":
//                        RightfootCommand.Command_Init("RV", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LH_RH":
//                        RightfootCommand.Command_Init("RH", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LV_RH":
//                        RightfootCommand.Command_Init("RH", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    case "LH_RV":
//                        RightfootCommand.Command_Init("RV", level_4_right, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//            }


//            FBS_MainApp.FBS_model.FBS_ScoreMissionData = new Score.FBS_MissionData(FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_Parts4[index], LeftfootCommand, RightfootCommand);
//            //FBS_MainApp.FBS_model.Task_Parts4.Remove(task_footarea);
//            //FBS_MainApp.FBS_model.Task_Parts4_Level.Remove(level_4_left);
//            //FBS_MainApp.FBS_model.Task_Parts4_Level.Remove(level_4_right);
//        }
//        else if (FBS_MainApp.FBS_model.Task_Num >= 33 && FBS_MainApp.FBS_model.Task_Num <= 36)
//        {
//            index = Task_Num - 33;
//            //index = UnityEngine.Random.Range(0, FBS_MainApp.FBS_model.Task_Parts1.Count);
//            task_footarea = FBS_MainApp.FBS_model.Task_Parts5[index];
//            switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//            {
//                case "LV_RV":
//                    LeftfootCommand.Command_Init("LV", 3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                    RightfootCommand.Command_Init("RV", 3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                    break;
//                case "LH_RH":
//                    LeftfootCommand.Command_Init("LH", 3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                    RightfootCommand.Command_Init("RH", 3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                    break;
//                case "LV_RH":
//                    LeftfootCommand.Command_Init("LV", 3, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                    RightfootCommand.Command_Init("RH", 3, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                    break;
//                case "LH_RV":
//                    LeftfootCommand.Command_Init("LH", 3, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                    RightfootCommand.Command_Init("RV", 3, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                    break;
//                default:
//                    break;
//            }
//            FBS_MainApp.FBS_model.FBS_ScoreMissionData = new Score.FBS_MissionData(FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_Parts5[index], LeftfootCommand, RightfootCommand);
//            //FBS_MainApp.FBS_model.Task_Parts5.Remove(task_footarea);

//        }


//    }

//    public void FBS_Mission_Tutorial_Specificly_Creation_Fun(string Type, int leftfoot_pressurelevel, int rightfoot_pressurelevel)
//    {
//        Score.Command LeftfootCommand = new Score.Command();
//        Score.Command RightfootCommand = new Score.Command();

//        string task_footarea = Type;

//        switch (task_footarea)//index is from 0~7, but the task is from 1 ~ 8
//        {
//            case "LV":
//                switch (leftfoot_pressurelevel)
//                {
//                    case 1:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                break;
//            case "LH":
//                switch (leftfoot_pressurelevel)
//                {
//                    case 1:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                break;
//            case "RV":
//                switch (rightfoot_pressurelevel)
//                {
//                    case 1:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                break;
//            case "RH":
//                switch (rightfoot_pressurelevel)
//                {
//                    case 1:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                break;
//            case "LV_RV":
//                switch (leftfoot_pressurelevel)
//                {
//                    case 1:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                switch (rightfoot_pressurelevel)
//                {
//                    case 1:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                break;
//            case "LH_RH":
//                switch (leftfoot_pressurelevel)
//                {
//                    case 1:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                switch (rightfoot_pressurelevel)
//                {
//                    case 1:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                break;
//            case "LV_RH":
//                switch (leftfoot_pressurelevel)
//                {
//                    case 1:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        LeftfootCommand.Command_Init("LV", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                switch (rightfoot_pressurelevel)
//                {
//                    case 1:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        RightfootCommand.Command_Init("RH", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                break;
//            case "LH_RV":
//                switch (leftfoot_pressurelevel)
//                {
//                    case 1:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        LeftfootCommand.Command_Init("LH", leftfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.LeftBackFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                switch (rightfoot_pressurelevel)
//                {
//                    case 1:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value, FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value);
//                        break;
//                    case 2:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value, FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value);
//                        break;
//                    case 3:
//                        RightfootCommand.Command_Init("RV", rightfoot_pressurelevel, FBS_MainApp.FBS_model.NullInput_Balance.RightFrontFoot_BalanceValue, FBS_MainApp.FBS_model.Get_Max_Redlevel_Value, FBS_MainApp.FBS_model.Get_Min_Redlevel_Value);
//                        break;
//                    default:
//                        break;
//                }
//                break;
//            default:
//                break;
//        }
//        FBS_MainApp.FBS_model.FBS_ScoreMissionData = new Score.FBS_MissionData(FBS_MainApp.FBS_model.Task_Num, task_footarea, LeftfootCommand, RightfootCommand);




//    }
//}
//public partial class FBS_Model : FBS_MainAppElement
//{
//    public bool Score_Calculated_Flag = false;
//    public bool ScoreData_SavedFlag = false;

//    public bool Model_Save()
//    {
//        if (this.FBS_ScoreData == null || this.FBS_ScoreData.FBS_MissionData_List == null || this.FBS_ScoreData.FBS_MissionData_List.Count == 0)
//        {
//            ////throw new ArgumentNullException(" this.FBS_ScoreData is empty to save！");
//            //Debug.Log(" this.FBS_ScoreData is empty to save！");
//            return false;
//        }
//        else
//        {
//            System.Text.StringBuilder sb = new StringBuilder();
//            /******************************************************************************************************************/
//            //---------First part, player data
//            /******************************************************************************************************************/
//            try
//            {
//                MainGameDataContainer Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
//                if (Gamedatacontainer.Userdata == null)
//                {
//                    sb.Append("Anonymous Player");
//                    sb.Append(", ");
//                    sb.AppendLine();
//                    sb.Append(System.DateTime.Now.ToString());
//                    sb.Append(", ");
//                    sb.AppendLine();
//                }
//                else
//                {
//                    Game.PlayerData Playerdata = Gamedatacontainer.Userdata;
//                    //save the variable' names
//                    foreach (System.Reflection.PropertyInfo info in Playerdata.GetType().GetProperties())
//                    {
//                        sb.Append(info.Name);
//                        sb.Append(", ");
//                    }
//                    sb.AppendLine();
//                    //save the value
//                    foreach (System.Reflection.PropertyInfo info in Playerdata.GetType().GetProperties())
//                    {
//                        object value = info.GetValue(Playerdata, null);
//                        sb.Append(value);
//                        sb.Append(", ");
//                    }
//                    sb.AppendLine();
//                    sb.Append(System.DateTime.Now.ToString());
//                    sb.Append(", ");
//                    sb.AppendLine();
//                    sb.Append("Ergebnis");
//                    sb.AppendLine();
//                }
//            }
//            catch (System.Exception MyreceiverException)
//            {
//                //Debug.Log(this.gameObject.name + " user data is missing! ");
//                //Debug.Log(MyreceiverException);
//                return false;
//            }
//            /******************************************************************************************************************/
//            //---------Second part, summary data
//            /******************************************************************************************************************/
//            //save the variable' names
//            System.Text.StringBuilder headlines = new StringBuilder();
//            System.Text.StringBuilder values = new StringBuilder();
//            foreach (System.Reflection.PropertyInfo info in this.FBS_ScoreData.GetType().GetProperties())
//            {
//                if (info.Name.Substring(0, 6) == "Score_")
//                {
//                    headlines.Append(info.Name.Remove(0, 6));
//                    headlines.Append(", ");
//                    object value = info.GetValue(this.FBS_ScoreData, null);
//                    values.Append(value);
//                    values.Append(", ");
//                }
//            }
//            headlines.AppendLine();
//            values.AppendLine();
//            sb.Append(headlines);
//            sb.Append(values);
//            sb.AppendLine();
//            sb.Append("Aufgaben data");
//            sb.AppendLine();
//            /******************************************************************************************************************/
//            //---------Third part, tasks data
//            /******************************************************************************************************************/
//            if (this.FBS_ScoreData.FBS_MissionData_List.Count == 0)
//            {
//                //Debug.Log(" this.FBS_ScoreData.FBS_MissionData_List is empty to save！");
//            }
//            else
//            {
//                //----------------------------
//                //Normal data
//                //----------------------------
//                foreach (Score.FBS_MissionData FBS_missiondata in this.FBS_ScoreData.FBS_MissionData_List)
//                {
//                    headlines = new StringBuilder();
//                    values = new StringBuilder();
//                    foreach (System.Reflection.PropertyInfo info in FBS_missiondata.GetType().GetProperties())
//                    {
//                        if (info.Name.Substring(0, 6) == "Score_")
//                        {
//                            headlines.Append(info.Name.Remove(0, 6));
//                            headlines.Append(", ");
//                            object value = info.GetValue(FBS_missiondata, null);
//                            values.Append(value);
//                            values.Append(", ");
//                        }
//                    }
//                    headlines.AppendLine();
//                    values.AppendLine();
//                    sb.Append(headlines);
//                    sb.Append(values);
//                    sb.AppendLine();
//                }
//                //----------------------------
//                //List data
//                //----------------------------
//                System.Text.StringBuilder listbuilder = new StringBuilder();

//                foreach (Score.FBS_MissionData FBS_missiondata in this.FBS_ScoreData.FBS_MissionData_List)
//                {
//                    listbuilder = new StringBuilder();
//                    listbuilder.Append(FBS_missiondata.Score_Aufgabe);
//                    listbuilder.Append(", ");
//                    listbuilder.AppendLine();
//                    foreach (System.Reflection.PropertyInfo info in FBS_missiondata.GetType().GetProperties())
//                    {
//                        /////////////////left foot command
//                        listbuilder.Append("LeftFoot_Command");
//                        listbuilder.Append("GetSList_PressureValue_List".Remove(0, 9));
//                        listbuilder.Append(", ");
//                        foreach (Vector2 vect2 in FBS_missiondata.LeftFoot_Command.GetSList_PressureValue_List)
//                        {
//                            listbuilder.Append(vect2.x.ToString("0.00"));
//                            listbuilder.Append(", ");
//                        }
//                        listbuilder.AppendLine();
//                        foreach (Vector2 vect2 in FBS_missiondata.LeftFoot_Command.GetSList_PressureValue_List)
//                        {
//                            listbuilder.Append(vect2.y.ToString("0.00"));
//                            listbuilder.Append(", ");
//                        }
//                        listbuilder.AppendLine();
//                        /////////////////right foot command
//                        listbuilder.Append("RightFoot_Command");
//                        listbuilder.Append("GetSList_PressureValue_List".Remove(0, 9));
//                        listbuilder.Append(", ");
//                        foreach (Vector2 vect2 in FBS_missiondata.RightFoot_Command.GetSList_PressureValue_List)
//                        {
//                            listbuilder.Append(vect2.x.ToString("0.00"));
//                            listbuilder.Append(", ");
//                        }
//                        listbuilder.AppendLine();
//                        foreach (Vector2 vect2 in FBS_missiondata.RightFoot_Command.GetSList_PressureValue_List)
//                        {
//                            listbuilder.Append(vect2.y.ToString("0.00"));
//                            listbuilder.Append(", ");
//                        }
//                        listbuilder.AppendLine();

//                    }
//                    sb.Append(listbuilder);
//                    sb.AppendLine();
//                }
//                sb.AppendLine();
//            }
//            /******************************************************************************************************************/
//            //---------last part, save the string builder into file
//            /******************************************************************************************************************/
//            try
//            {
//                var path1 = System.IO.Path.Combine(Application.persistentDataPath, "ScoreData");
//                string CSV_filename_1 = "/" + (System.DateTime.Now.ToString()).Replace(":", "") + this.gameObject.name + ".csv";
//                XmlIO.Save<String>(path1 + CSV_filename_1, sb.ToString());
//                //Debug.Log(this.gameObject.name + " is saved successfully! ");
//                return true;
//            }
//            catch (System.Exception MyreceiverException)
//            {
//                //Debug.Log(this.gameObject.name + "  save failed! ");
//                //Debug.Log(MyreceiverException);
//                return false;
//            }

//        }
//    }


//}