using UnityEngine;
using UnityEngine.UI;


public class InputSimulation : MainapplicationElement
{
    public GameObject SimulationInputPanel;
    public Toggle InputSimulationPanel_EnableToggle;
    public Slider LFValue_InputSlider;
    public Slider LBValue_InputSlider;
    public Slider RFValue_InputSlider;
    public Slider RBValue_InputSlider;

    private bool InputSimulationPanel = false;


    // Use this for initialization
    void Start()
    {
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();


        InputSimulationPanel_EnableToggle.isOn = false;
        InputSimulationPanel = false;
        LFValue_InputSlider.minValue = 0.0f;
        LFValue_InputSlider.maxValue = 800000.0f;
        LBValue_InputSlider.minValue = 0.0f;
        LBValue_InputSlider.maxValue = 800000.0f;
        RFValue_InputSlider.minValue = 0.0f;
        RFValue_InputSlider.maxValue = 800000.0f;
        RBValue_InputSlider.minValue = 0.0f;
        RBValue_InputSlider.maxValue = 800000.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (InputSimulationPanel == true)
        {
            //SimulationInputPanel.SetActive(true);
            //enable the simulation Input of sole data
            InputSimulation_Manager();
        }
        else
        {
            //disable the simulation input
            //SimulationInputPanel.SetActive(false);
        }

    }


    private void InputSimulation_Manager()
    {
        MainApp.My_Data_Receiver.Sole1DataSaver.SoledataSimulation(LFValue_InputSlider.value, LBValue_InputSlider.value, RFValue_InputSlider.value, RBValue_InputSlider.value);
    }

    public void InputSimulationPanel_EnableToggle_Eventfun()
    {
        InputSimulationPanel = InputSimulationPanel_EnableToggle.isOn;
        SimulationInputPanel.SetActive(InputSimulationPanel);

    }
}
