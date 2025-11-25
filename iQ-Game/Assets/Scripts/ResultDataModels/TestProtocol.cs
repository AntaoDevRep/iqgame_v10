using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class TestProtocol : IJsonInterface
{
    //public string testId { get; set; } This defination could not use JsonUtility.ToJson(this)

    public string testId;
    public string tester;
    public string playerId;
    public string testTime;
    public string testDeviceId;
    public string firstSoleId;
    public string secondSoleId;
    public string firstSoleMac;
    public string secondSoleMac;
    public string gameVersion;
    public string tutorial;
    public string standardCalibration;
    public string gender;
    public string age;
    public string weight;
    public string height;
    public string shoesize;
    public string dataPath;

    public TestProtocol(string testId, string testerName, string playerId, string device, string testTime, string firstSoleId, string secondSoleId, string firstSoleMac, string secondSoleMac, string gameVersion, string tutorial, string standardCalibration, string gender, string age, string weight, string height, string shoesize, string dataPath)
    {
        this.testId = testId ?? throw new ArgumentNullException(nameof(testId));
        this.tester = testerName ?? throw new ArgumentNullException(nameof(testerName));
        this.playerId = playerId ?? throw new ArgumentNullException(nameof(playerId));
        this.testDeviceId = device ?? throw new ArgumentNullException(nameof(device));
        this.testTime = testTime ?? throw new ArgumentNullException(nameof(testTime));
        this.firstSoleId = firstSoleId ?? throw new ArgumentNullException(nameof(firstSoleId));
        this.secondSoleId = secondSoleId ?? throw new ArgumentNullException(nameof(secondSoleId));
        this.firstSoleMac = firstSoleMac ?? throw new ArgumentNullException(nameof(firstSoleMac));
        this.secondSoleMac = secondSoleMac ?? throw new ArgumentNullException(nameof(secondSoleMac));
        this.gameVersion = gameVersion ?? throw new ArgumentNullException(nameof(gameVersion));
        this.tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
        this.standardCalibration = standardCalibration ?? throw new ArgumentNullException(nameof(standardCalibration));
        this.gender = gender ?? throw new ArgumentNullException(nameof(gender));
        this.age = age ?? throw new ArgumentNullException(nameof(age));
        this.weight = weight ?? throw new ArgumentNullException(nameof(weight));
        this.height = height ?? throw new ArgumentNullException(nameof(height));
        this.shoesize = shoesize ?? throw new ArgumentNullException(nameof(shoesize));
        this.dataPath = dataPath ?? throw new ArgumentNullException(nameof(dataPath));
    }

    public string ToJsonString()
    {
        return JsonUtility.ToJson(this);
    }
}
