using UnityEngine;
using UnityEngine.UI;

public partial class AFS_View : AFS_Element
{

    // Use this for initialization
    void Start()
    {
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        this.AFS_App = GameObject.FindObjectOfType<AFS_Application>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AFS_View_Init()
    {

        AFS_App.Afs_viewpresenter.SettingPanel_Init();
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);

        if (AFS_App.Afs_model.Gamedatacontainer != null)
        {
            AFS_App.Afs_viewpresenter.setTestName(AFS_App.Afs_model.Gamedatacontainer.GameData);
        }
    }




}

//view class for home panel
public partial class AFS_View : AFS_Element
{
    public void AFS_Homepanel_View_Funs()
    {
        //  AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
        AFS_App.Afs_viewpresenter.Taskdetailspanel.SetActive(true);
        AFS_App.Afs_viewpresenter.TotalResultpanel.SetActive(false);

    }

}

//view class for tutorial panel
public partial class AFS_View : AFS_Element
{
    public void AFS_Tutorialpanel_View_Funs()
    {
        //  AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);

    }


    /**
 * Event Functions in Tutorial Panel
 */
    public void Tutorial_Step1_Toggles_Event_Func()
    {
        if (AFS_App.Afs_viewpresenter.Sitting_Option_Toggle.isOn == true && AFS_App.Afs_viewpresenter.Standing_Option_Toggle.isOn == false)
        {
            AFS_App.Afs_viewpresenter.SittingPanel.GetComponent<Image>().color = AFS_App.Afs_viewpresenter.Panel_Enable_Color;
            AFS_App.Afs_viewpresenter.StandingPanel.GetComponent<Image>().color = AFS_App.Afs_viewpresenter.Panel_Disable_Color;
            AFS_App.Afs_viewpresenter.SittingPanel_Step2.SetActive(true);
            AFS_App.Afs_viewpresenter.StandingPanel_Step2.SetActive(false);
            //Debug.Log("During the test, the user will " + AFS_App.Afs_model.Afs_settingdata.SetSitorStand(Setting.FBS_Setting_Parameters.Sit));
        }
        else if (AFS_App.Afs_viewpresenter.Sitting_Option_Toggle.isOn == false && AFS_App.Afs_viewpresenter.Standing_Option_Toggle.isOn == true)
        {
            AFS_App.Afs_viewpresenter.SittingPanel.GetComponent<Image>().color = AFS_App.Afs_viewpresenter.Panel_Disable_Color;
            AFS_App.Afs_viewpresenter.StandingPanel.GetComponent<Image>().color = AFS_App.Afs_viewpresenter.Panel_Enable_Color;
            AFS_App.Afs_viewpresenter.SittingPanel_Step2.SetActive(false);
            AFS_App.Afs_viewpresenter.StandingPanel_Step2.SetActive(true);
            //Debug.Log("During the test, the user will" + AFS_App.Afs_model.Afs_settingdata.SetSitorStand(Setting.FBS_Setting_Parameters.Stand));
        }
        else
        {
            //Debug.Log("Wrong Input String from the toggles of Tutorial Step 1.");
        }

    }


}

//view class for game panel
public partial class AFS_View : AFS_Element
{
    public void AFS_Gamepanel_View_Update()
    {
        AFS_App.Afs_viewpresenter.CollectAppleDisplayPanel_func(true, AFS_App.Afs_model.Collect_Apples_Num);

    }

    public void AFS_Gamepanel_View_Tutorialphase_Update()
    {
        AFS_App.Afs_viewpresenter.CollectAppleDisplayPanel_Tutorialphase_func(true, AFS_App.Afs_model.Collect_Apples_Num);

    }


}

//view class for Result panel
public partial class AFS_View : AFS_Element
{
    public void AFS_Resultpanel_View_Funs()
    {
        //    AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);




    }

}

//view class for Setting panel
public partial class AFS_View : AFS_Element
{
    public void AFS_Settingpanel_View_Funs()
    {
        //   AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);

    }

}

