using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ThreadTester : MonoBehaviour
{

    Thread testThread;

    // Start is called before the first frame update
    void Start()
    {
        StartNewThread();
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    private void StartNewThread()
    {
        testThread = new Thread(SubThread);
        testThread.Start();
    }

    private void SubThread()
    {
        for(int i = 0; i < 1000; i++)
        {
            Debug.Log(i);
            Thread.Sleep(1000);
            if (i > 10)
            {
                testThread.Abort();
            }
        }
    }

    private void OnDestroy()
    {
        if (testThread != null)
        {
            testThread.Abort();
        }
    }
}
