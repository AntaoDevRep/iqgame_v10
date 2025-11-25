using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;

[Serializable]
public class GameResultContainer
{
    public string testId { set; get; }
    public string playerId { set; get; }
    public string testTime { set; get; }
    public int skill { set; get; }
    public int reaction { set; get; }
    public int sensation { set; get; }
    public int strength { set; get; }
    public int balance { set; get; }
    public int endurance { set; get; }


    public GameResultContainer()
    {
        skill = 0;
        reaction = 0;
        sensation = 0;
        strength = 0;
        balance = 0;
        endurance = 0;
    }

    public float[] getScoreArray()
    {
        List<float> score = new List<float>();
        score.Add(balance / 100.0f);
        score.Add(endurance / 100.0f);
        score.Add(skill / 100.0f);
        score.Add(reaction / 100.0f);
        score.Add(sensation / 100.0f);
        score.Add(strength / 100.0f);
        return score.ToArray();
    }

    public void updateScore(Game.PlayerData userData, GameResultEvaluator resultEvaluator)
    {
        this.testId = userData.TestId;
        this.playerId = userData.ProbandId;
        this.testTime = userData.LogininTime;

        this.skill = (int)(resultEvaluator.SkillFinal * 100.0f);
        this.reaction = (int)(resultEvaluator.ReactionFinal * 100.0f);
        this.sensation = (int)(resultEvaluator.SensationFinal * 100.0f);
        this.strength = (int)(resultEvaluator.StrengthFinal * 100.0f);
        this.balance = (int)(resultEvaluator.BalanceFinal * 100.0f);
        this.endurance = (int)(resultEvaluator.EnduranceFinal * 100.0f);
    }



    //public void updateScore(PressuresInput pressuresInput, float fingerReaction, List<CalibrationFrameData1> leftStandingCalibrationData, List<CalibrationFrameData1> rightStandingCalibrationData, Score.BFS_Data bfs_data_left, Score.BFS_Data bfs_data_right, Score.AFS_Data afs_data, Score.FBS_Data fbs_data)
    //{
    //    if (leftStandingCalibrationData == null || rightStandingCalibrationData == null)
    //    {
    //        this.balance = 0;
    //        Debug.LogError("Score Calculation Error 1: leftStandingCalibrationData or rightStandingCalibrationData is null ");
    //    } else
    //    {
    //        updateBalance(pressuresInput, leftStandingCalibrationData, rightStandingCalibrationData);
    //    }

    //    updateSkill(afs_data, fbs_data);
    //    updateReaction(fingerReaction, afs_data, fbs_data);
    //    updateSensation(bfs_data_left, bfs_data_right, afs_data, fbs_data);
    //    updateStrength(afs_data, fbs_data, bfs_data_left, bfs_data_right);
    //    updateEndurance(afs_data, fbs_data);
    //}

    //public void updateScore(PressuresInput pressuresInput, float fingerReaction, List<CalibrationFrameData2> leftStandingCalibrationData, List<CalibrationFrameData2> rightStandingCalibrationData, Score.BFS_Data bfs_data_left, Score.BFS_Data bfs_data_right, Score.AFS_Data afs_data, Score.FBS_Data fbs_data)
    //{
    //    if (leftStandingCalibrationData == null || rightStandingCalibrationData == null)
    //    {
    //        this.balance = 0;
    //        Debug.LogError("Score Calculation Error 1: leftStandingCalibrationData or rightStandingCalibrationData is null ");
    //    }
    //    else
    //    {
    //        updateBalance(pressuresInput, leftStandingCalibrationData, rightStandingCalibrationData);
    //    }

    //    updateSkill(afs_data, fbs_data);
    //    updateReaction(fingerReaction, afs_data, fbs_data);
    //    updateSensation(bfs_data_left, bfs_data_right, afs_data, fbs_data);
    //    updateStrength(afs_data, fbs_data, bfs_data_left, bfs_data_right);
    //    updateEndurance(afs_data, fbs_data);
    //}

