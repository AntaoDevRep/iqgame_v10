
using UnityEngine;

public class HomemenuApplication : MainapplicationElement
{
    public HomeMenuController Controller;
    public HomemenuModel Model;
    public HomemenuView View;
    public HomeMenuViewPresenter ViewPresenter;
    public HomemenuEventer Eventer;
    public MyDialogManager Dialog;
    public WebRequestManager WebRequestManager;


    // Use this for initialization
    void Start()
    {

    }
}

public class HomemenuApplicationElement : MainapplicationElement
{
    // Gives access to the main application and all instances.
    public HomemenuApplication HomemenuApp;
}