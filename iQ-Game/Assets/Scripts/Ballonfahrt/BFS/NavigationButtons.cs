using UnityEngine;
using UnityEngine.UI;

public class NavigationButtons : MonoBehaviour
{

    public Button nextButton;
    public Button backButton;
    public Vector3 nextButtonInitPos;
    public Vector3 backButtonInitPos;
    public Vector3 nextButtonEndPos;


    // Use this for initialization
    void Start()
    {
        nextButtonInitPos = nextButton.transform.localPosition;
        backButtonInitPos = backButton.transform.localPosition;
        nextButtonEndPos = new Vector3(500.0f, -280.0f, 0.0f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void inTutorialButtons()
    {
        enableNextButton();
        enableBackButton();
        initNextButtonPosition();
    }

    public void inGameButtons()
    {
        disableBackButton();
        disableNextButton();
    }

    public void inGameEndButtons()
    {
        disableNextButton();
        //enableNextButton();
        disableBackButton();
        changeNextButtonPosition();
    }

    public void changeNextButtonPosition()
    {
        nextButton.transform.localPosition = nextButtonEndPos;
    }

    public void initNextButtonPosition()
    {
        nextButton.transform.localPosition = nextButtonInitPos;
    }

    public void disableBackButton()
    {
        backButton.enabled = false;
        backButton.gameObject.SetActive(false);
    }

    public void enableBackButton()
    {
        backButton.enabled = true;
        backButton.gameObject.SetActive(true);
    }

    public void disableNextButton()
    {
        nextButton.enabled = false;
        nextButton.gameObject.SetActive(false);
    }

    public void enableNextButton()
    {
        nextButton.enabled = true;
        nextButton.gameObject.SetActive(true);
    }
}