    ///*
    // * collectedApplesRate: the succeed rate of catching apples in the apple game, range from 0 to 1
    // * matchedTasksRate: the succeed rate of tasks which need both feet in the belastung game, range from 0 to 1
    // * **/
    //public void updateSkill(Score.AFS_Data afs_data, Score.FBS_Data fbs_data)
    //{
    //    float collectedApplesRate = 0.0f;
    //    float matchedTasksRate = 0.0f;

    //    if (afs_data != null && afs_data.afsTaskSummaries != null)
    //    {
    //        int succeedTasksNum = 0;
    //        foreach (Score.AfsTaskSummary zuf in afs_data.afsTaskSummaries)
    //        {
    //            if (zuf.appleIsCaught)
    //            {
    //                succeedTasksNum++;
    //            }
    //        }
    //        collectedApplesRate = (float)((float)succeedTasksNum / (float)afs_data.afsTaskSummaries.Count);
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 19: null afs_data by calculating skill score ");
    //    }

    //    if (fbs_data != null && fbs_data.fbsTaskSummaries!=null)
    //    {
    //        int matchedTasksNum = 0;
    //        foreach (Score.FbsTaskSummary zuf in fbs_data.fbsTaskSummaries)
    //        {
    //            if (zuf.taskIsCompleted)
    //            {
    //                matchedTasksNum++;
    //            }
    //        }
    //        matchedTasksRate = (float)((float)matchedTasksNum / (float)fbs_data.fbsTaskSummaries.Count);
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 20: null fbs_data by calculating skill score ");
    //    }

    //    if (afs_data != null && afs_data.afsTaskSummaries != null && fbs_data != null && fbs_data.fbsTaskSummaries != null)
    //    {
    //        this.skill = (int)((collectedApplesRate + matchedTasksRate) / 2.0f * 100.0f);
    //    } else if (afs_data != null && afs_data.afsTaskSummaries != null)
    //    {
    //        this.skill = (int)(collectedApplesRate * 100.0f);
    //    }
    //     else if (fbs_data != null && fbs_data.fbsTaskSummaries != null)
    //    {
    //        this.skill = (int)(matchedTasksRate * 100.0f);
    //    } else
    //    {
    //        this.skill = 0;
    //    }

    //    if (this.skill > 100)
    //    {
    //        this.skill = 100;
    //    }
    //    else if (this.skill < 0)
    //    {
    //        this.skill = 0;
    //        Debug.LogError("Score Calculation Error 21: invalid skill score ");
    //    }
    //}

    ///*
    // * fingerReactionTime: the average reaction time from reaction test
    // * firstReaction: the average first reaction from apple game
    // * positingReaction: the average positing reaction time from apple game
    // * taskReaction: the average reaction time from color game 
    // * **/
    //public void updateReaction(float fingerReactionTime, Score.AFS_Data afs_data, Score.FBS_Data fbs_data)
    //{
    //    float firstReaction = 4.0f;
    //    float positingReaction = 4.0f;
    //    float taskReaction = 5.0f;

    //    if (afs_data !=null && afs_data.afsTaskSummaries != null)
    //    {
    //        foreach (Score.AfsTaskSummary zuf in afs_data.afsTaskSummaries)
    //        {
    //            if (zuf.timeForReaction > 0.0f)
    //            {
    //                firstReaction += zuf.timeForReaction;
    //            }
    //            else
    //            {
    //                firstReaction += 3.0f;
    //            }

    //            if (zuf.timeToIdealArea > 0.0f)
    //            {
    //                positingReaction += zuf.timeToIdealArea;
    //            }
    //            else
    //            {
    //                positingReaction += 3.0f;
    //            }
    //        }
    //        firstReaction /= (float)afs_data.afsTaskSummaries.Count;
    //        positingReaction /= (float)afs_data.afsTaskSummaries.Count;
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 16: null afs_data by calculating reaction score ");
    //    }


