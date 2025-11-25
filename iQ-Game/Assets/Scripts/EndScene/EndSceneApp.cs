using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndSceneApp : MainapplicationElement
{
    public EndSceneController controller;
    public EndSceneViewPresenter viewPresenter;
    public EndSceneModel model;
    public WebRequestManager webRequestManager;
    public EndSceneEventer eventer;

    // Start is called before the first frame update
    void Start()
    {
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        this.webRequestManager = GameObject.FindObjectOfType<WebRequestManager>();
        if ( this.webRequestManager != null)
        {
            this.webRequestManager.SetWebRequestCallback(this.controller);
        }
        else
        {
            Debug.LogError("WebRequestManager is null in EndSceneApp!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

// Base class for all elements in this application.
public class EndSceneElement : MainapplicationElement
{
    // Gives access to the application and all instances.
    public EndSceneApp EndSceneApp;
}
