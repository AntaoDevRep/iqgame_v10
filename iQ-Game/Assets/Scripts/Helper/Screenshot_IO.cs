using System.IO;
using UnityEngine;

public static class Screenshot_IO
{

    /// <summary>
    /// This method is used to make a screenshot and save it to the default folder on Android Teblet.
    /// </summary>
    /// <param name="file_name">String parameter as a file name</param>
    /// <returns>If the screenshot is successfully catched, return true; If not, return false</returns>
    static public bool Save_a_Screenshot_Result_onAndroid(string file_name)
    {
        if (file_name == null || file_name == "")
        {
            //Debug.LogError("file name is invalid!");
            return false;
        }
        else
        {
            //save the screenshot to root folder
            ScreenCapture.CaptureScreenshot(file_name);
            return true;
        }
    }

    /// <summary>
    /// This method is used to move an exsited Screenshot file (file_name) to another destination folder (des_folder_name) on Android Teblet.
    /// </summary>
    /// <param name="des_folder_name">name of destination folder</param>
    /// <param name="file_name">name of exsited screenshot file</param>
    /// <returns>if succeed, return true; if not return false.</returns>
    static public bool Move_a_Screenshot_Result_onAndroid(string des_folder_name, string file_name)
    {
        if (des_folder_name == null || des_folder_name == "")
        {
            //Debug.LogError("des_folder_name is invalid!");
            return false;
        }
        else if (file_name == null || file_name == "")
        {
            //Debug.LogError("file name is invalid!");
            return false;
        }
        else
        {
            //move the screenshot file to another folder
            //check the destination folder, if necessary, create the destination folder 
            string new_folder = System.IO.Path.Combine(Application.persistentDataPath, des_folder_name);
            if (Directory.Exists(new_folder))
            {
                //Debug.Log(new_folder + " is already exsited.");
            }
            else
            {
                Directory.CreateDirectory(new_folder);
                //Debug.Log(new_folder + " is created.");
            }

            string New_Path = System.IO.Path.Combine(new_folder, file_name);
            string Origin_Path = System.IO.Path.Combine(Application.persistentDataPath, file_name);
            if (System.IO.File.Exists(Origin_Path))
            {
                System.IO.File.Move(Origin_Path, New_Path);
                //Debug.Log(Origin_Path + " is successfully moved to " + New_Path);
                return true;
            }
            else
            {
                //Debug.Log(Origin_Path + " is failed to move to " + New_Path);
                return false;
            }
        }


    }

    /// <summary>
    /// This method is used to move an exsited Screenshot file (file_name) to another destination folder (des_folder_name) on Windows platform.
    /// </summary>
    /// <param name="des_folder_name">name of destination folder</param>
    /// <param name="file_name">name of exsited screenshot file</param>
    /// <returns>if succeed, return true; if not return false.</returns>
    static public bool Save_a_Screenshot_Result_onWindows(string des_folder_name, string file_name)
    {
        //if (des_folder_name == null || des_folder_name == "")
        //{
        //    //Debug.LogError("des_folder_name is invalid!");
        //    return false;
        //}
        //else if (file_name == null || file_name == "")
        //{
        //    //Debug.LogError("file name is invalid!");
        //    return false;
        //}
        //else
        //{
        //    //check the destination folder, if necessary, create the destination folder 
        //    string path = System.IO.Path.Combine(Application.persistentDataPath, des_folder_name);
        //    if (Directory.Exists(path))
        //    {
        //        //Debug.Log(path + " is already exsited.");
        //    }
        //    else
        //    {
        //        Directory.CreateDirectory(path);
        //        //Debug.Log(path + " is created.");
        //    }
        //    //combine the file name, make sure it is a valid file path.
        //    path = System.IO.Path.Combine(path, file_name);
        //    if (path == null || path == "")
        //    {
        //        //Debug.LogError("The path is empty.");
        //        return false;
        //    }
        //    if (File.Exists(path))
        //    {
        //        //Debug.Log(path + "is already existed.");
        //        return false;
        //    }
        //    else
        //    {
        //        Application.CaptureScreenshot(path);
        //        return true;
        //    }
        return true;
    }
}

