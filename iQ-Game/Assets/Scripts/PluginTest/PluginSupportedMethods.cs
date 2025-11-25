using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PluginSupportedMethods : MonoBehaviour
{
    public string className = "com.Kenp.MyPlugin.MyPluginClass";
    private AndroidJavaObject pluginObject = null;


    // Start is called before the first frame update
    void Start()
    {
        try
        {
            pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void supportedMethods()
    {
        try
        {
            if (pluginObject == null)
            {
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            }
            if (pluginObject == null)
            {
                Debug.LogError("pluginObject is null");
                return;
            }
        }
        catch (Exception e)
        {
            Debug.LogError("pluginObject is null");
            return;
        }

        /**
         * Method: public void SayHello()
         * It will transfer a string "Hello Unity!" by calling the function "PluginCallBack" below
         */
        pluginObject.Call("SayHello");

        /**
         * Method: public int CalculateAdd(int one, int another)
         * It will display the sum of two values in a dialog
         */
        pluginObject.Call<int>("CalculateAdd", 4, 5);

        /** 
         * Method: public void ShowToast(String message, int length)
         * It toasts the provided message with two displaying duration ( the third argu. ->  1: LONG or 0: SHORT)
         */
        pluginObject.Call("ShowToast", "This a test message from Unity...", 1);

        /**
         * Method: public void PushCustomizedDialog(String title, String message, final String positiveBtn, String negativeBtn, boolean cancelable, final String dialogCallback)
         * It shows a dialog with the provided title, message, positive/negative buttons, and calls the function "customizedDialogCallback" when the positive or negative button is clicked...
         */
        pluginObject.Call("PushCustomizedDialog", "This is a test title", "This a test message from Unity...", "positive text", "negative text", false, "customizedDialogCallback");

    }

    /**
     * A callback function of the plugin supported method: SayHello()
     * It receives a string from the plugin
     */
    public void PluginCallBack(string text)
    {
        Debug.Log(" A string is transfered from plugin -> " + text );
    }

    /**
     * A callback function of the plugin supported method: PushCustomizedDialog
     * It receives a string "positive" if the positive button is clicked by the user,
     * Otherwise, a string "negative"...
     */
    public void customizedDialogCallback(string clickedButton)
    {
        Debug.Log(clickedButton + " was clicked by the user! " );
    }
}
