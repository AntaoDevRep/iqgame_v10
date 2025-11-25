//using UnityEngine;
//using UnityEngine.UI;
//using System.Collections;

//public class FBS_InputSimulater : FBS_MainAppElement
//{

//    public GameObject SimulationInputPanel;
//    public Toggle InputSimulationPanel_EnableToggle;
//    public Slider LFValue_InputSlider;
//    public Slider LBValue_InputSlider;
//    public Slider RFValue_InputSlider;
//    public Slider RBValue_InputSlider;

//    private bool InputSimulationPanel = false;


//    // Use this for initialization
//    void Start()
//    {
//        InputSimulationPanel_Init();
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (InputSimulationPanel == true)
//        {
//            FBS_MainApp.FBS_model.FootAreas_InputData.Simulation_Update(LFValue_InputSlider.value, LBValue_InputSlider.value, RFValue_InputSlider.value, RBValue_InputSlider.value);

//        }
//        else
//        {
//            //disable the simulation input
//            //SimulationInputPanel.SetActive(false);
//        }

//    }


//    public void InputSimulationPanel_Init()
//    {
//        InputSimulationPanel_EnableToggle.isOn = false;
//        InputSimulationPanel = false;
//        LFValue_InputSlider.minValue = FBS_MainApp.FBS_model.Pressurebar_Min_Value;
//        LFValue_InputSlider.maxValue = FBS_MainApp.FBS_model.Pressurebar_Max_Value;
//        LBValue_InputSlider.minValue = FBS_MainApp.FBS_model.Pressurebar_Min_Value;
//        LBValue_InputSlider.maxValue = FBS_MainApp.FBS_model.Pressurebar_Max_Value;
//        RFValue_InputSlider.minValue = FBS_MainApp.FBS_model.Pressurebar_Min_Value;
//        RFValue_InputSlider.maxValue = FBS_MainApp.FBS_model.Pressurebar_Max_Value;
//        RBValue_InputSlider.minValue = FBS_MainApp.FBS_model.Pressurebar_Min_Value;
//        RBValue_InputSlider.maxValue = FBS_MainApp.FBS_model.Pressurebar_Max_Value;

//    }

//    public void InputSimulationPanel_EnableToggle_Eventfun()
//    {
//        InputSimulationPanel = InputSimulationPanel_EnableToggle.isOn;
//        SimulationInputPanel.SetActive(InputSimulationPanel);

//    }
//}
