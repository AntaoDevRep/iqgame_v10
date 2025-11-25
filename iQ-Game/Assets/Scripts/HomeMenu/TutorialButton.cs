using UnityEngine;

public class TutorialButton : MonoBehaviour
{

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void tutorialBtnEventer()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.TUTORIAL_SCENE);

    }
}
