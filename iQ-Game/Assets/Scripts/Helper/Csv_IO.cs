using System.IO;
using System.Text;
using UnityEngine;

public static class Csv_IO
{
    static public bool Exists(string _path)
    {
        try
        {
            if (_path == null || _path == "")
            {
                return false;
            }
            string str1 = Directory.GetParent(_path).FullName;
            if (Directory.Exists(str1))
            {
                return File.Exists(_path);
            }
            else
            {
                return false;
            }
        }
        catch (System.Exception e)
        {
            //Debug.LogError(e);
            return false;
        }
    }


    /// <summary>
    /// The following method is to save the specified _data add the specified _path
    /// </summary>
    /// <typeparam name="T">The type of the _data to be saved.</typeparam>
    /// <param name="_path">The path where to save the data.</param>
    /// <param name="_data">The _data to be saved.</param>
    /// <returns>True if saved succesfully, false otherwise.</returns>

    static public bool Save<T>(string _path, T _data) where T : class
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

            if (!File.Exists(_path))
            {
                Debug.Log("File " + _path + " doesn't exist..., create a new file");
                FileStream filestream = new FileStream(_path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.WriteLine(_data);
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
                    Stream_writer.WriteLine(_data);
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

    static public string Read(string _path)
    {
#if UNITY_WEBPLAYER
        return false;
#else
        try
        {
            string data = "";

            if (_path == null || _path == "")
            {
                Debug.LogError("Empty _path string.");
                return data;
            }

            string str1 = Directory.GetParent(_path).FullName;
            if (!Directory.Exists(str1))
            {
                Debug.Log("Folder " + str1 + " doesn't exist..., create a new folder");
            }
            else
            {
                Debug.Log("File " + _path + " exists...");
                FileStream filestream = new FileStream(_path, FileMode.OpenOrCreate, FileAccess.Read, FileShare.None);
                StreamReader streamReader = new StreamReader(filestream, Encoding.UTF8);
                if (streamReader != null)
                {
                    data = streamReader.ReadToEnd();
                    streamReader.Close();
                    filestream.Close();
                    Debug.Log("The data is successfully readed from :" + _path);
                }
                else
                {
                    Debug.LogError("Could not create a stream reader for reading.");
                }
            }
            return data;
        }
        catch (System.Exception e)
        {
            //Debug.LogError(e);
            return null;
        }
#endif
    }
}
