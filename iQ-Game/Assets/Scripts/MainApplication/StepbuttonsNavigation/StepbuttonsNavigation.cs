using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class StepbuttonsNavigation : MainapplicationElement
{
    private const string Homemenu = "Hauptmenü";
    private const string StartPlay = "Starte Spiel";
    private const string Pause = "Pause";
    private const string Resume = "Fortsetzen";
    private const string Score = "Punktestand";
    private const string Analysis = "Analyse";
    private const string Weiter = "Weiter";

    public int GameStep { set; get; } //implementation of ButtonNavigation
    public List<GameObject> ListofGameSteps = new List<GameObject>();//-------Game steps

    public int step = 0;
    public string ButtonNavigationFlag = "run";


    public Button LeftButton;
    public Button RightButton;
    public Text LeftButtonText;
    public Text RightButtonText;

    //public Sprite NextButton_Imagesource;
    //public Sprite BackButton_Imagesource;


    // Use this for initialization
    void Start()
    {
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();


        GameStep = 0;
        //Debug.Log(SceneManager.GetActiveScene().name);
        if (SceneManager.GetActiveScene().name == MyGUI.F_Game_Tutorial || SceneManager.GetActiveScene().name == MyGUI.B_Game_Tutorial || SceneManager.GetActiveScene().name == MyGUI.A_Game_Tutorial)
        {
            ButtonStepsNavigationinTutorial(0);
            //Debug.Log("Tutorial");
        }
        if (SceneManager.GetActiveScene().name == MyGUI.F_Game_Easy || SceneManager.GetActiveScene().name == MyGUI.F_Game_Normal || SceneManager.GetActiveScene().name == MyGUI.F_Game_Expert)
        {
            ButtonStepsNavigationFarbspiel(1);
            //Debug.Log("ButtonStepsNavigationFarbspielInitialization");
        }
        if (SceneManager.GetActiveScene().name == MyGUI.B_Game_Easy || SceneManager.GetActiveScene().name == MyGUI.B_Game_Normal || SceneManager.GetActiveScene().name == MyGUI.B_Game_Expert)
        {
            ButtonStepsNavigationinBallonfahrt(1);
            //Debug.Log("ButtonStepsNavigationinBallonfahrtInitialization");
        }
        Check_GamestepsNumber();
        ButtonNavigationFlag = "run";

    }

    // Update is called once per frame
    void Update()
    {
        step = GameStep;

    }

    public void Check_GamestepsNumber()
    {
        if (ListofGameSteps.Count == 0)
        {
            //push error
            //Debug.Log("Wrong game steps setting!");
        }
        else
        {
            if (SceneManager.GetActiveScene().name == MyGUI.F_Game_Tutorial)
            {

            }

            if (SceneManager.GetActiveScene().name == MyGUI.F_Game_Easy || SceneManager.GetActiveScene().name == MyGUI.F_Game_Normal || SceneManager.GetActiveScene().name == MyGUI.F_Game_Expert)
            {
                if (ListofGameSteps.Count != 3)
                {
                    //push error
                    //Debug.Log("Farbspiel game steps setting is wrong!");
                }
            }

            {
                if (SceneManager.GetActiveScene().name == MyGUI.B_Game_Tutorial)
                {

                }

                if (SceneManager.GetActiveScene().name == MyGUI.B_Game_Easy || SceneManager.GetActiveScene().name == MyGUI.B_Game_Normal || SceneManager.GetActiveScene().name == MyGUI.B_Game_Expert)
                {
                    if (ListofGameSteps.Count != 4)
                    {
                        //push error
                        //Debug.Log("Ballonfahrt game steps setting is wrong!");
                    }
                }

                if (SceneManager.GetActiveScene().name == MyGUI.A_Game_Tutorial)
                {

                }

                if (SceneManager.GetActiveScene().name == MyGUI.A_Game_Easy || SceneManager.GetActiveScene().name == MyGUI.A_Game_Normal || SceneManager.GetActiveScene().name == MyGUI.A_Game_Expert)
                {
                    if (ListofGameSteps.Count != 4)
                    {
                        //push error
                        //Debug.Log("Apple game steps setting is wrong!");
                    }
                }
            }
        }


    }

    public void ButtonStepsNavigationFarbspiel(int ButtonInput)
    {

        Image LeftbuttonsImage = LeftButton.GetComponent<Image>();
        Image RightbuttonsImage = RightButton.GetComponent<Image>();

        //Initialization step
        if (ButtonInput == 0 && GameStep == 0)
        {
            LeftButtonText.text = Homemenu;
            RightButtonText.text = StartPlay;
            for (int i = 0; i < ListofGameSteps.Count; i++)
            {
                if (i == GameStep)
                {
                    //Debug.Log("step" + i.ToString() + "\n");
                    ListofGameSteps[i].SetActive(true);
                }
                else
                {
                    ListofGameSteps[i].SetActive(false);
                }
            }
        }
        //In game steps
        if (ButtonInput == -1)
        {
            for (int j = 0; j < ListofGameSteps.Count; j++)
            {
                ListofGameSteps[j].SetActive(false);
            }
            //load menu scene...
            MyGUI.instance._INavigation = -1;
            MyGUI.instance.HomeMenuNavigationInput(0);
            //Debug.Log("Loading the menu scene");
        }
        else if (ButtonInput == 1)
        {
            if (GameStep == 0) //from introduction to game
            {
                GameStep += ButtonInput;
                //load game step
                for (int i = 0; i < ListofGameSteps.Count; i++)
                {
                    if (i == GameStep)
                    {
                        //Debug.Log("step" + i.ToString() + "\n");
                        ListofGameSteps[i].SetActive(true);
                    }
                    else
                    {
                        ListofGameSteps[i].SetActive(false);
                    }

                }
                LeftButtonText.text = Homemenu;
                RightButtonText.text = Weiter;
            }
            else if (GameStep == 1 || GameStep == 2)
            {
                GameStep += ButtonInput;
                LeftButtonText.text = Homemenu;
                RightButtonText.text = Weiter;
                //load  step
                for (int i = 0; i < ListofGameSteps.Count; i++)
                {
                    if (i == GameStep)
                    {
                        //Debug.Log("step" + i.ToString() + "\n");
                        ListofGameSteps[i].SetActive(true);
                    }
                    else
                    {
                        ListofGameSteps[i].SetActive(false);
                    }

                }
            }
            else if (GameStep == 3)//switch between Pause and Resume before game finishes.
            {
                if (ButtonNavigationFlag == "run")
                {
                    ButtonNavigationFlag = "pause";
                    LeftButtonText.text = Homemenu;
                    RightButtonText.text = Resume;
                }
                else if (ButtonNavigationFlag == "pause")
                {
                    ButtonNavigationFlag = "run";
                    LeftButtonText.text = Homemenu;
                    RightButtonText.text = Pause;
                }
                else if (ButtonNavigationFlag == "finish")
                {
                    ButtonNavigationFlag = "run";
                    GameStep += ButtonInput;
                    //load score step
                    for (int i = 0; i < ListofGameSteps.Count; i++)
                    {
                        if (i == GameStep)
                        {
                            //Debug.Log("step" + i.ToString() + "\n");
                            ListofGameSteps[i].SetActive(true);
                        }
                        else
                        {
                            ListofGameSteps[i].SetActive(false);
                        }

                    }
                    LeftButtonText.text = Homemenu;
                    RightButtonText.text = Analysis;
                }
            }
            else if (GameStep == 4)//result
            {
                GameStep += ButtonInput;
                //load analysis step
                for (int i = 0; i < ListofGameSteps.Count; i++)
                {
                    if (i == GameStep)
                    {
                        //Debug.Log("step" + i.ToString() + "\n");
                        ListofGameSteps[i].SetActive(true);
                    }
                    else
                    {
                        ListofGameSteps[i].SetActive(false);
                    }

                }
                LeftButtonText.text = Homemenu;
                RightButtonText.text = Score;
            }
            else if (GameStep == 5)//analysis
            {
                GameStep -= ButtonInput;
                //load analysis step
                for (int i = 0; i < ListofGameSteps.Count; i++)
                {
                    if (i == GameStep)
                    {
                        //Debug.Log("step" + i.ToString() + "\n");
                        ListofGameSteps[i].SetActive(true);
                    }
                    else
                    {
                        ListofGameSteps[i].SetActive(false);
                    }

                }
                LeftButtonText.text = Homemenu;
                RightButtonText.text = Analysis;
            }
        }
        else if (ButtonInput == 11)
        {
            ButtonNavigationFlag = "finish";
            LeftButtonText.text = Homemenu;
            RightButtonText.text = Score;

        }
    }
    /*****************************************************************************************/
    public void ButtonStepsNavigationinBallonfahrt(int ButtonInput)
    {

        Image LeftbuttonsImage = LeftButton.GetComponent<Image>();
        Image RightbuttonsImage = RightButton.GetComponent<Image>();

        //Initialization step
        if (ButtonInput == 0 && GameStep == 0)
        {
            LeftButtonText.text = Homemenu;
            RightButtonText.text = StartPlay;
            for (int i = 0; i < ListofGameSteps.Count; i++)
            {
                if (i == GameStep)
                {
                    //Debug.Log("step" + i.ToString() + "\n");
                    ListofGameSteps[i].SetActive(true);
                }
                else
                {
                    ListofGameSteps[i].SetActive(false);
                }
            }
        }
        //In game steps
        if (ButtonInput == -1)
        {
            for (int j = 0; j < ListofGameSteps.Count; j++)
            {
                ListofGameSteps[j].SetActive(false);
            }
            //load menu scene...
            MyGUI.instance._INavigation = -1;
            MyGUI.instance.HomeMenuNavigationInput(0);
            //Debug.Log("Loading the menu scene");
        }
        else if (ButtonInput == 1)
        {
            if (GameStep == 0) //from introduction to game
            {
                GameStep += ButtonInput;
                //load game step
                for (int i = 0; i < ListofGameSteps.Count; i++)
                {
                    if (i == GameStep)
                    {
                        //Debug.Log("step" + i.ToString() + "\n");
                        ListofGameSteps[i].SetActive(true);
                    }
                    else
                    {
                        ListofGameSteps[i].SetActive(false);
                    }

                }
                LeftButtonText.text = Homemenu;
                RightButtonText.text = Pause;
            }
            else if (GameStep == 1)//switch between Pause and Resume before game finishes.
            {
                if (ButtonNavigationFlag == "run")
                {
                    ButtonNavigationFlag = "pause";
                    LeftButtonText.text = Homemenu;
                    RightButtonText.text = Resume;
                }
                else if (ButtonNavigationFlag == "pause")
                {
                    ButtonNavigationFlag = "run";
                    LeftButtonText.text = Homemenu;
                    RightButtonText.text = Pause;
                }
                else if (ButtonNavigationFlag == "finish")
                {
                    ButtonNavigationFlag = "run";
                    GameStep += ButtonInput;
                    //load score step
                    for (int i = 0; i < ListofGameSteps.Count; i++)
                    {
                        if (i == GameStep)
                        {
                            //Debug.Log("step" + i.ToString() + "\n");
                            ListofGameSteps[i].SetActive(true);
                        }
                        else
                        {
                            ListofGameSteps[i].SetActive(false);
                        }

                    }
                    LeftButtonText.text = Homemenu;
                    RightButtonText.text = Analysis;
                }
            }
            else if (GameStep == 2)//result
            {
                GameStep += ButtonInput;
                //load analysis step
                for (int i = 0; i < ListofGameSteps.Count; i++)
                {
                    if (i == GameStep)
                    {
                        //Debug.Log("step" + i.ToString() + "\n");
                        ListofGameSteps[i].SetActive(true);
                    }
                    else
                    {
                        ListofGameSteps[i].SetActive(false);
                    }

                }
                LeftButtonText.text = Homemenu;
                RightButtonText.text = Score;
            }
            else if (GameStep == 3)//analysis
            {
                GameStep -= ButtonInput;
                //load analysis step
                for (int i = 0; i < ListofGameSteps.Count; i++)
                {
                    if (i == GameStep)
                    {
                        //Debug.Log("step" + i.ToString() + "\n");
                        ListofGameSteps[i].SetActive(true);
                    }
                    else
                    {
                        ListofGameSteps[i].SetActive(false);
                    }

                }
                LeftButtonText.text = Homemenu;
                RightButtonText.text = Analysis;
            }
        }
        else if (ButtonInput == 11)
        {
            ButtonNavigationFlag = "finish";
            LeftButtonText.text = Homemenu;
            RightButtonText.text = Score;

        }


    }
    /*****************************************************************************************/
    public void ButtonStepsNavigationinTutorial(int ButtonInput)
    {
        //Image LeftbuttonsImage = LeftButton.GetComponent<Image>();
        //Image RightbuttonsImage = RightButton.GetComponent<Image>();

        GameStep += ButtonInput;
        if (GameStep >= ListofGameSteps.Count || GameStep < 0)
        {
            GameStep = -1;
            for (int j = 0; j < ListofGameSteps.Count; j++)
            {
                ListofGameSteps[j].SetActive(false);
            }
            //load menu scene...
            MyGUI.instance._INavigation = -1;
            MyGUI.instance.HomeMenuNavigationInput(0);
            //Debug.Log("Loading the menu scene");
        }
        else
        {
            if (GameStep == 0)
            {
                //change the text of buttons
                LeftButtonText.text = "Hauptmenü";
                RightButtonText.text = "Weiter";

            }
            else if (GameStep == ListofGameSteps.Count - 1)
            {
                //change the text of buttons
                LeftButtonText.text = "Zurück";
                RightButtonText.text = "Fertig";
            }
            else
            {
                //change the text of buttons
                LeftButtonText.text = "Zurück";
                RightButtonText.text = "Weiter";
            }

            //load game step
            for (int i = 0; i < ListofGameSteps.Count; i++)
            {
                if (i == GameStep)
                {
                    //Debug.Log("step" + i.ToString() + "\n");
                    ListofGameSteps[i].SetActive(true);
                }
                else
                {
                    ListofGameSteps[i].SetActive(false);
                }

            }
        }
    }

    public void ButtonStepsNavigationApfelspiel(int ButtonInput)
    {
        GameStep += ButtonInput;
        if (GameStep >= ListofGameSteps.Count || GameStep < 0)
        {
            GameStep = -1;
            for (int j = 0; j < ListofGameSteps.Count; j++)
            {
                ListofGameSteps[j].SetActive(false);
            }
            //load menu scene...
            MyGUI.instance._INavigation = -1;
            MyGUI.instance.HomeMenuNavigationInput(0);
            //Debug.Log("Loading the menu scene");
        }
        else
        {
            if (GameStep == 0)
            {
                //change the text of buttons
                LeftButtonText.text = "Hauptmenü";
                RightButtonText.text = "Weiter";

            }
            else if (GameStep == ListofGameSteps.Count - 1)
            {
                //change the text of buttons
                LeftButtonText.text = "Zurück";
                RightButtonText.text = "Hauptmenü";
            }
            else
            {
                //change the text of buttons
                LeftButtonText.text = "Zurück";
                RightButtonText.text = "Weiter";
            }

            //load game step
            for (int i = 0; i < ListofGameSteps.Count; i++)
            {
                if (i == GameStep)
                {
                    //Debug.Log("step" + i.ToString() + "\n");
                    ListofGameSteps[i].SetActive(true);
                }
                else
                {
                    ListofGameSteps[i].SetActive(false);
                }

            }
        }

    }
}



