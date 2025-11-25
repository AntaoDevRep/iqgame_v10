using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class GameResultEvaluator 
{
    private const float PRE_MAX = 4096.0f;
    private const float PRE_MIN= 0.0f;

    // parameters for calculating skill score
    public float SkillBfsRSuccessRate { set; get; }  // final proportion 20%
    public float SkillBfsLSuccessRate { set; get; }  // final proportion 20%
    public float SkillFbsSuccessRate { set; get; }   // final proportion 20%
    public float SkillAfsSuccessRate { set; get; }   // final proportion 20%
    public float SkillJpsSuccessRate { set; get; }   // final proportion 20%
    public float SkillFinal { set; get; }


    // parameters for calculating reaction score
    public float FingerReactionTimeScore { set; get; }    // final proportion 20%
    public float AfsFirstReactionTimeScore { set; get; }  // final proportion 20%
    public float AfsPositionTimeScore { set; get; }       // final proportion 20%
    public float FbsReactionTimeScore { set; get; }       // final proportion 40%
    public float ReactionFinal { set; get; }


    // parameters for calculating sensation score
    public float BfsLSmileyDistanceScore { set; get; }    // final proportion 20%
    public float BfsRSmileyDistanceScore { set; get; }    // final proportion 20%
    public float AfsCarAppleDistanceScore { set; get; }   // final proportion 20%
    public float FbsNonErrorTimeScore { set; get; }       // final proportion 20%
    public float JpsPressureDeviationScore { set; get; }  // final proportion 20%
    public float SensationFinal { set; get; }


    // parameters for calculating strength score
    public float BfsLHighPreSuccessRate { set; get; }   // final proportion 20%
    public float BfsRHighPreSuccessRate { set; get; }   // final proportion 20%
    public float AfsHighPreSuccessRate { set; get; }    // final proportion 20%
    public float FbsHighPreSuccessRate { set; get; }    // final proportion 20%
    public float JpsHighPreSuccessRate { set; get; }    // final proportion 20%
    public float StrengthFinal { set; get; }


    // parameters for calculating balance score
    public float BothFeetStandPreDeviationRate { set; get; }    // final proportion 50%
    public float SingleFoottStandPreDeviationRate { set; get; }    // final proportion 50%
    public float BalanceFinal { set; get; }

    // parameters for calculating endurance score
    public float AfsNonErrorRate { set; get; }   // final proportion 35%
    public float FbsNonErrorRate { set; get; }   // final proportion 35%
    public float JpsNoInterruptTaskScore { set; get; }    // final proportion 30%
    public float EnduranceFinal { set; get; }

    private List<String> errorMessages;

    public List<String> calculateScore(Score.BFS_Data bfs_data_left, Score.BFS_Data bfs_data_right, Score.AFS_Data afs_data, Score.FBS_Data fbs_data, Score.JumpScoreData jps_data, CalibrationDataSet calibrationDataSet)
    {
        errorMessages = new List<string>();
        if (bfs_data_left == null || bfs_data_left.bfsTaskSummaries == null || bfs_data_left.bfsTaskSummaries.Count == 0)
        {
            errorMessages.Add("Ergebnisse des Ballonspiels (links) sind nicht verfügbar.");
            errorMessages.Add("Ergebnisse des Ballonspiels (links) sind nicht verfügbar.");
        }

        if (bfs_data_right == null || bfs_data_right.bfsTaskSummaries == null || bfs_data_right.bfsTaskSummaries.Count == 0)
        {
            errorMessages.Add("Ergebnisse des Ballonspiels (rechts) sind nicht verfügbar.");
        }

        if (afs_data == null || afs_data.afsTaskSummaries == null || afs_data.afsTaskSummaries.Count == 0)
        {
            errorMessages.Add("Ergebnisse des Apfelspiels sind nicht verfügbar.");
        }

        if (fbs_data == null || fbs_data.fbsTaskSummaries == null || fbs_data.fbsTaskSummaries.Count == 0)
        {
            errorMessages.Add("Ergebnisse des Belastungsspiels sind nicht verfügbar.");
        }

        if (jps_data == null || jps_data.jumpTaskSummaries == null || jps_data.jumpTaskSummaries.Count == 0)
        {
            errorMessages.Add("Ergebnisse des Sprungspiel sind nicht verfügbar.");
        }

        calculateBalance(calibrationDataSet);
        calculateSkill(bfs_data_left, bfs_data_right, afs_data, fbs_data, jps_data);
        calculateSensation(bfs_data_left, bfs_data_right, afs_data, fbs_data, jps_data);
        calculateStrength(bfs_data_left, bfs_data_right, afs_data, fbs_data, jps_data);
        calculateEndrance(afs_data, fbs_data, jps_data);
        calculateReaction(afs_data, fbs_data);

        return errorMessages;
    }

    private void calculateSkill(Score.BFS_Data bfs_data_left, Score.BFS_Data bfs_data_right, Score.AFS_Data afs_data, Score.FBS_Data fbs_data, Score.JumpScoreData jps_data)
    {
        List<float> factors = new List<float>();

        if ( bfs_data_left != null && bfs_data_left.bfsTaskSummaries != null && bfs_data_left.bfsTaskSummaries.Count > 0)
        {
            float success = 0.0f;
            for(int i=0; i < bfs_data_left.bfsTaskSummaries.Count; i++)
            {
                if (bfs_data_left.bfsTaskSummaries[i].taskIsCompleted)
                {
                    success += 1.0f;
                }
            }

            this.SkillBfsLSuccessRate = (success / bfs_data_left.bfsTaskSummaries.Count);
            factors.Add(this.SkillBfsLSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid bfsTaskSummariesLeft by calculating skill.");
        }

        if ( bfs_data_right != null && bfs_data_right.bfsTaskSummaries != null && bfs_data_right.bfsTaskSummaries.Count > 0)
        {
            float success = 0.0f;
            for (int i = 0; i < bfs_data_right.bfsTaskSummaries.Count; i++)
            {
                if (bfs_data_right.bfsTaskSummaries[i].taskIsCompleted)
                {
                    success += 1.0f;
                }
            }
            
            this.SkillBfsRSuccessRate = (success / bfs_data_right.bfsTaskSummaries.Count);
            factors.Add(this.SkillBfsRSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid bfsTaskSummariesRight by calculating skill.");
        }

        if ( afs_data != null && afs_data.afsTaskSummaries != null && afs_data.afsTaskSummaries.Count > 0)
        {
            float success = 0.0f;
            for (int i = 0; i < afs_data.afsTaskSummaries.Count; i++)
            {
                if (afs_data.afsTaskSummaries[i].appleIsCaught)
                {
                    success += 1.0f;
                }
            }

            this.SkillAfsSuccessRate = (success / afs_data.afsTaskSummaries.Count);
            factors.Add(this.SkillAfsSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid afsTaskSummaries by calculating skill.");
        }

        if ( fbs_data != null && fbs_data.fbsTaskSummaries != null && fbs_data.fbsTaskSummaries.Count > 0)
        {
            float success = 0.0f;
            for (int i = 0; i < fbs_data.fbsTaskSummaries.Count; i++)
            {
                if (fbs_data.fbsTaskSummaries[i].taskIsCompleted)
                {
                    success += 1.0f;
                }
            }

            this.SkillFbsSuccessRate = (success / fbs_data.fbsTaskSummaries.Count);
            factors.Add(this.SkillFbsSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid fbsTaskSummaries by calculating skill.");
        }

        if ( jps_data != null && jps_data.jumpTaskSummaries != null && jps_data.jumpTaskSummaries.Count > 0)
        {
            float totalJumps = jps_data.jumpTaskSummaries[jps_data.jumpTaskSummaries.Count - 1].jumpNo;
            float totalTasks = jps_data.jumpTaskSummaries[jps_data.jumpTaskSummaries.Count - 1].taskId;

            if (totalJumps >= totalTasks)
            {
                this.SkillJpsSuccessRate =  (totalTasks / totalJumps);
                factors.Add(this.SkillJpsSuccessRate);
            }
            else
            {
                Debug.Log("Score Calculation Warning: invalid totalJumps by calculating skill. Jumps/Tasks:  " + totalJumps + "/" + totalTasks);
            }

        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid jpsTaskSummaries by calculating skill.");
        }

        this.SkillFinal = 0.0f;
        foreach (float factor in factors)
        {
            this.SkillFinal += factor;
        }

        if (factors.Count != 0)
        {
            this.SkillFinal /= factors.Count;
        }
        else
        {
            this.SkillFinal = 0.0f;
        }

        this.SkillFinal = validScore("SkillFinal", this.SkillFinal);
        Debug.Log("Score Calculation Result: skill -> " + this.SkillFinal);
    }

    private void calculateReaction(Score.AFS_Data afs_data, Score.FBS_Data fbs_data)
    {
        List<float> factors = new List<float>();        
        // evaluate the reaction times in the apple game
        if (afs_data != null && afs_data.afsTaskSummaries != null && afs_data.afsTaskSummaries.Count > 0)
        {
            float sum1 = 0.0f;
            float sum2 = 0.0f;
            for (int i = 0; i < afs_data.afsTaskSummaries.Count; i++)
            {
                if (afs_data.afsTaskSummaries[i].timeForReaction <= 0)
                {
                    sum1 += afs_data.afsTaskSummaries[i].maxAllowedTimeAppleFalls;
                }
                else
                {
                    sum1 += afs_data.afsTaskSummaries[i].timeForReaction;
                }

                if (afs_data.afsTaskSummaries[i].timeToIdealArea <= 0)
                {
                    sum2 += afs_data.afsTaskSummaries[i].maxAllowedTimeAppleFalls;
                }
                else
                {
                    sum2 += afs_data.afsTaskSummaries[i].timeToIdealArea;
                }
            }

            this.AfsFirstReactionTimeScore = evaluateFirstReactionFromAppleGame(sum1 / afs_data.afsTaskSummaries.Count);
            this.AfsPositionTimeScore = evaluatePositingReactionFromAppleGame(sum2 / afs_data.afsTaskSummaries.Count);
            factors.Add(this.AfsFirstReactionTimeScore);
            factors.Add(this.AfsPositionTimeScore);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid afsTaskSummaries by calculating reaction.");
        }

        // evaluate the reaction times in the color game
        if (fbs_data != null && fbs_data.fbsTaskSummaries != null && fbs_data.fbsTaskSummaries.Count > 0)
        {
            float sum = 0.0f;
            for (int i = 0; i < fbs_data.fbsTaskSummaries.Count; i++)
            {
                if (fbs_data.fbsTaskSummaries[i].reactionTime > 10.0f) //filter the case of 25 seconds
                {
                    sum += FbsConsts.TASK_EXECUTION_DURATION;
                }
                else
                {
                    sum += fbs_data.fbsTaskSummaries[i].reactionTime;
                }
            }

            this.FbsReactionTimeScore = evaluateReactionFromColorGame(sum / fbs_data.fbsTaskSummaries.Count);
            factors.Add(this.FbsReactionTimeScore);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid fbsTaskSummaries by calculating reaction.");
        }

        this.ReactionFinal = 0.0f;
        foreach (float factor in factors)
        {
            this.ReactionFinal += factor;
        }

        if (factors.Count != 0)
        {
            this.ReactionFinal /= factors.Count;
        }
        else
        {
            this.ReactionFinal = 0.0f;
        }

        this.ReactionFinal = validScore("ReactionFinal", this.ReactionFinal);
        Debug.Log("Score Calculation Result: reaction -> " + this.ReactionFinal);
    }

    private void calculateSensation(Score.BFS_Data bfs_data_left, Score.BFS_Data bfs_data_right, Score.AFS_Data afs_data, Score.FBS_Data fbs_data, Score.JumpScoreData jps_data)
    {
        List<float> factors = new List<float>();

        float distanceToSmiley = 0.0f;
        float distanceInMission = 0.0f;
        if (bfs_data_left != null && bfs_data_left.bfsTaskSummaries != null && bfs_data_left.bfsTaskSummaries.Count > 0)
        {
            //Calculate the sensation of left foot in Balloon game
            distanceToSmiley = 0.0f;
            distanceInMission = 0.0f;
            foreach (Score.BfsTaskSummary bfs_zuf in bfs_data_left.bfsTaskSummaries)
            {
                distanceInMission = 0.0f;
                if (bfs_zuf.SubSmiley1CollectedDistanceY == 0)
                {
                    distanceInMission += 1.0f;
                }
                else
                {
                    distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley1CollectedDistanceY);
                }

                if (bfs_zuf.SubSmiley2CollectedDistanceY == 0)
                {
                    distanceInMission += 1.0f;
                }
                else
                {
                    distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley2CollectedDistanceY);
                }

                if (bfs_zuf.SubSmiley3CollectedDistanceY == 0)
                {
                    distanceInMission += 1.0f;
                }
                else
                {
                    distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley3CollectedDistanceY);
                }
                distanceToSmiley += distanceInMission / 3.0f;
            }
            distanceToSmiley /= (float)bfs_data_left.bfsTaskSummaries.Count;
            this.BfsLSmileyDistanceScore = evaluateCollectingSmileyDistance(distanceToSmiley);
            factors.Add(this.BfsLSmileyDistanceScore);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid bfsTaskSummariesLeft by calculating sensation.");
        }

        if (bfs_data_right != null && bfs_data_right.bfsTaskSummaries != null && bfs_data_right.bfsTaskSummaries.Count > 0)
        {
            //Calculate the sensation of right foot in Balloon game
            distanceToSmiley = 0.0f;
            distanceInMission = 0.0f;
            foreach (Score.BfsTaskSummary bfs_zuf in bfs_data_right.bfsTaskSummaries)
            {
                distanceInMission = 0.0f;
                if (bfs_zuf.SubSmiley1CollectedDistanceY == 0)
                {
                    distanceInMission += 1.0f;
                }
                else
                {
                    distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley1CollectedDistanceY);
                }

                if (bfs_zuf.SubSmiley2CollectedDistanceY == 0)
                {
                    distanceInMission += 1.0f;
                }
                else
                {
                    distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley2CollectedDistanceY);
                }

                if (bfs_zuf.SubSmiley3CollectedDistanceY == 0)
                {
                    distanceInMission += 1.0f;
                }
                else
                {
                    distanceInMission += Mathf.Abs((float)bfs_zuf.SubSmiley3CollectedDistanceY);
                }
                distanceToSmiley += distanceInMission / 3.0f;
            }
            distanceToSmiley /= (float)bfs_data_right.bfsTaskSummaries.Count;
            this.BfsRSmileyDistanceScore = evaluateCollectingSmileyDistance(distanceToSmiley);
            factors.Add(this.BfsRSmileyDistanceScore);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid bfsTaskSummariesRight by calculating sensation.");
        }

        if (afs_data != null && afs_data.afsTaskSummaries != null && afs_data.afsTaskSummaries.Count > 0)
        {
            float carAppleDistance = 0.0f;
            for (int i = 0; i < afs_data.afsTaskSummaries.Count; i++)
            {
                carAppleDistance += Mathf.Abs(afs_data.afsTaskSummaries[i].endPositionCar - afs_data.afsTaskSummaries[i].applePositionX);
            }

            carAppleDistance /= (float)afs_data.afsTaskSummaries.Count;
            this.AfsCarAppleDistanceScore = evaluateCarAppleDistance(carAppleDistance);
            factors.Add(this.AfsCarAppleDistanceScore);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid afsTaskSummaries by calculating sensation.");
        }

        if (fbs_data != null && fbs_data.fbsTaskSummaries != null && fbs_data.fbsTaskSummaries.Count > 0)
        {
            float nonErrorTime = 0.0f;
            for (int i = 0; i < fbs_data.fbsTaskSummaries.Count; i++)
            {
                if (fbs_data.fbsTaskSummaries[i].reactionTime > 0 && fbs_data.fbsTaskSummaries[i].executionTime > 0)
                {
                    nonErrorTime += FbsConsts.TASK_EXECUTION_DURATION - fbs_data.fbsTaskSummaries[i].errorTime;
                }
            }
            nonErrorTime /= (float)fbs_data.fbsTaskSummaries.Count;

            this.FbsNonErrorTimeScore = evaluateFbsNonErrorTime(nonErrorTime);
            factors.Add(this.FbsNonErrorTimeScore);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid fbsTaskSummaries by calculating sensation.");
        }

        if (jps_data != null && jps_data.jumpTaskSummaries != null && jps_data.jumpTaskSummaries.Count > 0)
        {
            float pressureDeviation = 0.0f;
            int validTasks = 0;
            foreach(Score.JumpTaskSummary jumpTaskSummary in jps_data.jumpTaskSummaries)
            {
                if (jumpTaskSummary.jumpedTo != "SamePosition")
                {
                    validTasks += 1;
                    pressureDeviation += Mathf.Abs(jumpTaskSummary.idealPressure - jumpTaskSummary.realPressure);
                }
            }
            pressureDeviation /= (float)validTasks;
            this.JpsPressureDeviationScore = evaluateJpsPressureDeviation(pressureDeviation);
            factors.Add(this.JpsPressureDeviationScore);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid jpsTaskSummaries by calculating sensation.");
        }

        this.SensationFinal = 0.0f;
        foreach (float factor in factors)
        {
            this.SensationFinal += factor;
        }

        if (factors.Count != 0)
        {
            this.SensationFinal /= factors.Count;
        }
        else
        {
            this.SensationFinal = 0.0f;
        }

        this.SensationFinal = validScore("SensationFinal", this.SensationFinal);
        Debug.Log("Score Calculation Result: sensation -> " + this.SensationFinal);

    }

    private void calculateStrength(Score.BFS_Data bfs_data_left, Score.BFS_Data bfs_data_right, Score.AFS_Data afs_data, Score.FBS_Data fbs_data, Score.JumpScoreData jps_data)
    {
        List<float> factors = new List<float>();

        float totalTasksNum = 0.0f;
        float succeedTasksNum = 0.0f;
        if (bfs_data_left != null && bfs_data_left.bfsTaskSummaries != null && bfs_data_left.bfsTaskSummaries.Count > 0)
        {
            //Calculate the sensation of left foot in Balloon game
            totalTasksNum = 0.0f;
            succeedTasksNum = 0.0f;
            foreach (Score.BfsTaskSummary bfs_zuf in bfs_data_left.bfsTaskSummaries)
            {
                if (bfs_zuf.pressureLevel != Score.PressureLevel.leicht)
                {
                    totalTasksNum++;
                    if (bfs_zuf.taskIsCompleted)
                    {
                        succeedTasksNum++;
                    }
                }
            }
            this.BfsLHighPreSuccessRate = succeedTasksNum/ totalTasksNum;
            factors.Add(this.BfsLHighPreSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid bfsTaskSummariesLeft by calculating strength.");
        }

        if (bfs_data_right != null && bfs_data_right.bfsTaskSummaries != null && bfs_data_right.bfsTaskSummaries.Count > 0)
        {
            //Calculate the sensation of right foot in Balloon game
            totalTasksNum = 0.0f;
            succeedTasksNum = 0.0f;
            foreach (Score.BfsTaskSummary bfs_zuf in bfs_data_right.bfsTaskSummaries)
            {
                if (bfs_zuf.pressureLevel != Score.PressureLevel.leicht)
                {
                    totalTasksNum++;
                    if (bfs_zuf.taskIsCompleted)
                    {
                        succeedTasksNum++;
                    }
                }
            }
            this.BfsRHighPreSuccessRate = succeedTasksNum / totalTasksNum;
            factors.Add(this.BfsRHighPreSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid bfsTaskSummariesRight by calculating strength.");
        }

        if (afs_data != null && afs_data.afsTaskSummaries != null && afs_data.afsTaskSummaries.Count > 0)
        {
            totalTasksNum = 0.0f;
            succeedTasksNum = 0.0f;
            foreach (Score.AfsTaskSummary afs_zuf in afs_data.afsTaskSummaries)
            {
                if (afs_zuf.pressureLevel != Score.PressureLevel.leicht)
                {
                    totalTasksNum++;
                    if (afs_zuf.appleIsCaught)
                    {
                        succeedTasksNum++;
                    }
                }
            }

            this.AfsHighPreSuccessRate = succeedTasksNum / totalTasksNum;
            factors.Add(this.AfsHighPreSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid afsTaskSummaries by calculating strength.");
        }

        if (fbs_data != null && fbs_data.fbsTaskSummaries != null && fbs_data.fbsTaskSummaries.Count > 0)
        {
            totalTasksNum = 0;
            succeedTasksNum = 0;
            foreach (Score.FbsTaskSummary fbs_zuf in fbs_data.fbsTaskSummaries)
            {
                if (fbs_zuf.idealPreLeftFoot == "middle" || fbs_zuf.idealPreRightFoot == "middle")
                {
                    totalTasksNum++;
                    if (fbs_zuf.taskIsCompleted)
                    {
                        succeedTasksNum++;
                    }
                }
            }

            this.FbsHighPreSuccessRate = succeedTasksNum / totalTasksNum;
            factors.Add(this.FbsHighPreSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid fbsTaskSummaries by calculating strength.");
        }

        if (jps_data != null && jps_data.jumpTaskSummaries != null && jps_data.jumpTaskSummaries.Count > 0)
        {
            totalTasksNum = 0;
            succeedTasksNum = 0;
            foreach (Score.JumpTaskSummary jumpTaskSummary in jps_data.jumpTaskSummaries)
            {
                if (jumpTaskSummary.idealPressure > 0.7f)
                {
                    totalTasksNum++;
                    if (jumpTaskSummary.jumpedTo == "NextStage" || jumpTaskSummary.jumpedTo == "Home")
                    {
                        succeedTasksNum++;
                    }
                }
            }
            this.JpsHighPreSuccessRate = succeedTasksNum / totalTasksNum;
            factors.Add(this.JpsHighPreSuccessRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid jpsTaskSummaries by calculating strength.");
        }

        this.StrengthFinal = 0.0f;
        foreach (float factor in factors)
        {
            this.StrengthFinal += factor;
        }

        if (factors.Count != 0)
        {
            this.StrengthFinal /= factors.Count;
        }
        else
        {
            this.StrengthFinal = 0.0f;
        }

        this.StrengthFinal = validScore("StrengthFinal", this.StrengthFinal);
        Debug.Log("Score Calculation Result: strength -> " + this.StrengthFinal);

    }

    private void calculateEndrance(Score.AFS_Data afs_data, Score.FBS_Data fbs_data, Score.JumpScoreData jps_data)
    {
        List<float> factors = new List<float>();

        if (afs_data != null && afs_data.afsTaskSummaries != null && afs_data.afsTaskSummaries.Count > 0)
        {
            float errors = 0.0f;
            foreach(Score.AfsTaskSummary afsTaskSummary in afs_data.afsTaskSummaries)
            { 
                if (afsTaskSummary.timeToIdealArea <= 0)
                {
                    errors += 1.0f;
                }
                else
                {
                    errors += afsTaskSummary.carMoveError;
                }
            }
            this.AfsNonErrorRate = evaluateAfsErrors(errors);
            factors.Add(this.AfsNonErrorRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid afsTaskSummaries by calculating endurance.");
        }


        if (fbs_data != null && fbs_data.fbsTaskSummaries != null && fbs_data.fbsTaskSummaries.Count > 0)
        {
            float nonErrorTime = 0.0f;
            for (int i = 0; i < fbs_data.fbsTaskSummaries.Count; i++)
            {
                if (fbs_data.fbsTaskSummaries[i].reactionTime > 0 && fbs_data.fbsTaskSummaries[i].executionTime > 0)
                {
                    nonErrorTime += FbsConsts.TASK_EXECUTION_DURATION - fbs_data.fbsTaskSummaries[i].errorTime;
                }
            }
            nonErrorTime /= (float)fbs_data.fbsTaskSummaries.Count;

            this.FbsNonErrorRate = evaluateFbsNonErrorTime(nonErrorTime);
            factors.Add(this.FbsNonErrorRate);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid fbsTaskSummaries by calculating endurance.");
        }

        if (jps_data != null && jps_data.jumpTaskSummaries != null && jps_data.jumpTaskSummaries.Count > 0)
        {
            float noInterruptTaksNo = 0.0f;
            float max = 0.0f;
            foreach (Score.JumpTaskSummary jumpTaskSummary in jps_data.jumpTaskSummaries)
            {
                if (jumpTaskSummary.jumpedTo == "WaterPlane")
                {
                    noInterruptTaksNo = 0.0f;
                }
                else
                {
                    noInterruptTaksNo += 1.0f;
                }

                if (noInterruptTaksNo > max)
                {
                    max = noInterruptTaksNo;
                }
            }
                        this.JpsNoInterruptTaskScore = max / jps_data.jumpTaskSummaries.Count;
            factors.Add(this.JpsNoInterruptTaskScore);
        }
        else
        {
            Debug.Log("Score Calculation Warning: invalid jpsTaskSummaries by calculating endurance.");
        }


        this.EnduranceFinal = 0.0f;
        foreach (float factor in factors)
        {
            this.EnduranceFinal += factor;
        }

        if (factors.Count != 0)
        {
            this.EnduranceFinal /= factors.Count;
        } else
        {
            this.EnduranceFinal = 0.0f;
        }

        this.EnduranceFinal = validScore("EnduranceFinal", this.EnduranceFinal);
        Debug.Log("Score Calculation Result: endurance -> " + this.EnduranceFinal);
    }

    private void calculateBalance(CalibrationDataSet calibrationDataSet)
    {
        if (calibrationDataSet == null)
        {
            Debug.LogError("GameResultEvaluator:calculateBalance: calibrationDataSet is null");
        } else
        {
            if (calibrationDataSet.leftMtkMaxPre == 0|| calibrationDataSet.rightMtkMaxPre == 0)
            {
                this.BalanceFinal = 0.8f;
            } else if (calibrationDataSet.leftMtkMaxPre == calibrationDataSet.rightMtkMaxPre)
            {
                this.BalanceFinal = 0.8f;
            } else
            {
                float dev = Mathf.Abs(calibrationDataSet.leftMtkMaxPre - calibrationDataSet.rightMtkMaxPre);
                float dev1 = 0.0f;
                if (dev > 1000.0f)
                {
                    dev1 = 0.0f;
                } else
                {
                    dev1 = 1.0f - dev / 1000.0f;
                }
                float dev2 = calibrationDataSet.CalBetwFeetPresDeviation();
                Debug.Log("GameResultEvaluator:calculateBalance: dev1: " + calibrationDataSet.leftMtkMaxPre + "-" + calibrationDataSet.rightMtkMaxPre + "=" + dev);
                Debug.Log("GameResultEvaluator:calculateBalance: dev2: " + dev2);
                this.BalanceFinal = 0.5f*dev1 + 0.5f * dev2;
            }
        }
        this.BalanceFinal = validScore("BalanceFinal", this.BalanceFinal);
        Debug.Log("Score Calculation Result: balance -> " + this.BalanceFinal);
    }


    string folderPath = "";
    string filePath = "";
    public void saveToXml(Game.PlayerData userData)
    {
        try
        {
            folderPath = System.IO.Path.Combine(Application.persistentDataPath, userData.SavedFolder);
            System.DateTime date = System.DateTime.Now;
            filePath = System.IO.Path.Combine(folderPath, "Spielauswertung.xml");
            XmlIO.Save<GameResultEvaluator>(filePath, this);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }


    /*********************************************************************************************/
    private float evaluateCollectingSmileyDistance(float distance)
    {
        if (distance > 2.0f)
        {
            return 0.0f;
        }
        else
        {
            return 1.0f - distance / 2.0f;
        }

    }

    private float evaluateCarAppleDistance(float distance)
    {
        if (distance > 2.5f)
        {
            return 0.0f;
        } else
        {
            return 1.0f - distance / 2.5f;
        }
    }

    private float evaluateFbsNonErrorTime(float nonErrorTime)
    {
        if (nonErrorTime> FbsConsts.TASK_EXECUTION_DURATION)
        {
            return 1.0f;
        }
        else
        {
            return nonErrorTime / FbsConsts.TASK_EXECUTION_DURATION;
        }
    }

    private float evaluateJpsPressureDeviation(float dev)
    {
        if ( dev > 0.4f)
        {
            return 0.0f;
        } else
        {
            return 1.0f - dev / 0.4f;
        }
    }

    private float evaluateAfsErrors(float errors)
    {
        if (errors > 15.0f)
        {
            return 0.0f;
        } else
        {
            return  (15.0f - errors )/15.0f;
        }
    }

    private float evaluateFirstReactionFromAppleGame(float reaction)
    {
        if (reaction > 3.0f)
        {
            return 0.0f;
        } else
        {
            return (3.0f - reaction) / 3.0f; 
        }
    }

    private float evaluatePositingReactionFromAppleGame(float reaction)
    {
        if (reaction > 5.0f)
        {
            return 0.0f;
        }
        else
        {
            return (5.0f - reaction) / 4.0f;
        }
    }

    private float evaluateReactionFromColorGame(float reaction)
    {
        if (reaction > 10.0f)
        {
            return 0.0f;
        }
        else
        {
            return 1.0f - reaction / 10.0f;
        }
    }

    private float validScore(string scoreType, float score)
    {
        if (score < 0.0f)
        {
            Debug.LogError("GameResultEvaluator: Invalid " + scoreType + "  value: " + score);
            return 0.0f;
        } else if (score > 1.0f)
        {
            Debug.LogError("GameResultEvaluator: Invalid " + scoreType + "  value: " + score);
            return 1.0f;
        } else
        {
            return score;
        }
    }
}