    //    if (fbs_data!= null && fbs_data.fbsTaskSummaries != null)
    //    {
    //        foreach (Score.FbsTaskSummary zuf in fbs_data.fbsTaskSummaries)
    //        {
    //            if (zuf.executionTime == 0)
    //            {
    //                taskReaction += 10.0f;
    //            }
    //            else
    //            {
    //                taskReaction += zuf.reactionTime;
    //            }
    //        }
    //        taskReaction /= (float)fbs_data.fbsTaskSummaries.Count;

    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 17: null fbs_data by calculating reaction score ");
    //    }

    //    this.reaction = (int)((evaluateFingerReaction(fingerReactionTime) * 0.2f
    //                    + evaluateFirstReactionFromAppleGame(firstReaction) * 0.2f
    //                    + evaluatePositingReactionFromAppleGame(positingReaction) * 0.2f
    //                    + evaluateReactionFromColorGame(taskReaction) * 0.4f) * 100.0f);
    //    if (this.reaction > 100)
    //    {
    //        this.reaction = 100;
    //    }
    //    else if (this.reaction < 0)
    //    {
    //        this.reaction = 0;
    //        Debug.LogError("Score Calculation Error 18: invalid reaction score ");
    //    }
    //}


    ///*
    // * Distance when the subsmiley was collected in the Balloon test
    // * Division Time Integration when the carriage stayed in the apple falling area, only the Succeed tasks (Apfelgefangen) will be included to the calculation!
    // * **/
    //public void updateSensation(Score.BFS_Data bfs_data_left, Score.BFS_Data bfs_data_right, Score.AFS_Data afs_data, Score.FBS_Data fbs_data)
    //{
    //    float bfsLeftSensation = 0.0f;
    //    float bfsRightSensation = 0.0f;
    //    float afsSensation = 0.0f;
    //    float fbsSensation = 0.0f;

    //    float distanceToSmiley = 0.0f;
    //    float distanceInMission = 0.0f;

    //    if (bfs_data_left!=null && bfs_data_left.bfsTaskSummaries != null)
    //    {//Calculate the sensation of left foot in Balloon game
    //        distanceToSmiley = 0.0f;
    //        distanceInMission = 0.0f;
    //        foreach (Score.BfsTaskSummary bfs_zuf in bfs_data_left.bfsTaskSummaries)
    //        {
    //            distanceInMission = 0.0f;
    //            if (bfs_zuf.SubSmiley1CollectedDistanceY == 0)
    //            {
    //                distanceInMission += 1.0f;
    //            }
    //            else
    //            {
    //                distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley1CollectedDistanceY);
    //            }

    //            if (bfs_zuf.SubSmiley2CollectedDistanceY == 0)
    //            {
    //                distanceInMission += 1.0f;
    //            }
    //            else
    //            {
    //                distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley2CollectedDistanceY);
    //            }

    //            if (bfs_zuf.SubSmiley3CollectedDistanceY == 0)
    //            {
    //                distanceInMission += 1.0f;
    //            }
    //            else
    //            {
    //                distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley3CollectedDistanceY);
    //            }
    //            distanceToSmiley += distanceInMission / 3.0f;
    //        }
    //        distanceToSmiley /= (float)bfs_data_left.bfsTaskSummaries.Count;
    //        bfsLeftSensation = evaluateCollectingSmileyDistance(distanceToSmiley);
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 11: null bfs_data_left by calculating sensation score ");
    //    }

    //    if (bfs_data_right!=null&& bfs_data_right.bfsTaskSummaries != null)
    //    {
    //        //Calculate the sensation of right foot in Balloon game
    //        distanceToSmiley = 0.0f;
    //        distanceInMission = 0.0f;
    //        foreach (Score.BfsTaskSummary bfs_zuf in bfs_data_right.bfsTaskSummaries)
    //        {
    //            distanceInMission = 0.0f;
    //            if (bfs_zuf.SubSmiley1CollectedDistanceY == 0)
    //            {
    //                distanceInMission += 1.0f;
    //            }
    //            else
    //            {
    //                distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley1CollectedDistanceY);
    //            }

