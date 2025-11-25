using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Basic Class
/// </summary>
public partial class BFS_View : BFS_Element
{
    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}


/// <summary>
/// partical class for the navigation of views
/// </summary>
public partial class BFS_View : BFS_Element
{
    [Header("Panel contains the practice steps and related skyline")]
    public GameObject PracticePanel; //20
    public GameObject PracticeSkyline;
    [Header("Panel allows the user to choose the control foot")]
    public GameObject ChooseFootPanel;
    [Header("Panel that the user plays the game and different skylines upon length")]
    public GameObject GamePanel; //20
    public GameObject Selected_Skyline;
    public GameObject fourVersionsSkyLines;
    public GameObject shortSkyline;
    public GameObject middleSkyline;
    public GameObject longSkyline;
    [Header("Elements in the Game Panel")]
    public GameObject TakeOffPanel;
    public GameObject ResetPanel;
    public GameObject LandingPanel;
    public GameObject FinishPanel;
    public GameObject FailedAfterCollisionPanel;
    public GameObject SmileyPanel;
    public GameObject BallonLifePanel;
    public GameObject FlyingProgressBar;
    public Slider ProgressSlider;
    [Header("Difficulty Level Indicator in the Game Panel")]
    public DifficultyLevelIndicator MyDifficultyLevelIndicator;


    /// <summary>
    /// set up the skyline according to the game level
    /// </summary>
    /// <param name="flag">enable?</param>
    /// <param name="gameLevel">short, middle or long</param>
    public void SetSkylineWithGameLevel(bool flag, Game.Level gameLevel)
    {
        if (flag)
        {
            fourVersionsSkyLines.SetActive(true);
            switch (gameLevel)
            {
                case Game.Level.shortV:
                    shortSkyline.SetActive(true);
                    Selected_Skyline = shortSkyline;
                    Destroy(middleSkyline);
                    Destroy(longSkyline);
                    break;
                case Game.Level.middleV:
                    middleSkyline.SetActive(true);
                    Selected_Skyline = middleSkyline;
                    Destroy(shortSkyline);
                    Destroy(longSkyline);
                    break;
                case Game.Level.longV:
                    longSkyline.SetActive(true);
                    Selected_Skyline = longSkyline;
                    Destroy(shortSkyline);
                    Destroy(middleSkyline);
                    break;
                default:
                    //Debug.LogError("wrong game level in BFS_VIEW");
                    break;
            }

            //Set the selected Skylines
            Selected_Skyline.GetComponent<Skyline_ViewPresenter>().Set_the_Skyline();
            SaveSmileyLocationsToBfsData(Selected_Skyline, BfsApp.Model.bfs_data);
        }
        else
        {
            fourVersionsSkyLines.SetActive(false);
        }


    }

    /// <summary>
    /// submethod of function:SetSkylineWithGameLevel()
    /// save the smiley locations and other parameters in the bfs data model
    /// </summary>
    /// <param name="enabledSkyLine"></param>
    /// <param name="bfsData"></param>
    private void SaveSmileyLocationsToBfsData(GameObject enabledSkyLine, Score.BFS_Data bfsData)
    {
        if (enabledSkyLine != null)
        {
            BFS_Mainsmiley[] allMainSmileys = enabledSkyLine.GetComponentsInChildren<BFS_Mainsmiley>();
            BFS_Subsmiley[] allSubSmileys = enabledSkyLine.GetComponentsInChildren<BFS_Subsmiley>();
            foreach (BFS_Mainsmiley mainSmiley in allMainSmileys)
            {
                bfsData.updateMissionMainSmileyData(mainSmiley.GetBelongedMissionNumber(), mainSmiley.gameObject.transform.position);
            }
            foreach (BFS_Subsmiley subSmiley in allSubSmileys)
            {
                bfsData.updateMissionSubSmileyData(subSmiley.GetBelongedMissionName(), subSmiley.gameObject.transform.position);
            }
        }
    }

    /// <summary>
    /// enable the practice panel and disable others
    /// </summary>
    public void EnablePracticePanel()
    {
        PracticePanel.SetActive(true);
        PracticeSkyline.SetActive(true);
        ChooseFootPanel.SetActive(false);
        GamePanel.SetActive(false);
    }

