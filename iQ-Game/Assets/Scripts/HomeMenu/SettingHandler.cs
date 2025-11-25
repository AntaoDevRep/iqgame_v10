using UnityEngine;

public class SettingHandler : MonoBehaviour, Interface_Setting
{

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    void Interface_Setting.Load_settingdata()
    {

    }

    void Interface_Setting.Save_settingdata()
    {

    }

    void Interface_Setting.ResetasDefault_settingdata()
    {

    }


    //public static List<Game> savedGames = new List<Game>();

    ////it's static so we can call it from anywhere
    //public static void Save()
    //{
    //    SaveLoad.savedGames.Add(Game.current);
    //    BinaryFormatter bf = new BinaryFormatter();
    //    //Application.persistentDataPath is a string, so if you wanted you can put that into //Debug.Log if you want to know where save games are located
    //    FileStream file = File.Create(Application.persistentDataPath + "/savedGames.gd"); //you can call it anything you want
    //    bf.Serialize(file, SaveLoad.savedGames);
    //    file.Close();
    //}

    //public static void Load()
    //{
    //    if (File.Exists(Application.persistentDataPath + "/savedGames.gd"))
    //    {
    //        BinaryFormatter bf = new BinaryFormatter();
    //        FileStream file = File.Open(Application.persistentDataPath + "/savedGames.gd", FileMode.Open);
    //        SaveLoad.savedGames = (List<Game>)bf.Deserialize(file);
    //        file.Close();
    //    }
    //}


}
