using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SolePluginTestApp : MainapplicationElement
{
    public SolePluginTestController Controller;
    public SolePluginTestView View;
    // Start is called before the first frame update
    void Start()
    {
        // recheck the instance of the PressuresManager
        if (!MainApp.PressuresManagerInitialized())
        {
            return;
        }
        //// recheck the instance of the PressuresManager
        //if (MainApp.MyPressuresManager == null)
        //{
        //    MainApp.MyPressuresManager = GameObject.Find("Donotdestroy").GetComponentInChildren<PressuresManager>();
        //    if (MainApp.MyPressuresManager == null)
        //    {
        //        Debug.LogError(" SoleDataController could not be found in Donotdestroy");
        //    }
        //}
        MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false, null, View, null, SoleDataEventMode.SINGLE);
   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}


// Base class for all elements in this application.
public class SolePluginElement : MainapplicationElement
{
    // Gives access to the application and all instances.
    public SolePluginTestApp PluginApp;
}