/// <summary>
/// Partial class especially for controling the button navigation of Fussbelastungsspiel
/// </summary>
public partial class StepbuttonsNavigation : MainapplicationElement
{
    public int ButtonNavigation_Fussbelastungsspiel_Event_Fun(string ButtonInput, int PresentStep)
    {
        int NewStep = 0;

        if (PresentStep == 0)
        {
            if (ButtonInput == "Tutorial")
            {
                //NewStep = 1;
                NewStep = 3;//change the tutorials starts from third steps on 12.04.2017
            }
            else if (ButtonInput == "Game")
            {
                NewStep = 20;
            }
            else if (ButtonInput == "Result")
            {
                NewStep = 30;
            }
            else
            {
                //Debug.Log("Wrong button input in the start panel.");
            }
        }
        else if (PresentStep == 3)//change the tutorials starts from third steps on 12.04.2017
        {
            if (ButtonInput == "Back")
            {
                NewStep = 0;
            }
            else if (ButtonInput == "Next")
            {
                NewStep = PresentStep + 1;
            }
            else
            {
                //Debug.Log("Wrong button input in the tutorial panel.");
            }
        }
        else if (PresentStep > 3 && PresentStep < 11)//change the tutorials starts from third steps on 12.04.2017
        {
            if (ButtonInput == "Back")
            {
                NewStep = PresentStep - 1;
            }
            else if (ButtonInput == "Next")
            {
                NewStep = PresentStep + 1;
            }
            else
            {
                //Debug.Log("Wrong button input in the tutorial panel.");
            }
        }
        else if (PresentStep == 11)
        {
            if (ButtonInput == "Back")
            {
                NewStep = PresentStep - 1;
            }
            else if (ButtonInput == "Next")
            {
                NewStep = 20;
            }
            else if (ButtonInput == "Game")
            {
                NewStep = 20;
            }
            else
            {
                //Debug.Log("Wrong button input in the tutorial panel.");
            }
        }
        else if (PresentStep == 20)
        {
            if (ButtonInput == "Back")
            {
                NewStep = 0;
            }
            else if (ButtonInput == "Next")
            {
                NewStep = 0;
            }
            else
            {
                //Debug.Log("Wrong button input in the game panel.");
            }
        }
        else if (PresentStep == 30)
        {
            if (ButtonInput == "Back")
            {
                NewStep = 0;
            }
            else if (ButtonInput == "Next")
            {
                NewStep = 0;
            }
            else
            {
                //Debug.Log("Wrong button input in the result panel.");
            }
        }

        return NewStep;
    }

}