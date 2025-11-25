using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;

public partial class FBS_2_Model : FbsElement
{
    public Score.FBS_Data FbsData;

    [Header("Difficulty related parameter 1: add animation or audio feedback in real time by wrong applied pressure areas or too long reaction time")]
    public bool ErrorAudioReminderActivated = false; // 
    [Header("Difficulty related parameter 2: how complex is the game task, including all foot regions, pressure levels, ect")]
    public int TaskComplexity = 2; // 1: include tasks with one foot area; 2: plus both heels or forefeet; 3: plus left heel + right forefoot...
    [Header("A value indicating the current difficulty level")]
    public int DifficultyLevel = 0; // -1: easy, 0: normal, 1: hard
    [Header("Values impact when the difficulty level will be changed")]
    public int SwitchDifficultyLevelSucceedTimes = 2; // if [SwitchDifficultyLevelSucceedTimes] tasks were continously succeed, then increase the difficuly level
    public int SwitchDifficultyLevelFailedTimes = 2; // if [SwitchDifficultyLevelSucceedTimes] tasks were continously failed, then decrease the difficuly level
    public int NumberConsecutiveSuccesses = 0; // number of consecutive successes
    public int NumberConsecutiveFailures = 0; // number of consecutive failures    
    public List<int> AllTasksDifficultyLevels = new List<int>();

    /// <summary>
    ///  change the difficulty level and update the difficulty indicator on the scene view
    /// </summary>
    /// <param name="level"></param>
    public void SetupDifficultyLevel(int level)
    {
        this.DifficultyLevel = level;
        FBS_2_MainApp.FBS_2_view.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
    }

    /// <summary>
    /// change the difficulty level according to player's performance in the last task
    /// </summary>
    /// <param name="currentTaskSucceed">whether last apple was caught or not?</param>
    public void UpdateDifficultyLevel(bool currentTaskSucceed)
    {
        // save the difficuly level of current mission
        this.AllTasksDifficultyLevels.Add(DifficultyLevel);

        // update the difficuly level for the next coming mission
        if (currentTaskSucceed)
        {
            NumberConsecutiveSuccesses++;
            NumberConsecutiveFailures = 0;
            if (NumberConsecutiveSuccesses >= SwitchDifficultyLevelSucceedTimes && DifficultyLevel < 2)
            {
                DifficultyLevel++;
                NumberConsecutiveSuccesses = 0;
                //UpdateDifficultyRelatedParameters();
                FBS_2_MainApp.FBS_2_view.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
            }
        }
        else
        {
            NumberConsecutiveFailures++;
            NumberConsecutiveSuccesses = 0;
            if (NumberConsecutiveFailures >= SwitchDifficultyLevelFailedTimes && DifficultyLevel > -2)
            {
                DifficultyLevel--;
                NumberConsecutiveFailures = 0;
                //UpdateDifficultyRelatedParameters();
                FBS_2_MainApp.FBS_2_view.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
            }
        }
    }

}

public enum FbsTaskStatus
{
    WELCOME,
    REACTION,
    EXECUTION,
    RELEASE,
    SKIP,
    END,
    ALL_TASK_FINISHED
}

public enum FbsGameStatus
{
    TUTORIAL,
    GAME,
    FINISHED
}

public struct ZeroPressure
{
    public float LeftForefoot;
    public float RightForefoot;
    public float LeftHeel;
    public float RightHeel;

    public void ZeroPressureInit(float leftMtkBalance, float leftHeelBalance, float rightMtkBalance, float rightHeelBalance)
    {
        this.LeftForefoot = leftMtkBalance;
        this.LeftHeel = leftHeelBalance;
        this.RightForefoot = rightMtkBalance;
        this.RightHeel = rightHeelBalance;
    }
}