    //            if (bfs_zuf.SubSmiley2CollectedDistanceY == 0)
    //            {
    //                distanceInMission += 1.0f;
    //            }
    //            else
    //            {
    //                distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley2CollectedDistanceY);
    //            }

    //            if (bfs_zuf.SubSmiley3CollectedDistanceY == 0)
    //            {
    //                distanceInMission += 1.0f;
    //            }
    //            else
    //            {
    //                distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley3CollectedDistanceY);
    //            }
    //            distanceToSmiley += distanceInMission / 3.0f;
    //        }
    //        distanceToSmiley /= (float)bfs_data_right.bfsTaskSummaries.Count;
    //        bfsRightSensation = evaluateCollectingSmileyDistance(distanceToSmiley);
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 12: null bfs_data_right by calculating sensation score ");
    //    }

    //    double diviation = 0.0f;
    //    if (afs_data != null && afs_data.afsTaskSummaries != null)
    //    {
    //        //Calculate the sensation of the feet in apple game
    //        diviation = 0.0f;
    //        foreach (Score.AfsTaskSummary afs_zuf in afs_data.afsTaskSummaries)
    //        {
    //            // if the task was not succeed (apple was not collected), the WagenPositionStandaradAbweichung will be -1;
    //            if (afs_zuf.carMovementStandardDeviation > 0)
    //            {
    //                diviation += Mathf.Abs((float)afs_zuf.carMovementStandardDeviation);
    //            }
    //            else
    //            {
    //                diviation += 2.0f;
    //            }
    //        }
    //        afsSensation = evaluateCollectingAppleDiviation((float)diviation / (float)afs_data.afsTaskSummaries.Count);
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 13: null afs_data by calculating sensation score ");
    //    }

    //    if (fbs_data != null && fbs_data.fbsTaskSummaries != null)
    //    {
    //        //Calculate the sensation of the feet in belastung game
    //        diviation = 0.0f;
    //        foreach (Score.FbsTaskSummary fbs_zuf in fbs_data.fbsTaskSummaries)
    //        {
    //            // if the task was not succeed, the DruckStandaradAbweichung will be -1;
    //            if (fbs_zuf.pressureStandardDeviation > 0)
    //            {
    //                diviation += Mathf.Abs((float)fbs_zuf.pressureStandardDeviation);
    //            }
    //            else
    //            {
    //                diviation += 1400.0f;
    //            }
    //        }
    //        fbsSensation = evaluateBelastungGameDiviation((float)diviation / (float)fbs_data.fbsTaskSummaries.Count);
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 14: null fbs_data by calculating sensation score ");
    //    }

    //    this.sensation = (int)(((bfsLeftSensation + bfsRightSensation) / 2.0f * 0.4f + afsSensation * 0.3f + fbsSensation * 0.4f) * 100.0f);
    //    if (this.sensation > 100)
    //    {
    //        this.sensation = 100;
    //    }
    //    else if (this.sensation < 0)
    //    {
    //        this.sensation = 0;
    //        Debug.LogError("Score Calculation Error 15: invalid sensation score ");
    //    }
    //}

    ///* succeedRateInBalloonGame: the succeed rate of tasks with high level pressure in Balloon game, range from 0 to 1
    // * succeedRateInAppleGame: the succeed rate of tasks with high level pressure in Apple game, range from 0 to 1
    // * succeedRateInColorGame: the succeed rate of tasks with high level pressure in Color game, range from 0 to 1
    // * **/
    //public void updateStrength(Score.AFS_Data afs_data, Score.FBS_Data fbs_data, Score.BFS_Data bfs_data_left, Score.BFS_Data bfs_data_right)
    //{
    //    float succeedRateInBalloonGame = 0.0f;
    //    float succeedRateInAppleGame = 0.0f;
    //    float succeedRateInColorGame = 0.0f;