    /// <summary>
    ///  enable the choose foot panel and disable others
    /// </summary>
    public void EnableChooseFootPanel()
    {
        PracticePanel.SetActive(false);
        PracticeSkyline.SetActive(false);
        ChooseFootPanel.SetActive(true);
        GamePanel.SetActive(false);
    }

    /// <summary>
    ///  enable the game panel and disable others
    /// </summary>
    public void EnableGamePanel()
    {
        PracticePanel.SetActive(false);
        PracticeSkyline.SetActive(false);
        ChooseFootPanel.SetActive(false);
        GamePanel.SetActive(true);
    }

    /// <summary>
    /// a method to enable/disable the required panel
    /// </summary>
    /// <param name="panel">the required panel</param>
    /// <param name="enabled">enable/disable</param>
    public void SetPanel(GameObject panel, bool enabled)
    {
        if (panel != null)
        {
            panel.SetActive(enabled);
        } else
        {
            Debug.LogError("panel is null in BFS_View ... ");
        }
    }

    /// <summary>
    /// a method that controls the balloon life panel that shows the rest life of the balloon, max. 3 lives
    /// </summary>
    /// <param name="enable_flag"></param>
    /// <param name="life"></param>
    public void BallonLifePanel_func(bool enable_flag, int life)
    {
        BallonLifePanel.SetActive(enable_flag);
        //Text BallonLifePanel_Text = BallonLifePanel.GetComponentInChildren<Text>();

        Image[] BallonLifePanel_Image = BallonLifePanel.GetComponentsInChildren<Image>();

        //BallonLifePanel_Text.text = "Versuchen:";

        switch (life)
        {
            case 0:
                BallonLifePanel_Image[1].enabled = false;
                BallonLifePanel_Image[2].enabled = false;
                BallonLifePanel_Image[3].enabled = false;
                break;
            case 1:
                BallonLifePanel_Image[1].enabled = false;
                BallonLifePanel_Image[2].enabled = false;
                BallonLifePanel_Image[3].enabled = true;
                break;
            case 2:
                BallonLifePanel_Image[1].enabled = false;
                BallonLifePanel_Image[2].enabled = true;
                BallonLifePanel_Image[3].enabled = true;
                break;
            case 3:
                BallonLifePanel_Image[1].enabled = true;
                BallonLifePanel_Image[2].enabled = true;
                BallonLifePanel_Image[3].enabled = true;
                break;
            default:
                BallonLifePanel_Image[1].enabled = false;
                BallonLifePanel_Image[2].enabled = false;
                BallonLifePanel_Image[3].enabled = false;
                break;
        }

    }

    /// <summary>
    /// set up the panel showing the number of the collected smileys
    /// </summary>
    /// <param name="enable_flag">whether the panel should be enabled or not?</param>
    /// <param name="smileynum">collected smiley number</param>
    /// <param name="maxnum">total smileys number</param>
    public void SetUpCollectedSmileyPanel(bool enable_flag, int smileynum, int maxnum)
    {
        SmileyPanel.SetActive(enable_flag);
        Text SmileyPanel_Text = SmileyPanel.GetComponentInChildren<Text>();
        SmileyPanel_Text.text = "Smileys: " + smileynum.ToString() + "/" + maxnum.ToString();
    }

    public Vector3 SkylineStartPos;
    public Vector3 SkylineEndPos;
    /// <summary>
    /// set up the panel that showing the progress of the whole flight
    /// </summary>
    /// <param name="enable_flag"></param>
    public void FlyingProgressBarFunc(bool enable_flag)
    {
        Vector3 balloonPos = BfsApp.PlayerController.gameObject.transform.position;
        float progress = (balloonPos.x - SkylineStartPos.x) / (SkylineEndPos.x - SkylineStartPos.x);
        FlyingProgressBar.SetActive(enable_flag);
        if (enable_flag)
        {
            try
            {

                if (progress >= 0f && progress <= 1.0f)
                {
                    ProgressSlider.value = progress;
                }
                else
                {
                    ProgressSlider.value = 0.0f;
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }

}

