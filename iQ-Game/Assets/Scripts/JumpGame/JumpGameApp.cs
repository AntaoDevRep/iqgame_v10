using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpGameApp : MainapplicationElement
{
    public JumpGameController Controller;
    public JumpGameModel Model;
    public JumpGameView View;
    public JumpPlayerController PlayerController;
    public JumpGameEventer jumpGameEventer;
    public PressureBarController PressureBarController;
    public JumpGamePressureDeviIndicator PressureDeviIndicator;
    public JumpGamePracticeController PracticeController;
    public LifeBoatController BoatController;
    // Use this for initialization
    void Start () {
        //Debug.Log("JumpGameApp Start");
        //this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        //this.Controller = GameObject.FindObjectOfType<JumpGameController>();
        //this.Model = GameObject.FindObjectOfType<JumpGameModel>();
        //this.View = GameObject.FindObjectOfType<JumpGameView>();
        //this.PlayerController = GameObject.FindObjectOfType<JumpPlayerController>();
        //this.PressureBarController = GameObject.FindObjectOfType<PressureBarController>();
    }

    // Update is called once per frame
    void Update () {
		
	}
}

// Base class for all elements in this application.
public class JumpAppElement : MainapplicationElement
{
    // Gives access to the application and all instances.
    public JumpGameApp JumpApp;
}