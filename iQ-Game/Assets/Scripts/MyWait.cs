using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MyWait : MonoBehaviour
{


    public static void StartToWait(GameObject gameObjcet,  int seconds)
    {
       
        wait(3);

    }

    private static IEnumerator wait(int seconds)
    {
        yield return new WaitForSeconds(seconds);

    }
}

public interface MyWaitCallback
{
    void OnWaitFinished();
}