    //    int totalTasksNum = 0;
    //    int succeedTasksNum = 0;

    //    if (bfs_data_left != null && bfs_data_left.bfsTaskSummaries != null)
    //    {
    //        //left foot in Balloon game
    //        foreach (Score.BfsTaskSummary bfs_zuf in bfs_data_left.bfsTaskSummaries)
    //        {
    //            if (bfs_zuf.pressureLevel != Score.PressureLevel.leicht)
    //            {
    //                totalTasksNum++;
    //                if (bfs_zuf.taskIsCompleted)
    //                {
    //                    succeedTasksNum++;
    //                }
    //            }
    //        }
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 6: null bfs_data_left by calculating strength score ");
    //    }

    //    if (bfs_data_right != null && bfs_data_right.bfsTaskSummaries != null)
    //    {
    //        //Balloon game
    //        foreach (Score.BfsTaskSummary bfs_zuf in bfs_data_right.bfsTaskSummaries)
    //        {
    //            if (bfs_zuf.pressureLevel != Score.PressureLevel.leicht)
    //            {
    //                totalTasksNum++;
    //                if (bfs_zuf.taskIsCompleted)
    //                {
    //                    succeedTasksNum++;
    //                }
    //            }
    //        }
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 7: null bfs_data_right by calculating strength score ");
    //    }

    //    succeedRateInBalloonGame = (float)((float)succeedTasksNum / (float)totalTasksNum);

    //    totalTasksNum = 0;
    //    succeedTasksNum = 0;

    //    if (afs_data != null && afs_data.afsTaskSummaries != null)
    //    {
    //        //apple game
    //        foreach (Score.AfsTaskSummary afs_zuf in afs_data.afsTaskSummaries)
    //        {
    //            if (afs_zuf.pressureLevel != Score.PressureLevel.leicht)
    //            {
    //                totalTasksNum++;
    //                if (afs_zuf.appleIsCaught)
    //                {
    //                    succeedTasksNum++;
    //                }
    //            }
    //        }
    //        succeedRateInAppleGame = (float)((float)succeedTasksNum / (float)totalTasksNum);
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 8: null afs_data by calculating strength score ");
    //    }

    //    totalTasksNum = 0;
    //    succeedTasksNum = 0;
    //    if (fbs_data != null && fbs_data.fbsTaskSummaries != null)
    //    {
    //        //belastung game
    //        foreach (Score.FbsTaskSummary fbs_zuf in fbs_data.fbsTaskSummaries)
    //        {
    //            if (fbs_zuf.idealPreLeftFoot != "leichter" || fbs_zuf.idealPreRightFoot != "leichter")
    //            {
    //                totalTasksNum++;
    //                if (fbs_zuf.taskIsCompleted)
    //                {
    //                    succeedTasksNum++;
    //                }
    //            }
    //        }
    //        succeedRateInColorGame = (float)((float)succeedTasksNum / (float)totalTasksNum);
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 9: null fbs_data by calculating strength score ");
    //    }

    //    this.strength = (int)((succeedRateInBalloonGame * 0.4f + succeedRateInAppleGame * 0.3f + succeedRateInColorGame * 0.3f) * 100.0f);
    //    if (this.strength > 100)
    //    {
    //        this.strength = 100;
    //    }
    //    else if (this.strength < 0)
    //    {
    //        this.strength = 0;
    //        Debug.LogError("Score Calculation Error 10: invalid strength score ");
    //    }
    //}

    //public void updateBalance(PressuresInput input,  List<CalibrationFrameData1> leftLegStandingValues, List<CalibrationFrameData1> rightLegStandingValues)
    //{
    //    float leftMtkStandardDiviation = ArrayCalculator.GetStandardDiviation(leftLegStandingValues, FootRegion.LEFT_MTK);
    //    float leftCalStandardDiviation = ArrayCalculator.GetStandardDiviation(leftLegStandingValues, FootRegion.LEFT_HEEL);

