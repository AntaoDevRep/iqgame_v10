namespace Setting
{
    [System.Serializable]
    public class AFS_Settingdata
    {
        //parameters 
        private float Car_speed { set; get; }
        private int Apple_total_number { set; get; }
        private int left_Apple_total_number { set; get; }
        private int right_Apple_total_number { set; get; }
        private float Apple_falling_interval { set; get; }
        private float Apple_falling_speed { set; get; }
        private float Apple_growing_time { set; get; }
        private string Contorl_Mode { set; get; } //Insole? Keyboard? Touch? or test
        private string SitorStand { set; get; } //"Sit" or "Stand"

        private string Play_Mode { set; get; } //1, 2 or 3?
        private string LeftMovingController { set; get; }
        private string RightMovingController { set; get; }
        private float Max_value_Input { set; get; }

        private float Reaction_Phase_1_percent { set; get; }
        private float Threshold_1_reaction { set; get; }
        private float Threshold_2_reaction { set; get; }
        private float Threshold_1_error { set; get; }
        private float Threshold_2_error { set; get; }

        public float Get_Car_speed() { return Car_speed; }
        public int Get_Apple_total_number() { return Apple_total_number; }
        public int Get_left_Apple_total_number() { return left_Apple_total_number; }
        public int Get_right_Apple_total_number() { return right_Apple_total_number; }
        public float Get_Apple_falling_interval() { return Apple_falling_interval; }
        public float Get_Apple_falling_speed() { return Apple_falling_speed; }
        public float Get_Apple_growing_time() { return Apple_growing_time; }
        public string Get_Contorl_Mode() { return Contorl_Mode; }

        public string Get_Play_Mode() { return Play_Mode; }
        public string Get_LeftMovingController() { return LeftMovingController; }
        public string Get_RightMovingController() { return RightMovingController; }
        public float Get_Max_value_Input() { return Max_value_Input; }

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


        public AFS_Settingdata()
        {
            //constructor
            AFS_Settingdata_setDefault();

        }


        public void AFS_Settingdata_setDefault()
        {
            this.Car_speed = 1.0f;
            this.Apple_total_number = 18;
            this.left_Apple_total_number = 9;
            this.right_Apple_total_number = 9;
            this.Apple_falling_interval = 1.0f;
            this.Apple_falling_speed = 0.5f;
            this.Apple_growing_time = 5.0f;
            this.Contorl_Mode = Setting.AFS_Setting_Parameters.Playmode_insole;

            this.Play_Mode = Setting.AFS_Setting_Parameters.PlayMode_1;
            this.LeftMovingController = Setting.AFS_Setting_Parameters.LeftMovingController_lf;
            this.RightMovingController = Setting.AFS_Setting_Parameters.RightMovingController_rf;
            this.Max_value_Input = 3000;
            this.SitorStand = AFS_Setting_Parameters.Sit;
        }

        public void AFS_Settingdata_Loader()
        {

        }

        public void AFS_Settingdata_setTasksnum(int totalNum)
        {
            this.Apple_total_number = totalNum;
            this.right_Apple_total_number = totalNum / 2;
            this.left_Apple_total_number = totalNum / 2;
        }

    }


    public class AFS_Setting_Parameters
    {
        public const string Playmode_insole = "insole";
        public const string Playmode_touch = "touch";
        public const string Playmode_keyboard = "keyboard";
        public const string Playmode_test = "test";
        public const string PlayMode_1 = "mode 1";
        public const string PlayMode_2 = "mode 2";
        public const string PlayMode_3 = "mode 3";
        public const string RightMovingController_rf = "insole_right_front";
        public const string LeftMovingController_lf = "insole_left_front";
        public const string RightMovingController_rb = "insole_right_back";
        public const string LeftMovingController_lb = "insole_left_back";
        public const string RightMovingController_r = "insole_right";
        public const string LeftMovingController_l = "insole_left";
        public const string Game_Name = "AFS";

        public const string L_Druck = "leichter";
        public const string M_Druck = "maessiger";
        public const string H_Druck = "hoher";
        public const string Sit = "Sit";
        public const string Stand = "Stand";

    }
}

