using System.Xml.Serialization;
using UnityEngine;

namespace Setting
{
    [System.Serializable]
    public class BFS_Settingdata
    {
        //game 
        [XmlIgnore]
        private Score.Playmode play_mode { set; get; }
        [XmlIgnore]
        private Score.FootArea insole_controlmode { set; get; }
        private int Missions_totalnum { set; get; }

        //balloon player
        private float player_vertical_speed { set; get; }
        private float player_horizontal_speed { set; get; }
        //input
        private float Input_Max { set; get; }
        private float Input_Min { set; get; }
        private string SitorStand { set; get; } //"Sit" or "Stand"
        public string GetSitorStand() { return SitorStand; }
        private const float default_vertical_speed = 8.0f;
        private const float default_horizontal_speed = 0.05f;
        private const float max_vertical_speed = 12.0f;
        private const float max_horizontal_speed = 0.07f;
        private const float horizontal_speed_interval = 0.005F;

        //[SerializeField]
        public string SetSitorStand(string str)
        {
            if (str == FBS_Setting_Parameters.Sit)
            {
                this.SitorStand = str;
                return str;
            }
            else if (str == FBS_Setting_Parameters.Stand)
            {
                this.SitorStand = str;
                return str;
            }
            else
            {
                return "Wrong setter of SitorStand!";
            }
        }


        //Methods--------------------------
        public Score.Playmode Getplay_mode() { return play_mode; }
        public void SetPlayMode(Score.Playmode mode) { this.play_mode = mode; }
        public Score.FootArea Getinsole_controlmode() { return insole_controlmode; }
        public void Setinsole_controlmode(Score.FootArea foot) { this.insole_controlmode = foot; }


        //public float Getplayer_vertical_speed() { return player_vertical_speed; }
        public void Set_player_vertical_speed(float speed_ver) { this.player_vertical_speed = speed_ver; }

        //public float Getplayer_horizontal_speed() { return player_horizontal_speed; }
        public void Set_player_horizontal_speed(float speed_ver) { this.player_horizontal_speed = speed_ver; }

        public int GetMissions_totalnum() { return Missions_totalnum; }


        public float GetInput_Max() { return Input_Max; }
        public float GetInput_Min() { return Input_Min; }








        public BFS_Settingdata()
        {
            //constructor
            BFS_Settingdata_setDefault();

        }


        public void BFS_Settingdata_setDefault()
        {
            play_mode = Score.Playmode.insole;
            BFS_Settingdata_Speed_setDefault();
            //player_horizontal_speed = 0.02f;
            //player_vertical_speed = 3.0f;
            insole_controlmode = Score.FootArea.RM;
            this.Missions_totalnum = 12;
            this.Input_Max = 4000.0f;
            this.Input_Min = 0.0f;
            this.SitorStand = BFS_Setting_Parameters.Sit;
        }

        public void BFS_Settingdata_Speed_setDefault()
        {
            player_horizontal_speed = default_horizontal_speed;
            player_vertical_speed = default_vertical_speed;
        }

        public void BFS_Settingdata_setCity_Inputfoot(Score.Skyline city, Score.FootArea insole_area)
        {
            this.insole_controlmode = insole_area;
        }

        public void BFS_Settingdata_setInputfoot(Score.FootArea insole_area)
        {
            this.insole_controlmode = insole_area;
        }

        public void BFS_Settingdata_Loader()
        {

        }

        public void BFS_Settingdata_Speed_Update(bool increase_flag)
        {
            if (increase_flag)
            {
                if (this.player_horizontal_speed < max_horizontal_speed)
                {
                    //increase
                    this.player_horizontal_speed += horizontal_speed_interval;
                }
                if (this.player_vertical_speed < max_vertical_speed)
                {
                    this.player_vertical_speed += 0.25f;
                }
            }
            else
            {
                //set as default
                if (player_horizontal_speed > default_horizontal_speed || player_vertical_speed > default_vertical_speed)
                {
                    BFS_Settingdata_Speed_setDefault();
                }
            }
            //Debug.Log("player_horizontal_speed is changed to " + player_horizontal_speed);
        }

    }

    public class SettingEnums
    {
        public enum Playmode { insole = 1, touch = 2, keyboard = 3 };
        public enum InsoleControlmode { right = 1, left = 2 };

    }



    public class BFS_Setting_Parameters
    {
        //public const string Playmode_insole = "insole";
        //public const string Playmode_touch = "touch";
        //public const string Playmode_keyboard = "keyboard";
        //public const string InsoleControlmode_rightfoot = "insole_right";
        //public const string InsoleControlmode_leftfoot = "insole_left";
        //public const string City_MD = "Magdeburg";
        //public const string City_MU = "München";
        //public const string City_BE = "Berlin";
        public const string Game_Name = "Bfs";

        //public const string L_Druck = "leichter";
        //public const string M_Druck = "maessiger";
        //public const string H_Druck = "hoher";
        public const string Sit = "Sit";
        public const string Stand = "Stand";


    }
}

