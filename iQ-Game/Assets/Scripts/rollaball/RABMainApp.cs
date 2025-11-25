using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RABMainApp : MainapplicationElement {
    public RABModel RabModel;
    public RABView RabView;
    public RABController RabController;
    public RABEventer RabEventer;
    public BallPlayerController PlayerController;

    void Awake()
    {
        RabModel = GameObject.Find("RAB_Application").GetComponentInChildren<RABModel>();
        RabView = GameObject.Find("RAB_Application").GetComponentInChildren<RABView>();
        RabController = GameObject.Find("RAB_Application").GetComponentInChildren<RABController>();
        RabEventer = GameObject.Find("RAB_Application").GetComponentInChildren<RABEventer>();
        PlayerController = GameObject.Find("player").GetComponentInChildren<BallPlayerController>();
    }
}

public class RABMainAppElement: MainapplicationElement
{
    public RABMainApp RabMainApp;
}
