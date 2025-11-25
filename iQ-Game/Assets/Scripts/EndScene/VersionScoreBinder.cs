using UnityEngine;
using UnityEngine.UI;

public class VersionScoreBinder : MonoBehaviour
{
    public Text tVersionText;
    public Text tBfsLeftScoreText;
    public Text tBfsRightScoreText;
    public Text tAfsScoreText;
    public Text tFbsScoreText;
    public Text[] aContainedTexts;

    private string sLevel1 = "Experte";
    private string sLevel2 = "Könner";
    private string sLevel3 = "Fortgeschrittener";
    private string sLevel4 = "Anfänger";

    // Use this for initialization
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {

    }

    public void startVersionScoreBinder()
    {
        aContainedTexts = this.GetComponentsInChildren<Text>();
        if (aContainedTexts.Length == 5)
        {
            tVersionText = aContainedTexts[0];
            tBfsLeftScoreText = aContainedTexts[1];
            tBfsRightScoreText = aContainedTexts[2];
            tAfsScoreText = aContainedTexts[3];
            tFbsScoreText = aContainedTexts[4];

            //skip the setting of version text
            for (int index = 1; index < aContainedTexts.Length; index++)
            {
                aContainedTexts[index].text = "--";
            }
        }
        else
        {
            //Debug.LogError("wrong aContainedTexts number in VersionScoreBinder..");
        }
    }


    public void updateVersionBfsScore(Game.BfsScoreData bfsScoreData)
    {
        if (bfsScoreData.GetControlFoot() == Score.FootArea.LM)
        {

            this.tBfsLeftScoreText.text = getScoreLevel(bfsScoreData.GetScorePercent());
        }
        else if (bfsScoreData.GetControlFoot() == Score.FootArea.RM)
        {
            this.tBfsRightScoreText.text = getScoreLevel(bfsScoreData.GetScorePercent());
        }
    }

    public void updateVersionAfsScore(Game.AfsScoreData afsScoreData)
    {
        this.tAfsScoreText.text = getScoreLevel(afsScoreData.GetScorePercent());
    }

    public void updateVersionFbsScore(Game.FbsScoreData fbsScoreData)
    {
        this.tFbsScoreText.text = getScoreLevel(fbsScoreData.GetScorePercent());
    }

    private string getScoreLevel(float percent)
    {
        if (percent > 0.75f)
        {
            return sLevel1;
        }
        else if (percent > 0.50f)
        {
            return sLevel2;
        }
        else if (percent > 0.25f)
        {
            return sLevel3;
        }
        else
        {
            return sLevel4;
        }
    }

}
