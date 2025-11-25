using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FbsCheckmark : FbsElement
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCheckmarkDisappeared()
    {
        FBS_2_MainApp.FBS_2_model.UpdateDifficultyLevel(FBS_2_MainApp.FBS_2_controller.TaskOrderProvider.Orders[FBS_2_MainApp.FBS_2_controller.NextTaskNum - 1].WasSucceed());
        FBS_2_MainApp.FBS_2_controller.OnTaskStarted();
    }
}