    //    float rightMtkStandardDiviation = ArrayCalculator.GetStandardDiviation(rightLegStandingValues, FootRegion.RIGHT_MTK);
    //    float rightCalStandardDiviation = ArrayCalculator.GetStandardDiviation(rightLegStandingValues, FootRegion.RIGHT_HEEL);

    //    float average = (leftMtkStandardDiviation + leftCalStandardDiviation + rightMtkStandardDiviation + rightCalStandardDiviation) / 4.0f;

    //    this.balance = (int)(evaluateBalancePressureDiviation(input, average) * 100.0f);
    //    if (this.balance > 100)
    //    {
    //        this.balance = 100;
    //    }
    //    else if (this.balance < 0)
    //    {
    //        this.balance = 0;
    //        Debug.LogError("Score Calculation Error 2: invalid balance score ");
    //    }
    //}

    //public void updateBalance(PressuresInput input, List<CalibrationFrameData2> leftLegStandingValues, List<CalibrationFrameData2> rightLegStandingValues)
    //{
    //    float leftMtkStandardDiviation = ArrayCalculator.GetStandardDiviation(leftLegStandingValues, FootRegion.LEFT_MTK);
    //    float leftCalStandardDiviation = ArrayCalculator.GetStandardDiviation(leftLegStandingValues, FootRegion.LEFT_HEEL);

    //    float rightMtkStandardDiviation = ArrayCalculator.GetStandardDiviation(rightLegStandingValues, FootRegion.RIGHT_MTK);
    //    float rightCalStandardDiviation = ArrayCalculator.GetStandardDiviation(rightLegStandingValues, FootRegion.RIGHT_HEEL);

    //    float average = (leftMtkStandardDiviation + leftCalStandardDiviation + rightMtkStandardDiviation + rightCalStandardDiviation) / 4.0f;

    //    this.balance = (int)(evaluateBalancePressureDiviation(input, average) * 100.0f);
    //    if (this.balance > 100)
    //    {
    //        this.balance = 100;
    //    }
    //    else if (this.balance < 0)
    //    {
    //        this.balance = 0;
    //        Debug.LogError("Score Calculation Error 2: invalid balance score ");
    //    }
    //}


    //public void updateEndurance(Score.AFS_Data afs_data, Score.FBS_Data fbs_data)
    //{
    //    float positionTimeRate = 0.0f;

    //    if (afs_data != null && afs_data.afsTaskSummaries != null)
    //    {
    //        //apple game
    //        foreach (Score.AfsTaskSummary zuf in afs_data.afsTaskSummaries)
    //        {
    //            positionTimeRate += evaluateWaitedAppleTime(zuf);
    //        }
    //        positionTimeRate = positionTimeRate / afs_data.afsTaskSummaries.Count;
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 3: invalid afs_data by calculating endurance ");
    //    }

    //    float pressureKeepTimeRate = 0.0f;

    //    if (fbs_data != null && fbs_data.fbsTaskSummaries != null)
    //    {
    //        //belastung game
    //        foreach (Score.FbsTaskSummary zuf in fbs_data.fbsTaskSummaries)
    //        {
    //            pressureKeepTimeRate += evaluateKeepTimeInColorGame(zuf);
    //        }
    //        pressureKeepTimeRate = pressureKeepTimeRate / fbs_data.fbsTaskSummaries.Count;
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 4: invalid fbs_data by calculating endurance ");

    //    }

    //    this.endurance = (int)((positionTimeRate + pressureKeepTimeRate) / 2.0f * 100.0f);

    //    if (this.endurance > 100)
    //    {
    //        this.endurance = 100;
    //    }
    //    else if (this.endurance < 0)
    //    {
    //        this.endurance = 0;
    //    }
    //    else
    //    {
    //        Debug.LogError("Score Calculation Error 5: invalid endurance score ");

