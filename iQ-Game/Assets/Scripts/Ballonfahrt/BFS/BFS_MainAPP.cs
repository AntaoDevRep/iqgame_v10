// Base class for all elements in this application.

public class BFS_Element : MainapplicationElement
{
    // Gives access to the application and all instances.
    // public BFS_MainAPP BFS_MainApp { get { return GameObject.FindObjectOfType<BFS_MainAPP>(); } }
    public BFS_MainAPP BfsApp;
}

// 10 Farbspiel Entry Point.
public class BFS_MainAPP : MainapplicationElement
{
    // Reference to the root instances of the MVC.
    public BFS_Controller Controller;
    public BFS_Eventer Eventer;
    public BFS_Model Model;
    public BFS_View View;
    public ControlFootManager ControlFootView;

    public BFS_SettingHandler BFS_settinghandler;
    public BFS_CameraController BFS_cameracontroller;
    public BFS_PlayerController PlayerController;


}