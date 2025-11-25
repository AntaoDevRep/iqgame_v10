using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControlFootManager : BFS_Element
{
    [Header("Audios for choosing control foot region")]
    public GameObject SelectFootAudio;
    public GameObject UseLeftFootAudio;
    public GameObject UseRightFootAudio;
    [Header("Texts for choosing control foot region")]
    public GameObject SelectFootText;
    public GameObject UseLeftFootText;
    public GameObject UseRightFootText;
    [Header("Foot region objects")]
    public GameObject LeftFoot;
    public GameObject RightFoot;
    [Header("Button to select control foot region")]
    public Button SelectLeftFootButton;
    public Button SelectRightFootButton;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Init()
    {
        if (BfsApp.Controller.Gamedatacontainer.BalloonGameSetting.GetControlFootOrder() == null )
        {
            // allow user to choose the control foot
            SelectFootAudio.SetActive(true);
            UseLeftFootAudio.SetActive(false);
            UseRightFootAudio.SetActive(false);

            SelectFootText.SetActive(true);
            UseLeftFootText.SetActive(false);
            UseRightFootText.SetActive(false);

            LeftFoot.SetActive(true);
            RightFoot.SetActive(true);

            SelectLeftFootButton.gameObject.SetActive(true);
            SelectRightFootButton.gameObject.SetActive(true);
        }
        else if (BfsApp.Controller.Gamedatacontainer.BalloonGameSetting.GetControlFootOrder().Count == 1)
        {
            if (BfsApp.Controller.Gamedatacontainer.BalloonGameSetting.GetControlFootOrder()[0] == Score.FootArea.LM)
            {
                // inform the user to play with the left forefoot
                SelectFootAudio.SetActive(false);
                UseLeftFootAudio.SetActive(true);
                UseRightFootAudio.SetActive(false);

                SelectFootText.SetActive(false);
                UseLeftFootText.SetActive(true);
                UseRightFootText.SetActive(false);

                LeftFoot.SetActive(true);
                RightFoot.SetActive(false);

                SelectLeftFootButton.gameObject.SetActive(false);
                SelectRightFootButton.gameObject.SetActive(false);

                BfsApp.Controller.ControlFootArea = Score.FootArea.LM;

                Invoke("StartGame", UseLeftFootAudio.GetComponentInChildren<AudioSource>().clip.length);

            }
            else if (BfsApp.Controller.Gamedatacontainer.BalloonGameSetting.GetControlFootOrder()[0] == Score.FootArea.RM)
            {
                    // inform the user to play with the left forefoot
                    SelectFootAudio.SetActive(false);
                    UseLeftFootAudio.SetActive(false);
                    UseRightFootAudio.SetActive(true);

                    SelectFootText.SetActive(false);
                    UseLeftFootText.SetActive(false);
                    UseRightFootText.SetActive(true);

                    LeftFoot.SetActive(false);
                    RightFoot.SetActive(true);

                    SelectLeftFootButton.gameObject.SetActive(false);
                    SelectRightFootButton.gameObject.SetActive(false);

                BfsApp.Controller.ControlFootArea = Score.FootArea.RM;

                Invoke("StartGame", UseRightFootAudio.GetComponentInChildren<AudioSource>().clip.length);
            }
        }
    }

    public void OnPlayWithLeftFootButtonClicked()
    {
        BfsApp.Controller.Gamedatacontainer.BalloonGameSetting.OnControlFootOrderDefined(Score.FootArea.LM, Score.FootArea.RM);
        BfsApp.Controller.ControlFootArea = Score.FootArea.LM;
        StartGame();
    }


    public void OnPlayWithRightFootButtonClicked()
    {
        BfsApp.Controller.Gamedatacontainer.BalloonGameSetting.OnControlFootOrderDefined(Score.FootArea.RM, Score.FootArea.LM);
        BfsApp.Controller.ControlFootArea = Score.FootArea.RM;
        StartGame();

    }

    private void StartGame()
    {
        BfsApp.Controller.StartGame();
    }
}