    //    }
    //}


    ///*******************************Submethods for calculation************************************************/
    //private float evaluateFingerReaction(float reaction)
    //{
    //    if (reaction < 0.4f)
    //    {
    //        return 1.0f;
    //    }
    //    else if (reaction < 0.8f)
    //    {
    //        return 0.8f;
    //    }
    //    else if (reaction < 1.2f)
    //    {
    //        return 0.6f;
    //    }
    //    else if (reaction < 1.6f)
    //    {
    //        return 0.4f;
    //    }
    //    else
    //    {
    //        return 0.2f;
    //    }
    //}

    //private float evaluateFirstReactionFromAppleGame(float reaction)
    //{
    //    if (reaction < 1.0f)
    //    {
    //        return 1.0f;
    //    }
    //    else if (reaction < 2.0f)
    //    {
    //        return 0.8f;
    //    }
    //    else if (reaction < 3.0f)
    //    {
    //        return 0.6f;
    //    }
    //    else if (reaction < 4.0f)
    //    {
    //        return 0.4f;
    //    }
    //    else
    //    {
    //        return 0.2f;
    //    }
    //}

    //private float evaluatePositingReactionFromAppleGame(float reaction)
    //{
    //    if (reaction < 2.0f)
    //    {
    //        return 1.0f;
    //    }
    //    else if (reaction < 3.0f)
    //    {
    //        return 0.8f;
    //    }
    //    else if (reaction < 4.0f)
    //    {
    //        return 0.6f;
    //    }
    //    else
    //    {
    //        return 0.4f;
    //    }
    //}

    //private float evaluateReactionFromColorGame(float reaction)
    //{
    //    if (reaction < 3.0f)
    //    {
    //        return 1.0f;
    //    }
    //    else if (reaction < 5.0f)
    //    {
    //        return 0.8f;
    //    }
    //    else if (reaction < 7.0f)
    //    {
    //        return 0.6f;
    //    }
    //    else if (reaction < 9.0f)
    //    {
    //        return 0.4f;
    //    }
    //    else
    //    {
    //        return 0.2f;
    //    }
    //}

    //private float evaluateWaitedAppleTime(Score.AfsTaskSummary afs_zuf)
    //{
    //    if (afs_zuf.appleIsCaught && afs_zuf.timeInIdealArea > 0.0f && afs_zuf.timeToIdealArea > 0.0f)
    //    {
    //        return afs_zuf.timeInIdealArea / (afs_zuf.maxAllowedTimeAppleFalls - afs_zuf.timeToIdealArea);
    //    }
    //    else
    //    {
    //        return 0.0f;
    //    }
    //}

    //private float evaluateKeepTimeInColorGame(Score.FbsTaskSummary fbs_zuf)
    //{
    //    if (fbs_zuf.reactionTime > 0 && fbs_zuf.executionTime > 0)
    //    {
    //        return fbs_zuf.executionTime / 3.5f;
    //    }
    //    else
    //    {
    //        return 0.0f;
    //    }
    //}

    //private float evaluateCollectingSmileyDistance(float distance)
    //{
    //    if (distance < 0.2f)
    //    {
    //        return 1.0f;
    //    }
    //    else if (distance < 0.4f)
    //    {
    //        return 0.9f;
    //    }
    //    else if (distance < 0.6f)
    //    {
    //        return 0.8f;
    //    }
    //    else if (distance < 0.8f)
    //    {
    //        return 0.7f;
    //    }
    //    else
    //    {
    //        return 0.6f;
    //    }

    //}

    //private float evaluateCollectingAppleDiviation(float Diviation)
    //{
    //    if (Diviation < 0.3f)
    //    {
    //        return 1.0f;
    //    }
    //    else if (Diviation < 0.5f)
    //    {
    //        return 0.9f;
    //    }
    //    else if (Diviation < 1.0f)
    //    {
    //        return 0.8f;
    //    }
    //    else if (Diviation < 2.0f)
    //    {
    //        return 0.7f;
    //    }
    //    else
    //    {
    //        return 0.6f;
    //    }

