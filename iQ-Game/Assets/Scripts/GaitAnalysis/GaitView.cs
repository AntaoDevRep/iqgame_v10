using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GaitView : GaitAppElement
{
    [Header("GameObjects in the background")]
    public Image WalkingRobotImage;
    public GameObject MovingGroundImage;
    public List<Sprite> WalkingRobots;

    [Header("GameObjects in the route selection view")]
    public GameObject SelectRouteView;
    public List<Toggle> RoutesSelectingToggles;
    public ToggleGroup RoutesSelectingTogglesGroup;
    public List<GameObject> Routes;
    public Button RouteSelectionFinishedButton;

    [Header("Text fields to display the proband Id, tester and study")]
    public Text ProbandIdText2;
    public Text StudyText;
    public Text TesterIdText;

    [Header("GameObjects to build the backgrounds")]
    public int RobotFrame;
    public float StepDuration;
    public bool RobotWalks;
    public float GroundMovingSpeed;

    // Start is called before the first frame update
    void Start()
    {
        //this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        //this.GaitMainApp = GameObject.FindObjectOfType<GaitApp>();

        RobotFrame = 0;

        initSelectRoutePanel(this.GaitMainApp.Model.SceneId - 1);
        AddEventsToToggles();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if (RobotWalks)
        {
            UpdatePositionOfGround(GroundMovingSpeed);
        }
    }


    public void SetRouteSelectionPanel(bool enable)
    {
        if ( SelectRouteView != null)
        {
            SelectRouteView.SetActive(enable);
        }
    }


    private void initSelectRoutePanel(int firstRoute)
    {
        RoutesSelectingToggles[firstRoute].isOn = true;
        Routes[firstRoute].SetActive(true);
        this.GaitMainApp.Controller.ActiveRouteController = Routes[firstRoute].GetComponentInChildren<GaitRouteController>();

    }

    public void SetRouteByNo(int no)
    {
        if (RoutesSelectingToggles != null && RoutesSelectingToggles.Count > 0)
        {
            foreach (Toggle toggle in RoutesSelectingToggles)
            {
                if (no == RoutesSelectingToggles.IndexOf(toggle))
                {
                    toggle.isOn = true;
                }
            }
        }
    }

    public void AddEventsToToggles()
    {
        if (RoutesSelectingToggles != null && RoutesSelectingToggles.Count > 0)
        {
            foreach( Toggle toggle in RoutesSelectingToggles)
            {

                toggle.onValueChanged.AddListener((bool on) => {
                    if (on)
                    {
                        ChangeShowedRoute();
                        Debug.Log(" enable ");
                        // Open the panel
                    } else
                    {
                        Debug.Log("ignore");
                    }
                });
            }
        }

    }

    public void RemoveEventsToToggles()
    {
        if (RoutesSelectingToggles != null && RoutesSelectingToggles.Count > 0)
        {
            foreach (Toggle toggle in RoutesSelectingToggles)
            {

                toggle.onValueChanged.AddListener((bool on) => {

                });
            }
        }

    }

    public void ShowProbandInfo()
    {
        if (this.GaitMainApp.Model.Gamedatacontainer.Userdata != null)
        {
            this.ProbandIdText2.text = this.GaitMainApp.Model.Gamedatacontainer.Userdata.ProbandId;
            this.StudyText.text = this.GaitMainApp.Model.Gamedatacontainer.Userdata.Study;
            this.TesterIdText.text = this.GaitMainApp.Model.Gamedatacontainer.Userdata.TesterId;
        }
    }

    //public void SetActivedRoute(int number)
    //{
    //    if (RoutesSelectingToggles != null && RoutesSelectingToggles.Count > 0
    //        && Routes != null && Routes.Count > 0
    //        && RoutesSelectingToggles.Count == Routes.Count
    //        && RoutesSelectingToggles.Count >= number)
    //    {
    //        foreach ( GameObject route in Routes)
    //        {
    //            if ( Routes.IndexOf(route) == number)
    //            {
    //                RoutesSelectingToggles[number].isOn = true;
    //            } else
    //            {
    //                RoutesSelectingToggles[Routes.IndexOf(route)].isOn = false;
    //            }
    //        }
    //    }
    //}

    /**
     * a method that show the route panel depending on the selected toggles in the "select route view"
     */
    public void ChangeShowedRoute()
    {
        if (RoutesSelectingToggles != null && RoutesSelectingToggles.Count > 0
            && Routes != null && Routes.Count > 0
            && RoutesSelectingToggles.Count == Routes.Count)
        {
            foreach (Toggle to in RoutesSelectingToggles)
            {
                int index = RoutesSelectingToggles.IndexOf(to);
                GameObject route = Routes[index];
                if ( to.isOn)
                {
                    route.SetActive(true);
                    this.GaitMainApp.Controller.ActiveRouteController = route.GetComponentInChildren<GaitRouteController>();
                    this.GaitMainApp.Model.SceneId = index + 1;
                    this.GaitMainApp.Controller.ActiveRouteController.SetRightButtonPanel(false);

                } else
                {
                    route.SetActive(false);
                }
            }
        } else
        {
            Debug.LogError("RoutesSelectingToggles/Routes was not set correctly... ");
        }
    }

    public void ChangeRobotWalkingStatus()
    {
        if ( GaitMainApp.Model.RobotShouldWalk())
        {
            RobotWalks = true;
            StartCoroutine(updateRobot());
        } else
        {
            RobotWalks = false;
        }
    }

    private IEnumerator updateRobot()
    {
        while( RobotWalks)
        {
            if (WalkingRobots != null && WalkingRobots.Count > 0)
            {
                updateRobotFrame(RobotFrame, WalkingRobots, WalkingRobotImage);
                yield return new WaitForSeconds(StepDuration);
                if (RobotFrame < WalkingRobots.Count)
                {
                    RobotFrame++;
                }
                else
                {
                    RobotFrame = 0;
                }
            }
        }
    }

    private void updateRobotFrame( int frame, List<Sprite> sprites, Image robot)
    {
        if (sprites != null && sprites.Count > 0)
        {
            foreach (Sprite s in sprites)
            {
                if (sprites.IndexOf(s) == frame)
                {
                    robot.sprite = s;
                }
            }
        }
    }

    private void UpdatePositionOfGround(float speed)
    {
        if ( MovingGroundImage != null)
        {
            Vector3 vector3 = MovingGroundImage.transform.position;
            if (vector3.x > -16.0f)
            {
                vector3.x -= speed;
            } else
            {
                vector3.x = 0.0f;
            }
            MovingGroundImage.transform.position = vector3;
        }
    }
}
