using System;
using UnityEngine;

public class PluginHelper : MonoBehaviour
{

    public string className = "com.Kenp.MyPlugin.MyPluginClass";
    //public Text callbackText = null;
    //public Text resultText = null;
    private AndroidJavaObject pluginObject = null;
    int s = 0;
    float time = 0.0f;
    // Use this for initialization
    void Start()
    {
        initHelper();
    }

    // Update is called once per frame
    void Update()
    {
        //if (time < 4.0f)
        //{
        //    time += Time.deltaTime;
        //}
        //else
        //{
        //    pluginObject.Call("SayHello");
        //    //Debug.Log("insole 1 mac " + pluginObject.Call<string>("getPairedInsoleMacAddress", 0).ToString());
        //    //Debug.Log("insole 2 mac " + pluginObject.Call<string>("getPairedInsoleMacAddress", 1).ToString());
        //    //Debug.Log("insole 1 id  " + pluginObject.Call<string>("getPairedInsoleID", 0).ToString());
        //    //Debug.Log("insole 2 id  " + pluginObject.Call<string>("getPairedInsoleID", 1).ToString());


        //    time = 0.0f;
        //}

    }


    private void initHelper()
    {
        try
        {
            if (pluginObject == null)
            {
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
                //Debug.Log("pluginObject is null, and try to get the instance again...");
            }

            pluginObject.Call("SayHello");
            ////Debug.Log(pluginObject.Call<int>("CalculateAdd", s++, s++));
        }
        catch (Exception ex)
        {
            //Debug.LogError("ERROR: NO ANDROID PLUGIN! " + ex);
        }
    }

    /** insole = 0 : the frist one
     insole = 1, the second one **/
    public string getPairedInsoleInfo(int insole)
    {
        string mac = "";

        try
        {
            if (pluginObject == null)
            {
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
                //Debug.Log("pluginObject is null, and try to get the instance again...");
            }

            mac = pluginObject.Call<string>("getPairedInsoleMacAddress", insole).ToString();
        }
        catch (Exception ex)
        {
            //Debug.LogError("ERROR: NO PAIRED INSOLE INFO! " + ex);
        }
        return mac;
    }

    /** insole = 0 : the frist one
 insole = 1, the second one **/
    public string getPairedInsoleIds(int insole)
    {
        string mac = "";

        try
        {
            if (pluginObject == null)
            {
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
                //Debug.Log("pluginObject is null, and try to get the instance again...");
            }

            mac = pluginObject.Call<string>("getPairedInsoleID", insole).ToString();
        }
        catch (Exception ex)
        {
            //Debug.LogError("ERROR: NO PAIRED INSOLE ID! " + ex);
        }
        return mac;
    }


}
