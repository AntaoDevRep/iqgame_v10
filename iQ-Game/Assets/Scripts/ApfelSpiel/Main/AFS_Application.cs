using UnityEngine;

public class AFS_Application : MainapplicationElement
{
    public AFS_Model Afs_model;
    public AFS_View Afs_view;
    public AFS_ViewPresenter Afs_viewpresenter;
    public AFS_Controller Afs_controller;
    public AFS_Eventer Afs_eventer;
    public CarMoving Afs_CarController;

    // Use this for initialization
    void Start()
    {
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();

    }

    // Update is called once per frame
    void Update()
    {

    }
}



// Base class for all elements in this application.
public class AFS_Element : MainapplicationElement
{
    // Gives access to the application and all instances.
    public AFS_Application AFS_App;
}