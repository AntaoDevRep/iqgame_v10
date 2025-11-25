using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

[Serializable]
public class ReactionDataArray: IJsonInterface
{
    public string testId { set; get; }
    public int sectionNr { set; get; }
    public float signal1{ set; get; }
    public float signal2{ set; get; }
    public float signal3{ set; get; }
    public float signal4 { set; get; }
    public float average { set; get; }

    public ReactionDataArray()
    {

    }

    public ReactionDataArray(string test, int section)
    {
        this.testId = test;
        this.sectionNr = section;
        this.signal1 = 0.0f;
        this.signal2 = 0.0f;
        this.signal3 = 0.0f;
        this.signal4 = 0.0f;
        this.average = 0.0f;
    }

    public void updateReactionDataArray(string test, int section, ReactionTestSteps step, float time)
    {
        if (test != this.testId)
        {
            Debug.LogError("Wrong test ID");
        }
        else if (section != this.sectionNr)
        {
            Debug.LogError("Wrong test section number");
        }
        else
        {
            switch (step)
            {
                case ReactionTestSteps.GREEN_1:
                    this.signal1 = time;
                    break;
                case ReactionTestSteps.GREEN_2:
                    this.signal2 = time;
                    break;
                case ReactionTestSteps.GREEN_3:
                    this.signal3 = time;
                    break;
                case ReactionTestSteps.GREEN_4:
                    this.signal4 = time;
                    break;
                default: break;
            }
        }
        //reactionDataArray.Add(new ReactionData(testID, step, time));
    }

    public float calculateReactionTime(string userID, int section)
    {
        if (userID != this.testId)
        {
            Debug.LogError("Wrong tester ID");
            return 0.0f;
        }
        else if (section != this.sectionNr)
        {
            Debug.LogError("Wrong test section number");
            return 0.0f;
        }
        else if (this.signal1 == 0 && this.signal2 == 0 && this.signal3 == 0 && this.signal4 == 0)
        {
            return 0.0f;
        }
        else
        {
            int signals = 0;
            if (this.signal1 != 0)
            {
                signals++;
                this.average += this.signal1;
            }

            if (this.signal2 != 0)
            {
                signals++;
                this.average += this.signal2;
            }

            if (this.signal3 != 0)
            {
                signals++;
                this.average += this.signal3;
            }

            if (this.signal4 != 0)
            {
                signals++;
                this.average += this.signal4;
            }

            this.average = this.average / signals;
            return this.average;
        }
    }

    public string ToJsonString()
    {
        return JsonUtility.ToJson(this);
    }

    private string testDataFolder;
    private int testSection;
    public void save(string savedFolder, int sectionNo)
    {
        try
        {
            testSection = sectionNo;
            testDataFolder = savedFolder;
            Thread saveThread = new Thread(run);
            saveThread.Start();

        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    void run()
    {
        JsonIO.save(testDataFolder + Const.REACTIONSFILENAME + testSection + Const.TXTFILE, JsonHelper.OneObjectToJSON<ReactionDataArray>(this));
    }
}
   


public class ReactionData
{
    public string TesterID { set; get; }
    public string Testschritt { set; get; }
    public float Reaktionszeit { set; get; }

    public ReactionData(string testID, ReactionTestSteps step, float time)
    {
        this.TesterID = testID;
        this.Testschritt = step.ToString();
        this.Reaktionszeit = time;
    }
}
