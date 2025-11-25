using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InsoleControlEventer : Insole_Control_Element
{
    
    /// <summary>
    /// Event function of the button "Weiter", which gets the selected insole toggle 
    /// and call the navigation function to the related connection manager in the Controller
    /// </summary>
    public void OnNextStepButtonClicked()
    {
        string selectedInsoleName = MyInsoleControlApp.Controller.InsoleSelector.currentSelection.name;
        if (selectedInsoleName.Contains("IEE"))
        {
            MyInsoleControlApp.Controller.ConnectToInsole(PressuresInput.IEE_INSOLE);
        }
        else if(selectedInsoleName.Contains("Thorsis Insole1"))
        {
            MyInsoleControlApp.Controller.ConnectToInsole(PressuresInput.THORSIS_INSOLE1);
        }
        else if (selectedInsoleName.Contains("Thorsis Insole2"))
        {
            MyInsoleControlApp.Controller.ConnectToInsole(PressuresInput.THORSIS_INSOLE2);
        }

        MainApp.MyMenuManager.ZoomPanel.SetActive(false);
    }

    /// <summary>
    /// Event function of the BackToSoleSelectionButton
    /// </summary>
    public void OnBackToSoleSelectionButtonClicked()
    {
        MyInsoleControlApp.Controller.StopConnectionsAndEnableSoleSelection();
    }
}
