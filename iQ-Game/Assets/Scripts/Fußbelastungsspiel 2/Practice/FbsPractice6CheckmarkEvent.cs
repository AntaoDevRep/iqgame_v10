using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FbsPractice6CheckmarkEvent : MonoBehaviour
{
    public FbsPracticeStep6Controller fbsPracticeStep6;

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
        fbsPracticeStep6.OnCheckmarkDisappeared();
    }
}
