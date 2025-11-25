using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FbsPractice7CheckmarkEvent : MonoBehaviour
{
    public FbsPracticeStep7Controller practiceStep7Controller;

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
        practiceStep7Controller.OnCheckmarkDisappeared();
    }
}
