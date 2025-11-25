using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class SoleDataIOHandler
{
    private string DEFAULT_PATH = Application.persistentDataPath;

    /// <summary>
    /// save the sensor data of one sole to the local storage...
    /// </summary>
    /// <param name="_path"></param>
    /// <param name="ieeSoleData"></param>
    /// <returns></returns>
    public static bool SaveSingleSoleData(string _path, Sole.IeeSoleData ieeSoleData)
    {
#if UNITY_WEBPLAYER
        return false;
#else
        try
        {
            if (_path == null || _path == "")
            {
                Debug.LogError("Empty _path string by saving single sole data ...");
                return false;
            }
            if (ieeSoleData == null)
            {
                Debug.LogError("The given data is null by saving single sole data ...");
                return false;
            }

            string str1 = Directory.GetParent(_path).FullName;
            if ( !Directory.Exists(str1))
            {
                Debug.Log("the given path " + str1 + " doesn't exist..., create a new folder");
                Directory.CreateDirectory(str1);
            }
            else
            {
                Debug.Log("the given path " + str1 + " exists...");
            }

            if (!File.Exists(_path))
            {
                // add a headline to the table
                System.Text.StringBuilder dataString = new StringBuilder();
                int index = 0;
                for (index = 0; index < ieeSoleData.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = ieeSoleData.GetType().GetProperties()[index];
                    dataString.Append(info.Name);
                    index++;
                    if (index < ieeSoleData.GetType().GetProperties().Length)
                    {
                        dataString.Append(",");
                    }
                    else if (index == ieeSoleData.GetType().GetProperties().Length)
                    {
                        dataString.AppendLine();
                    }
                }

                //save the value
                for (index = 0; index < ieeSoleData.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = ieeSoleData.GetType().GetProperties()[index];
                    object value = info.GetValue(ieeSoleData, null);
                    dataString.Append(value);
                    index++;
                    if (index < ieeSoleData.GetType().GetProperties().Length)
                    {
                        dataString.Append(",");
                    }
                    //else
                    //{
                    //    dataString.AppendLine();
                    //}
                }

                Debug.Log("File " + _path + " doesn't exist..., create a new file");
                FileStream filestream = new FileStream(_path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.WriteLine(dataString);
                    Stream_writer.Close();
                    filestream.Close();
                    Debug.Log("The given data is successfully saved to :" + _path);
                    return true;
                }
                else
                {
                    Debug.LogError("Could not create a stream writer for saving.");
                    return false;
                }
            }
            else
            {
                // add directly the add to the end
                System.Text.StringBuilder dataString = new StringBuilder();
                int index = 0;
                for (index = 0; index < ieeSoleData.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = ieeSoleData.GetType().GetProperties()[index];
                    object value = info.GetValue(ieeSoleData, null);
                    dataString.Append(value);
                    index++;
                    if (index < ieeSoleData.GetType().GetProperties().Length)
                    {
                        dataString.Append(",");
                    }
                    //else
                    //{
                    //    dataString.AppendLine();
                    //}
                }

                Debug.Log("File " + _path + " exists...");
                FileStream filestream = new FileStream(_path, FileMode.Append, FileAccess.Write, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.WriteLine(dataString);
                    Stream_writer.Close();
                    filestream.Close();
                    Debug.Log("The given data is successfully saved to :" + _path);
                    return true;
                }
                else
                {
                    Debug.LogError("Could not create a stream writer for saving.");
                    return false;
                }
            }
        }
        catch (System.Exception e)
        {
            //Debug.LogError(e);
            return false;
        }
#endif
    }


}
