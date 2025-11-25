public class LoadingPanelController : HomemenuApplicationElement
{

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public bool LoadingPanelFinishEvent()
    {
        HomemenuApp.View.EnablePanel(HomemenuView.LOGIN_IN_PANEL);
        return true;
    }
}
