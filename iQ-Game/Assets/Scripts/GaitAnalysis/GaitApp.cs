using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GaitApp : MainapplicationElement
{
    public GaitController Controller;
    public GaitEventer Eveneter;
    public GaitView View;
    public GaitModel Model;
    public MyDialogManager Dialog;

    // Start is called before the first frame update
    void Start()
    {
        //add the instance directly to the Gameobject to avoid the conflicts caused by orders of "Start()" functions
        //this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        //this.Controller = GameObject.FindObjectOfType<GaitController>();
        //this.Eveneter = GameObject.FindObjectOfType<GaitEventer>();
        //this.View = GameObject.FindObjectOfType<GaitView>();
        //this.Model = GameObject.FindObjectOfType<GaitModel>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

// Base class for all elements in this application.
public class GaitAppElement : MainapplicationElement
{
    // Gives access to the application and all instances.
    public GaitApp GaitMainApp;
}
