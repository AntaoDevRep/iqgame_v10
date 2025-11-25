using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class JsonIO : MonoBehaviour
{
    public static bool save(string _path, string _data)
    {
#if UNITY_WEBPLAYER
        return false;
#else
        try
        {
            if (_path == null || _path == "")
            {
                //Debug.LogError("Empty _path string.");
                return false;
            }
            if (_data == null)
            {
                //Debug.LogError("The given data is null.");
                return false;
            }

            string str1 = Directory.GetParent(_path).FullName;
            if (!Directory.Exists(str1))
            {
                Debug.Log("Folder " + str1 + " doesn't exist..., create a new folder");
                Directory.CreateDirectory(str1);
            }
            else
            {
                Debug.Log("Folder " + str1 + " exists...");
            }
            //File.WriteAllText(_path, _data, Encoding.UTF8);

            if (!File.Exists(_path))
            {
                Debug.Log("File " + _path + " doesn't exist..., create a new file");
                FileStream filestream = new FileStream(_path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.Write(_data);
                    //Stream_writer.WriteLine(_data); //WriteLine always add a blank line to the file end...!!!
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
                Debug.Log("File " + _path + " exists...");
                FileStream filestream = new FileStream(_path, FileMode.Append, FileAccess.Write, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.Write(_data);
                    //Stream_writer.WriteLine(_data);//WriteLine always add a blank line to the file end...!!!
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

    public static bool saveNotAppend(string _path, string _data)
    {
#if UNITY_WEBPLAYER
        return false;
#else
        try
        {
            if (_path == null || _path == "")
            {
                //Debug.LogError("Empty _path string.");
                return false;
            }
            if (_data == null)
            {
                //Debug.LogError("The given data is null.");
                return false;
            }

            string str1 = Directory.GetParent(_path).FullName;
            if (!Directory.Exists(str1))
            {
                Debug.Log("Folder " + str1 + " doesn't exist..., create a new folder");
                Directory.CreateDirectory(str1);
            }
            else
            {
                Debug.Log("Folder " + str1 + " exists...");
            }
            //File.WriteAllText(_path, _data, Encoding.UTF8);

            if (!File.Exists(_path))
            {
                Debug.Log("File " + _path + " doesn't exist..., create a new file");
                FileStream filestream = new FileStream(_path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.Write(_data);
                    //Stream_writer.WriteLine(_data); //WriteLine always add a blank line to the file end...!!!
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
                Debug.Log("File " + _path + " exists...");
                FileStream filestream = new FileStream(_path, FileMode.Open, FileAccess.Write, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.Write(_data);
                    //Stream_writer.WriteLine(_data);//WriteLine always add a blank line to the file end...!!!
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

    public static string read(string _path)
    {
#if UNITY_WEBPLAYER
        return false;
#else
        string data = "";
        try
        {
            if (_path == null || _path == "")
            {
                Debug.LogError("Empty _path string.");
                return data;
            }

            string str1 = Directory.GetParent(_path).FullName;
            if (!Directory.Exists(str1))
            {
                Debug.Log("Folder " + str1 + " doesn't exist..., return empty string");
            }
            else
            {
                Debug.Log("File " + _path + " exists...");
                FileStream filestream = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.None);
                StreamReader streamReader = new StreamReader(filestream, Encoding.UTF8);
                if (streamReader != null)
                {
                    data = streamReader.ReadToEnd();
                    streamReader.Close();
                    filestream.Close();
                    Debug.Log("The data is successfully loaded from :" + _path);
                }
                else
                {
                    Debug.LogError("Could not create a stream reader for reading.");
                }

                //data = File.ReadAllText(_path);
            }
            return data;
        }
        catch (System.IO.FileNotFoundException fe)
        {
            Debug.LogError(fe);
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
            return data;
        }
#endif
    }

}
