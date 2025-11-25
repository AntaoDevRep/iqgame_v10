using UnityEngine;

public class FBS_2_MainApp : MainapplicationElement
{
    public FBS_2_Model FBS_2_model;
    public FBS_2_View FBS_2_view;
    public FBS_2_Controller FBS_2_controller;
    public FBS_2_Eventer FBS_2_eventer;

    void Awake()
    {
        FBS_2_model = GameObject.Find("MainApp").GetComponentInChildren<FBS_2_Model>();
        FBS_2_view = GameObject.Find("MainApp").GetComponentInChildren<FBS_2_View>();
        FBS_2_controller = GameObject.Find("MainApp").GetComponentInChildren<FBS_2_Controller>();
        FBS_2_eventer = GameObject.Find("MainApp").GetComponentInChildren<FBS_2_Eventer>();
    }

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
public class FbsElement : MainapplicationElement
{
    // Gives access to the main application and all instances.
    public FBS_2_MainApp FBS_2_MainApp;




}