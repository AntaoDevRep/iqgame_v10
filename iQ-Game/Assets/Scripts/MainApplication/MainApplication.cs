using UnityEngine;
using UnityEngine.SceneManagement;

public class MainApplication : MonoBehaviour, IMyDialogCallback
{
    public const string Anonym = "Anonym"; //const value for the Anonym user
    public CommandScoreManager Command_Score_Manager;
    public MyReceiver My_Data_Receiver;
    public StepbuttonsNavigation Button_Navigation;
    public PluginHelper MyPluginHelper;
    public MyDialogManager MyDialogManager;
    public MenuManager MyMenuManager;
    public PressuresManager MyPressuresManager;

    public int LastSceneIndex;


    //public Dontdestroy DonotdestoryManager;

    void Awake()
    {
        if (MyDialogManager == null)
        {
            MyDialogManager = GameObject.Find("DialogManager").GetComponent<MyDialogManager>();
        }

        if (MyMenuManager == null)
        {
            MyMenuManager = GameObject.Find("MenuManager").GetComponent<MenuManager>();
        }

        PressuresManagerInitialized();
    }

    void Start()
    {
        // Set the seperator by exporting data to local file to ensure float/demicial values are saved with "." but not ","
        System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
        customCulture.NumberFormat.NumberDecimalSeparator = ".";
        System.Threading.Thread.CurrentThread.CurrentCulture = customCulture;
    }

    void Update()
    {
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {

    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        if (dialogId == DialogRes.LEAVE_APP_DIALOG)
        {
            if (My_Data_Receiver != null)
            {
                My_Data_Receiver.StopReceiver();
            }

            Application.Quit();
        }
    }

    public bool PressuresManagerInitialized()
    {
        if (MyPressuresManager == null)
        {
            MyPressuresManager = GameObject.Find("Donotdestroy").GetComponentInChildren<PressuresManager>();
            if (MyPressuresManager == null)
            {
                Debug.LogError(" SoleDataController could not be found in Donotdestroy");
                return false;
            }

        }
        return true;
    }
}


public class MainapplicationElement : MonoBehaviour
{
    // Gives access to the main application and all instances.
    public MainApplication MainApp;
}
