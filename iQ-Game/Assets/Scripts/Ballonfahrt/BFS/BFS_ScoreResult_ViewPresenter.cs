
//public class BFS_ScoreResult_ViewPresenter : BFS_Element
//{
//    public Text User_Info_Text;
//    public List<Image> Stars_List;

//    public Sprite white_rect;
//    public Sprite grey_rect;
//    public Sprite black_rect;


//    public Image leichter_Druck_img;
//    public Text leichter_Druck_Text;
//    public Text leichter_Druck_foot_text;
//    public Image middle_Druck_img;
//    public Text middle_Druck_Text;
//    public Text middle_Druck_foot_text;
//    public Image hoher_Druck_img;
//    public Text hoher_Druck_Text;
//    public Text hoher_Druck_foot_text;
//    public List<Image> Mission_Druck_Success_Images = new List<Image>();

//    public Image leichter_Lernerfolg_img;
//    public Text leichter_Lernerfolg_Text;
//    public Text leichter_Lernerfolg_foot_text;
//    public Image middle_Lernerfolg_img;
//    public Text middle_Lernerfolg_Text;
//    public Text middle_Lernerfolg_foot_text;
//    public Image hoher_Lernerfolg_img;
//    public Text hoher_Lernerfolg_Text;
//    public Text hoher_Lernerfolg_foot_text;
//    public List<Toggle> Mission_Lernerfolg_Success_Toggles_Array = new List<Toggle>();


//    public List<Toggle> Mission_Korrektur1_Toggles_Array = new List<Toggle>();
//    public List<Toggle> Mission_Korrektur2_Toggles_Array = new List<Toggle>();
//    public List<Toggle> Mission_Korrektur3_Toggles_Array = new List<Toggle>();

//    public List<Toggle> Mission_Neustart_Toggles_Array = new List<Toggle>();




//    void Start()
//    {

//    }








//    public void Set_BFS_ScoreResult_View(Game.PlayerData Playerdata, Score.BFS_ScoreData Bfs_scoredata)
//    {
//        //set the user information
//        string user_id = Playerdata.ID;
//        string name = Playerdata.GivenName + " " + Playerdata.FamilyName;
//        string test_time = System.DateTime.Today.ToShortTimeString();

//        User_Info_Text.text = " ID: " + user_id + " Name: " + name + " Zeitpunkt Testung: " + test_time;
//        //set the earned stars number of user.
//        foreach (Image star in Stars_List)
//        {
//            if (Stars_List.IndexOf(star) < Bfs_scoredata.User_Get_Stars_Num)
//            {
//                star.enabled = true;
//            }
//            else
//            {
//                star.enabled = false;
//            }
//        }
//        //set the "Druck" part.
//        int high_level_success_number = 0;
//        int middle_level_success_number = 0;
//        int low_level_success_number = 0;
//        int high_level_mission_number = 0;
//        int middle_level_mission_number = 0;
//        int low_level_mission_number = 0;

//        foreach (Score.BFS_SmileyMissionData smiley_data in Bfs_scoredata.BFS_SmileyMissionDataList)
//        {
//            if (smiley_data.Smiley_Mission_Pressure_Level == 1)
//            {
//                if (smiley_data.Smiley_Mission_Success_flag)
//                {
//                    low_level_success_number++;

//                }
//                low_level_mission_number++;
//            }
//            else if (smiley_data.Smiley_Mission_Pressure_Level == 2)
//            {
//                if (smiley_data.Smiley_Mission_Success_flag)
//                {
//                    middle_level_success_number++;

//                }
//                middle_level_mission_number++;
//            }
//            else if (smiley_data.Smiley_Mission_Pressure_Level == 3)
//            {

//                if (smiley_data.Smiley_Mission_Success_flag)
//                {
//                    high_level_success_number++;

//                }
//                high_level_mission_number++;
//            }
//            //Set the check mark of every mission.
//            Mission_Druck_Success_Images[Bfs_scoredata.BFS_SmileyMissionDataList.IndexOf(smiley_data)].enabled = smiley_data.Smiley_Mission_Success_flag;
//        }
//        //set the succeed num of total mission number.
//        leichter_Druck_Text.text = low_level_success_number + "/" + low_level_mission_number;
//        middle_Druck_Text.text = middle_level_success_number + "/" + middle_level_mission_number;
//        hoher_Druck_Text.text = high_level_success_number + "/" + high_level_mission_number;
//        //set the color of Druck image.
//        if (low_level_success_number > 4)
//        {
//            leichter_Druck_img.sprite = white_rect;
//        }
//        else if (low_level_success_number > 2)
//        {
//            leichter_Druck_img.sprite = grey_rect;
//        }
//        else if (low_level_success_number >= 0)
//        {
//            leichter_Druck_img.sprite = black_rect;
//        }
//        //------
//        if (middle_level_success_number == 4 || middle_level_success_number == 3)
//        {
//            middle_Druck_img.sprite = white_rect;
//        }
//        else if (middle_level_success_number == 2 || middle_level_success_number == 1)
//        {
//            middle_Druck_img.sprite = grey_rect;
//        }
//        else if (middle_level_success_number == 0)
//        {
//            middle_Druck_img.sprite = black_rect;
//        }
//        //------
//        if (high_level_success_number == 2)
//        {
//            hoher_Druck_img.sprite = white_rect;
//        }
//        else if (high_level_success_number == 1)
//        {
//            hoher_Druck_img.sprite = grey_rect;
//        }
//        else if (high_level_success_number == 0)
//        {
//            hoher_Druck_img.sprite = black_rect;
//        }
//        //set the foot right or left
//        if (Bfs_scoredata.Score_BFS_ControlMode == "r")
//        {
//            leichter_Druck_foot_text.text = "reVF";
//            middle_Druck_foot_text.text = "reVF";
//            hoher_Druck_foot_text.text = "reVF";
//            leichter_Lernerfolg_foot_text.text = "reVF";
//            middle_Lernerfolg_foot_text.text = "reVF";
//            hoher_Lernerfolg_foot_text.text = "reVF";
//        }
//        else if (Bfs_scoredata.Score_BFS_ControlMode == "l")
//        {
//            leichter_Druck_foot_text.text = "liVF";
//            middle_Druck_foot_text.text = "liVF";
//            hoher_Druck_foot_text.text = "liVF";
//            leichter_Lernerfolg_foot_text.text = "liVF";
//            middle_Lernerfolg_foot_text.text = "liVF";
//            hoher_Lernerfolg_foot_text.text = "liVF";
//        }

//        //set the "Lernerfolg" part.








//    }




















//}
