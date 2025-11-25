using UnityEngine;

public class ScoreListAdapter : MonoBehaviour
{
    public MainGameDataContainer Gamedatacontainer;
    public VersionScoreBinder[] VersionScoreLevels;
    // Use this for initialization
    void Start()
    {
        try
        {
            VersionScoreLevels = this.gameObject.GetComponentsInChildren<VersionScoreBinder>();

            foreach (VersionScoreBinder vsb in VersionScoreLevels)
            {
                vsb.startVersionScoreBinder();
            }

            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            if (Gamedatacontainer != null)
            {
                if (Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList() != null)
                {
                    int enableScoreLevelNum = 0;
                    int bfsScoreLevelsNum = 0;
                    if (Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList().Count > 0 && Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList().Count < 8)
                    {
                        bfsScoreLevelsNum = Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList().Count / 2;
                    }

                    int afsScoreLevelsNum = 0;
                    if (Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList().Count > 0 && Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList().Count < 4)
                    {
                        afsScoreLevelsNum = Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList().Count;
                    }

                    int fbsScoreLevelsNum = 0;
                    if (Gamedatacontainer.tTestsScoreData.GetFbsTestsScoreDataList().Count > 0 && Gamedatacontainer.tTestsScoreData.GetFbsTestsScoreDataList().Count < 4)
                    {
                        fbsScoreLevelsNum = Gamedatacontainer.tTestsScoreData.GetFbsTestsScoreDataList().Count;
                    }

                    if (bfsScoreLevelsNum > enableScoreLevelNum)
                    {
                        enableScoreLevelNum = bfsScoreLevelsNum;
                    }
                    if (afsScoreLevelsNum > enableScoreLevelNum)
                    {
                        enableScoreLevelNum = afsScoreLevelsNum;
                    }
                    if (fbsScoreLevelsNum > enableScoreLevelNum)
                    {
                        enableScoreLevelNum = fbsScoreLevelsNum;
                    }

                    //Debug.Log("Enable " + enableScoreLevelNum + " levels of test score in the list... ");

                    for (int index = 0; index < VersionScoreLevels.Length; index++)
                    {
                        if (index < enableScoreLevelNum)
                        {
                            VersionScoreLevels[index].gameObject.SetActive(true);
                        }
                        else
                        {
                            VersionScoreLevels[index].gameObject.SetActive(false);
                        }
                    }

                    for (int index = 0; index < VersionScoreLevels.Length; index++)
                    {
                        if (index < bfsScoreLevelsNum)
                        {
                            VersionScoreLevels[index].updateVersionBfsScore(Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList()[index * 2]);
                            VersionScoreLevels[index].updateVersionBfsScore(Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList()[index * 2 + 1]);
                        }
                    }

                    for (int index = 0; index < VersionScoreLevels.Length; index++)
                    {
                        if (index < afsScoreLevelsNum)
                        {
                            VersionScoreLevels[index].updateVersionAfsScore(Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList()[index]);
                        }
                    }

                    for (int index = 0; index < VersionScoreLevels.Length; index++)
                    {
                        if (index < fbsScoreLevelsNum)
                        {
                            VersionScoreLevels[index].updateVersionFbsScore(Gamedatacontainer.tTestsScoreData.GetFbsTestsScoreDataList()[index]);
                        }
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            //Debug.LogError("MainGameDataContainer was not found.");

        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
