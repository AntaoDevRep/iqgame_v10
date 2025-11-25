using System;
using UnityEngine;
using UnityEngine.UI;


public class PluginTester : MonoBehaviour
{
    public Text testText;
    public string className = "com.Kenp.MyPlugin.MyPluginClass";
    //public Text callbackText = null;
    //public Text resultText = null;
    private AndroidJavaObject pluginObject = null;
    int s = 0;
    // Use this for initialization
    void Start()
    {
        try
        {
            pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
        }
        catch (Exception ex)
        {
            //Debug.LogError(ex);
        }


    }

    // Update is called once per frame
    void Update()
    {

        try
        {
            if (pluginObject == null)
            {
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            }
            else
            {
                //Debug.Log("pluginObject is null");
            }

            pluginObject.CallStatic("SayHello");
            testText.text = (pluginObject.CallStatic<int>("CalculateAdd", s++, s++)).ToString();

        }
        catch (Exception ex)
        {
            //Debug.LogError(ex);
        }
    }
}
