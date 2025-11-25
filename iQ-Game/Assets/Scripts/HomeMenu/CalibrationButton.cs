using UnityEngine;

public class CalibrationButton : MonoBehaviour
{

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void calibrationBtnEventer()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.CALIBRATION_SCENE);

    }
}
