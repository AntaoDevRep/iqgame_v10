using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpGameEventer : JumpAppElement
{
    // Start is called before the first frame update
    void Start()
    {
        // find instances
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        this.JumpApp = GameObject.FindObjectOfType<JumpGameApp>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnNextSceneButtonClicked()
    {
        //this.JumpApp.Model.SaveScoreData();
    }


    public void OnDebugStatusToggleClicked()
    {
        this.JumpApp.View.ChangeDebugWindow();
    }
}
