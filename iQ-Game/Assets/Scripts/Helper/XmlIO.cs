/******************************************************************************
 * XmlIO.cs
 * Purpose:
 * Handles I/O operations for Xml files.
 *****************************************************************************/
using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

/// <summary>
/// Simple class for loading and saving Xml files.
/// </summary>
public static class XmlIO
{
    /// <summary>
    /// If true, errors will be logged
    /// </summary>
    public static bool displayLog = false;

    /// <summary>
    /// Load the specified _file from the Resources folder and convert it to a data class.
    /// </summary>
    /// <param name="_file">The _file to load. The file has to be placed in the Resources folder or a subfolder.
    /// The file name should be passed without the file extension.</param>
    /// <typeparam name="T">The type as which the returned data should be interpreted.</typeparam>
    /// <returns>The loaded data or null if unsuccessfull.</returns>
    static public T LoadFromResources<T>(string _file) where T : class
    {
        if (_file == null || _file == "")
        {
            if (displayLog)
                //Debug.LogError("Empty _file string");
            return null;
        }
        TextAsset textAsset = (TextAsset)Resources.Load(_file, typeof(TextAsset));
        if (textAsset == null)
        {
            if (displayLog)
                //Debug.LogError("Could not load the given file " + _file);
            return null;
        }
        return LoadFromText<T>(textAsset.text);
    }

    /// <summary>
    /// Loads the data from the given text.
    /// </summary>
    /// <returns>A data class derived from the given text.</returns>
    /// <param name="_text">_text.</param>
    /// <typeparam name="T">The type as which the returned data should be interpreted.</typeparam>
    static private T LoadFromText<T>(string _text) where T : class
    {
        try
        {
            if (_text == null || _text == "")
            {
                if (displayLog)
                    //Debug.LogError("The loaded file was empty.");
                return null;
            }
            var serializer = new XmlSerializer(typeof(T));
            return serializer.Deserialize(new StringReader(_text)) as T;
        } catch (System.Exception e)
        {
            //Debug.LogError(e);
            return null;
        }
    }

    /// <summary>
    /// Loads from path.
    /// </summary>
    /// <returns>Deserialized instance of type T</returns>
    /// <param name="_path">path to the xml file</param>
    /// <typeparam name="T">data type</typeparam>
    static public T LoadFromPath<T>(string _path) where T : class
    {
#if UNITY_WEBPLAYER
        return null;
#else
        if(_path == null || _path == "")
        {
            if(displayLog)
                //Debug.LogError("Empty _file string");
            return null;
        }
        
        using( FileStream stream = File.OpenRead( _path ) )
        {
            var serializer = new XmlSerializer( typeof( T ) );
            return serializer.Deserialize( stream ) as T;
        }
#endif
    }

    public static T Deserialize<T>(string _xmlString) where T : class
    {
        try
        {
            var serializer = new XmlSerializer(typeof(T));
            using (var reader = new StringReader( _xmlString ))
                return serializer.Deserialize(reader) as T;
        } catch (Exception e)
        {
            if (displayLog)
                Debug.LogException(e);
            return null;
        }
    }

    /// <summary>
    /// Save the specified _data add the specified _path.
    /// </summary>
    /// <param name="_path">The path where to save the data.</param>
    /// <param name="_data">The _data to be saved.</param>
    /// <typeparam name="T">The type of the _data to be saved.</typeparam>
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
                if (displayLog)
                    //Debug.LogError("Empty _path string.");
                return false;
            }
            if (_data == null)
            {
                if (displayLog)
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

            var serializer = new XmlSerializer(typeof(T));
            
            if (serializer == null)
            {
                if (displayLog)
                    Debug.LogError("Could not create a serializer for the given data " + _data.ToString());
                return false;
            }
            
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");
            XmlWriterSettings settings = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
            Directory.CreateDirectory(Directory.GetParent(_path).FullName);
            using (var stream = new FileStream( _path, FileMode.Create ))
            {
                if (stream != null)
                {
                    using (var xmlWriter = XmlWriter.Create( stream, settings ))
                    {
                        serializer.Serialize(xmlWriter, _data, ns);
                    }
                } else
                {
                    if (displayLog)
                        Debug.LogError("Could not create a stream object for saving.");
                    return false;
                }
            }
            Debug.Log(_path + " is saved successfully...");
            return true;
        } 
        catch (System.Exception e)
        {
            Debug.Log(_path + " saving failed ...");
            Debug.LogError(e);
            return false;
        }
#endif
    }

    static public void Delete(string path)
    {
#if !UNITY_WEBPLAYER
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
#endif
    }


}
