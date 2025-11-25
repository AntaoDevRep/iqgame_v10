
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public partial class FBS_2_View : FbsElement
{
    private const float ARROW_MAX_Y = 360.0f;
    private const float ARROW_MIN_Y = -330.0f;
    private const float ARROW_Y_CHANGE_SPEED = 3.0f;
    private const float TASK_DURATION = 4.5f;

    [Header("Practice/Game panels")]
    public GameObject PracticePanel;
    public GameObject GamePanel;
    [Header("Text field displaying the number of the current task")]
    public Text GameTaskNumberText;
    [Header("Black arrows indicating the realtime pressures")]
    public GameObject LeftArrow;
    public GameObject RightArrow;
    [Header("Colorful circles and black rectangles presenting the task requirements")]
    public GameObject LeftMtkGreen;
    public GameObject LeftCalGreen;
    public GameObject LeftMtkYellow;
    public GameObject LeftCalYellow;
    public GameObject RightMtkGreen;
    public GameObject RightCalGreen;
    public GameObject RightMtkYellow;
    public GameObject RightCalYellow;
    [Header("Texts describing the task phases")]
    public GameObject ReactionPhaseText;
    public GameObject ExecutionPhaseText;
    public GameObject ReleasePhaseText;
    [Header("Countdown showing the rest time of execution phase")]
    public GameObject CountdownTimer;
    public Text CountdownText;
    [Header("Countdown showing the correct pressure during the execution phase")]
    public GameObject Smiley;
    [Header("Countdown showing the success of the task")]
    public GameObject Checkmark;
    [Header("Game Audio Resources")]
    public GameObject GameStartAudio;
    public GameObject NoWelcomeGameStartAudio;
    public GameObject GameEndAudio;
    [Header("Game start&end panel")]
    public GameObject LoadGamePanel;
    public GameObject GameFinishedPanel;

    [Header("A foot image showing which foot is needed for the next task")]
    public GameObject LeftFootIndicator;
    public GameObject RightFootIndicator;

    [Header("Difficulty Level Indicator in the Game Panel")]
    public DifficultyLevelIndicator MyDifficultyLevelIndicator;


    /// <summary>
    /// set up the enabled panel according to the game status (tutorial, game or finished...)
    /// </summary>
    /// <param name="status"></param>
    public void SetUpPanel(FbsGameStatus status)
    {
        switch (status)
        {
            case FbsGameStatus.TUTORIAL:
                PracticePanel.SetActive(true);
                GamePanel.SetActive(false);
                break;
            case FbsGameStatus.GAME:
                PracticePanel.SetActive(false);
                GamePanel.SetActive(true);
                break;
            case FbsGameStatus.FINISHED:
                PracticePanel.SetActive(false);
                GamePanel.SetActive(false);
                break;
        }
    }

    public float PlayGameStartAudio()
    {
        GameStartAudio.SetActive(true);
        NoWelcomeGameStartAudio.SetActive(false);
        GameEndAudio.SetActive(false);
        return GameStartAudio.GetComponentInChildren<AudioSource>().clip.length;
    }

    public float PlayNoWelcomeGameStartAudio()
    {
        GameStartAudio.SetActive(false);
        NoWelcomeGameStartAudio.SetActive(true);
        GameEndAudio.SetActive(false);
        return NoWelcomeGameStartAudio.GetComponentInChildren<AudioSource>().clip.length;
    }

    public float PlayGameEndAudio()
    {
        GameStartAudio.SetActive(false);
        NoWelcomeGameStartAudio.SetActive(false);
        GameEndAudio.SetActive(true);
        return GameEndAudio.GetComponentInChildren<AudioSource>().clip.length;
    }

    /// <summary>
    /// show the number of the current task
    /// </summary>
    /// <param name="current">number of the current task</param>
    /// <param name="total">number of the total tasks</param>
    public void ShowTaskNumber(int current, int total)
    {
        GameTaskNumberText.text = "Belastungsspiel " + current + "/" + total;
    }

    /// <summary>
    /// UI functions: set up the status of colorful circles and black rectangles presenting the task requirements
    /// </summary>
    /// <param name="order"></param>
    public void ShowTaskRequiredPressureLevelsAndAreas(FbsFeetOrder order)
    {
        if (order.LeftFootOrder.FootRegion == FootRegions.empty || order.LeftFootOrder.FootPressure == PressureLevels.empty)
        {
            LeftMtkGreen.SetActive(false);
            LeftCalGreen.SetActive(false);
            LeftMtkYellow.SetActive(false);
            LeftCalYellow.SetActive(false);
        }
        else
        {
            if (order.LeftFootOrder.FootRegion == FootRegions.lf && order.LeftFootOrder.FootPressure == PressureLevels.low)
            {
                LeftMtkGreen.SetActive(true);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            }
            else if (order.LeftFootOrder.FootRegion == FootRegions.lf && order.LeftFootOrder.FootPressure == PressureLevels.middle)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(true);
                LeftCalYellow.SetActive(false);
            }
            else if (order.LeftFootOrder.FootRegion == FootRegions.lb && order.LeftFootOrder.FootPressure == PressureLevels.low)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(true);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            }
            else if (order.LeftFootOrder.FootRegion == FootRegions.lb && order.LeftFootOrder.FootPressure == PressureLevels.middle)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(true);
            }
            else
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            }
        }

        if (order.RightFootOrder.FootRegion == FootRegions.empty || order.RightFootOrder.FootPressure == PressureLevels.empty)
        {
            RightMtkGreen.SetActive(false);
            RightCalGreen.SetActive(false);
            RightMtkYellow.SetActive(false);
            RightCalYellow.SetActive(false);
        }
        else
        {
            if (order.RightFootOrder.FootRegion == FootRegions.rf && order.RightFootOrder.FootPressure == PressureLevels.low)
            {
                RightMtkGreen.SetActive(true);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rf && order.RightFootOrder.FootPressure == PressureLevels.middle)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(true);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rb && order.RightFootOrder.FootPressure == PressureLevels.low)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(true);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rb && order.RightFootOrder.FootPressure == PressureLevels.middle)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(true);
            }
            else
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
        }
    }

    /// <summary>
    /// UI functions: change the staus of the text describing the task phases
    /// </summary>
    /// <param name="order"></param>
    public void ShowTaskStatusText(bool reaction, bool execution, bool release)
    {
        ReactionPhaseText.SetActive(reaction);
        ExecutionPhaseText.SetActive(execution);
        ReleasePhaseText.SetActive(release);
    }

    /// <summary>
    /// UI functions: update the positions of the left and right arrows according to the measured pressure values
    /// </summary>
    /// <param name="leftPre"></param>
    /// <param name="rightPre"></param>
    public void MoveArrowBasedOnPressure(float leftPre, float rightPre)
    {
        Vector3 leftArrowPos = LeftArrow.gameObject.transform.localPosition;
        if (leftPre > PressureNormalizationThresholds.PRE_MAX)
        {
            leftArrowPos.y = ARROW_MAX_Y;
        }
        else if (leftPre < PressureNormalizationThresholds.PRE_MIN)
        {
            leftArrowPos.y = ARROW_MIN_Y;
        }
        else
        {
            leftArrowPos.y = ARROW_MIN_Y + (leftPre - PressureNormalizationThresholds.PRE_MIN) / (PressureNormalizationThresholds.PRE_MAX - PressureNormalizationThresholds.PRE_MIN) * (ARROW_MAX_Y - ARROW_MIN_Y);
        }
        LeftArrow.gameObject.transform.localPosition = leftArrowPos;


        Vector3 rightArrowPos = RightArrow.gameObject.transform.localPosition;
        if (rightPre > PressureNormalizationThresholds.PRE_MAX)
        {
            rightArrowPos.y = ARROW_MAX_Y;
        }
        else if (rightPre < PressureNormalizationThresholds.PRE_MIN)
        {
            rightArrowPos.y = ARROW_MIN_Y;
        }
        else
        {
            rightArrowPos.y = ARROW_MIN_Y + (rightPre - PressureNormalizationThresholds.PRE_MIN) / (PressureNormalizationThresholds.PRE_MAX - PressureNormalizationThresholds.PRE_MIN) * (ARROW_MAX_Y - ARROW_MIN_Y);
        }
        RightArrow.gameObject.transform.localPosition = rightArrowPos;
    }

    /// <summary>
    /// UI function: show the rest time of the required execution phase
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="executedTime"></param>
    public void ShowTimeRestClock(bool enable, float executedTime)
    {
        if (enable)
        {
            this.CountdownTimer.gameObject.SetActive(true);
            this.CountdownText.text = ((int)executedTime).ToString();
        }
        else
        {
            this.CountdownTimer.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// UI function: show a smiley that indicating the correct applied pressures
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="taskOrder"></param>
    public void ShowSmiley(bool enable, FbsFeetOrder taskOrder)
    {
        if (enable)
        {
            if (taskOrder.OutOfRange)
            {
                this.Smiley.SetActive(false);
            }
            else
            {
                float scale = (taskOrder.ExecutionTime - taskOrder.ErrorTime) / FbsConsts.TASK_EXECUTION_DURATION;
                this.Smiley.transform.localScale = new Vector3(scale, scale, 1.0f);
                this.Smiley.SetActive(true);
            }
        }
        else
        {
            this.Smiley.SetActive(false);
            this.Smiley.transform.localScale = new Vector3(0, 0, 0);
        }
    }

    /// <summary>
    /// UI function: show a check mark if the task is finished
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="disappearAni"></param>
    public void ShowCheckMark(bool enable, bool disappearAni)
    {
        this.Checkmark.SetActive(enable);
        this.Checkmark.GetComponentInChildren<Animator>().SetBool("disappear", disappearAni);
    }

    /// <summary>
    /// enable or disable the loading game panel
    /// </summary>
    /// <param name="activated"></param>
    public void SetUpLoadGamePanel(bool activated)
    {
        LoadGamePanel.SetActive(activated);
    }

    /// <summary>
    /// enable or disable the GameFinishedPanel
    /// </summary>
    /// <param name="activated"></param>
    public void SetUpGameFinishedPanel(bool activated)
    {
        GameFinishedPanel.SetActive(activated);
    }

    /// <summary>
    /// set up the foot side indicator that shows which foot is needed for the next task
    /// </summary>
    /// <param name="activate">true or false</param>
    /// <param name="side">left or right</param>
    public void ControlFootSideIndicator(bool activate, string side)
    {
        //Debug.Log(activate + side);
        if (activate)
        {
            if (side == "left")
            {
                LeftFootIndicator.SetActive(true);
                RightFootIndicator.SetActive(false);
            }
            else if (side == "right")
            {
                LeftFootIndicator.SetActive(false);
                RightFootIndicator.SetActive(true);
            }
            else if (side == "both")
            {
                LeftFootIndicator.SetActive(true);
                RightFootIndicator.SetActive(true);
            }
        }
        else
        {
            LeftFootIndicator.SetActive(false);
            RightFootIndicator.SetActive(false);
        }
    }
}
