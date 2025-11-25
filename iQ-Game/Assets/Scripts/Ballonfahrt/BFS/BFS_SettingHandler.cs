using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class BFS_SettingHandler : BFS_Element, Interface_Setting
{
    private string SettingfileDestination { set; get; }



    private void Start()
    {

    }


    public string Get_SettingfileDestination
    {
        get
        {
            return SettingfileDestination;
        }
    }

    public void Set_SettingfileDestination(string des)
    {

        this.SettingfileDestination = des;
    }

    void Interface_Setting.Load_settingdata()
    {
        if (File.Exists(Application.persistentDataPath + "/bfssettingfile.gd"))
        {
            //if setting files existed, load the setting
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + "/bfssettingfile.gd", FileMode.Open);
            object sd = bf.Deserialize(file);
            BfsApp.Model.BFS_settingdata = (Setting.BFS_Settingdata)bf.Deserialize(file);
            file.Close();
        }
        else
        {
            //if no setting files, first set the setting as default.
            BfsApp.Model.BFS_settingdata.BFS_Settingdata_setDefault();
            //then save the new setting
            BinaryFormatter bf = new BinaryFormatter();
            //Application.persistentDataPath is a string, so if you wanted you can put that into //Debug.Log if you want to know where save games are located
            FileStream file = File.Create(Application.persistentDataPath + "/bfssettingfile.gd"); //you can call it anything you want
            bf.Serialize(file, BfsApp.Model.BFS_settingdata);
            file.Close();

        }


    }

    void Interface_Setting.Save_settingdata()
    {
        BinaryFormatter bf = new BinaryFormatter();
        //Application.persistentDataPath is a string, so if you wanted you can put that into //Debug.Log if you want to know where save games are located
        FileStream file = File.Create(Application.persistentDataPath + "/bfssettingfile.gd"); //you can call it anything you want
        bf.Serialize(file, BfsApp.Model.BFS_settingdata);
        file.Close();
    }


    void Interface_Setting.ResetasDefault_settingdata()
    {
        BinaryFormatter bf = new BinaryFormatter();
        //Application.persistentDataPath is a string, so if you wanted you can put that into //Debug.Log if you want to know where save games are located
        FileStream file = File.Create(Application.persistentDataPath + "/bfssettingfile.gd"); //you can call it anything you want
        BfsApp.Model.BFS_settingdata.BFS_Settingdata_setDefault();
        bf.Serialize(file, BfsApp.Model.BFS_settingdata);
        file.Close();
    }


}