    //}

    //private float evaluateBelastungGameDiviation(float Diviation)
    //{
    //    if (Diviation < 200.0f)
    //    {
    //        return 1.0f;
    //    }
    //    else if (Diviation < 600.0f)
    //    {
    //        return 0.9f;
    //    }
    //    else if (Diviation < 1000.0f)
    //    {
    //        return 0.8f;
    //    }
    //    else if (Diviation < 1400.0f)
    //    {
    //        return 0.7f;
    //    }
    //    else
    //    {
    //        return 0.6f;
    //    }

    //}

    //private float evaluateBalancePressureDiviation(PressuresInput input, float Diviation)
    //{
    //    Debug.Log("balance deviation: " + Diviation);
    //    // normalize the deviation first
        
    //    if ( input == PressuresInput.IEE_INSOLE )
    //    {
    //        if (Diviation < 50.0f)
    //        {
    //            return 1.0f;
    //        }
    //        else if (Diviation < 100.0f)
    //        {
    //            return 0.9f;
    //        }
    //        else if (Diviation < 200.0f)
    //        {
    //            return 0.8f;
    //        }
    //        else if (Diviation < 300.0f)
    //        {
    //            return 0.7f;
    //        }
    //        else
    //        {
    //            return 0.6f;
    //        }
    //    }
    //    else
    //    {
    //        if (Diviation < 1.0f)
    //        {
    //            return 1.0f;
    //        }
    //        else if (Diviation < 2.0f)
    //        {
    //            return 0.9f;
    //        }
    //        else if (Diviation < 3.0f)
    //        {
    //            return 0.8f;
    //        }
    //        else if (Diviation < 4.0f)
    //        {
    //            return 0.7f;
    //        }
    //        else
    //        {
    //            return 0.6f;
    //        }
    //    }

        
    //}


    string fileName = "Ergebnisurkunde.csv";
    string folderPath = "";
    string filePath = "";

    //save data in a thread
    public bool save(Game.PlayerData userData)
    {
        try
        {
            testId = userData.TestId;
            playerId = userData.ProbandId;
            testTime = userData.LogininTime;
            folderPath = System.IO.Path.Combine(Application.persistentDataPath, userData.SavedFolder);
            filePath = System.IO.Path.Combine(folderPath, fileName);
            string CSV_filename_1 = "/" + fileName;
            Thread saveThread = new Thread(dataSave);
            saveThread.Start();

            Thread saveJsonThread = new Thread(dataSaveInJsonForm);
            saveJsonThread.Start();
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return false;
        }
    }

    //runnable method
    void dataSave()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("TestID");
        sb.Append(",");
        sb.Append("Geschicklichkeit");
        sb.Append(",");
        sb.Append("Schnelligkeit");
        sb.Append(",");
        sb.Append("Sensibilitaet");
        sb.Append(",");
        sb.Append("Kraftentfaltung");
        sb.Append(",");
        sb.Append("Balancegefuehl");
        sb.Append(",");
        sb.Append("Durchhaltevermoegen");
        sb.AppendLine();

        sb.Append(testId);
        sb.Append(",");
        sb.Append(skill);
        sb.Append(",");
        sb.Append(reaction);
        sb.Append(",");
        sb.Append(sensation);
        sb.Append(",");
        sb.Append(strength);
        sb.Append(",");
        sb.Append(balance);
        sb.Append(",");
        sb.Append(endurance);
        sb.AppendLine();
        Csv_IO.Save<String>(filePath, sb.ToString());
    }

    void dataSaveInJsonForm()
    {
        JsonIO.save(folderPath + Const.RESULTSFILENAME + Const.TXTFILE, JsonHelper.OneObjectToJSON<GameResultContainer>(this));
    }

}
