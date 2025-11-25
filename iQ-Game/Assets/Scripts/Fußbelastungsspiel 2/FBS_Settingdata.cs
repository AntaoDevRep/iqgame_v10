
namespace Setting
{
    [System.Serializable]
    public class FBS_Settingdata
    {
        //game 
        private float Null_Druck { set; get; }
        private float Max_Druck { set; get; }
        private float Gruen_Druck { set; get; }
        private float Gelb_Druck { set; get; }
        private int Aufagben_Nummer { set; get; }
        private float Zeilzeit_Halten { set; get; }
        private float Zeilzeit_Reaktion { set; get; }
        private float Zeilzeit_Freisetzung { set; get; }
        private float Erlauben_maxZeit_Reaktion { set; get; }
        private float Erlauben_maxZeit_Freisetzung { set; get; }
        private string SitorStand { set; get; } //"Sit" or "Stand"

        public float GetNull_Druck() { return Null_Druck; }
        public float GetMax_Druck() { return Max_Druck; }
        public float GetGruen_Druck() { return Gruen_Druck; }
        public float GetGelb_Druck() { return Gelb_Druck; }
        public int GetAufagben_Nummer() { return Aufagben_Nummer; }
        public float GetZeilzeit_Halten() { return Zeilzeit_Halten; }
        public float GetZeilzeit_Reaktion() { return Zeilzeit_Reaktion; }
        public float GetZeilzeit_Freisetzung() { return Zeilzeit_Freisetzung; }
        public float GetErlauben_maxZeit_Reaktion() { return Erlauben_maxZeit_Reaktion; }
        public float GetErlauben_maxZeit_Freisetzung() { return Erlauben_maxZeit_Freisetzung; }
        public string GetSitorStand() { return SitorStand; }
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






        public FBS_Settingdata()
        {
            //constructor
            FBS_Settingdata_setDefault();

        }


        public void FBS_Settingdata_setDefault()
        {
            this.Null_Druck = 1000.0f;
            this.Max_Druck = 3800.0f;
            this.Gruen_Druck = (this.Max_Druck - this.Null_Druck) / 2.0f + this.Null_Druck;
            this.Gelb_Druck = this.Max_Druck;
            this.Aufagben_Nummer = 24;
            this.Zeilzeit_Reaktion = 2.0f;
            this.Zeilzeit_Halten = 4.0f;
            this.Zeilzeit_Freisetzung = 5.0f;
            this.Erlauben_maxZeit_Reaktion = 15.0f;
            this.Erlauben_maxZeit_Freisetzung = 5.0f;
            this.SitorStand = FBS_Setting_Parameters.Sit;
        }

        public void FBS_Settingdata_Update(int task_number, float min_input_value, float max_input_value)
        {
            this.Aufagben_Nummer = task_number;

            this.Null_Druck = min_input_value;
            this.Max_Druck = max_input_value;
            this.Gruen_Druck = (this.Max_Druck - this.Null_Druck) / 2.0f + this.Null_Druck;
            this.Gelb_Druck = this.Max_Druck;

        }


        public void FBS_Settingdata_Loader()
        {

        }

    }


    public class FBS_Setting_Parameters
    {
        public const string Playmode_insole = "insole";
        public const string Playmode_touch = "touch";
        public const string Playmode_keyboard = "keyboard";
        public const string InsoleControlmode_rightfoot = "insole_right";
        public const string InsoleControlmode_leftfoot = "insole_left";
        public const string City_MD = "Magdeburg";
        public const string City_MU = "München";
        public const string City_BE = "Berlin";
        public const string Game_Name = "FBS";

        public const string L_Druck = "leichter";
        public const string M_Druck = "maessiger";
        public const string H_Druck = "hoher";
        public const string Sit = "Sit";
        public const string Stand = "Stand";

    }
}

