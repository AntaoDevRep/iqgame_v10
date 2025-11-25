public partial class PublicConstance
{
    ////Static members belong to the class itself and not to an instance of that class. so directly use the const like this
    //  ErrorStatusofDataReceiver = PublicConstance.NoSoleConnected ;
    //  not like: ErrorStatusofDataReceiver = MainApp.Publicconstance.SoleConnected;

    public const string String_Null = "";
    public const float Float_Null = 0.0f;
    public const int Int_Null = 0;
    public const double Double_Null = 0.0f;

    //constance for data receiver error checking
    public const string BluetoothYES = "Bluetooth works well!" + "\n";
    public const string BluetoothNO = "Bluetooth not works !" + "\n";
    public const string SoleConnected = "Sole connected successfully!" + "\n";
    public const string NoSoleConnected = "Sole connected unsuccessfully!" + "\n";
    public const string BatteryGood = "Battery is good!" + "\n";
    public const string BatteryLow = "Battery is empty!" + "\n";
    public const string DataReceived = "Data received successfully" + "\n";
    public const string NoDataReceived = "Data received unsuccessfully" + "\n";


    //constance for the homemenu
    public const string FSbutton_HomePanel = "FS";
    public const string BFbutton_HomePanel = "BF";
    public const string OFbutton_HomePanel = "OF";
    public const string Setbutton_HomePanel = "Set";
    public const string Quitbutton_HomePanel = "Quit";

    public const string Tutbutton_FSPanel = "TutFS";
    public const string Anfbutton_FSPanel = "AnfFS";
    public const string Forbutton_FSPanel = "ForFS";
    public const string Expbutton_FSPanel = "ExpFS";

    public const string Tutbutton_BFPanel = "TutBF";
    public const string Anfbutton_BFPanel = "AnfBF";
    public const string Forbutton_BFPanel = "ForBF";
    public const string Expbutton_BFPanel = "ExpBF";

    public const string Tutbutton_OFPanel = "TutOF";
    public const string Anfbutton_OFPanel = "AnfOF";
    public const string Forbutton_OFPanel = "ForOF";
    public const string Expbutton_OFPanel = "ExpOF";

    public const string Conbutton_SetPanel = "Con";
    public const string Soubutton_SetPanel = "Sou";
    public const string Verbutton_SetPanel = "Ver";
    public const string Konbutton_SetPanel = "Kon";

    public const string Backbutton_panels = "Back";

    //scene num
    public const int HomeScene = 0;
    public const int SettingScene = 1;

    public const int FStutScene = 2;
    public const int FSanfScene = 3;
    public const int FSforScene = 4;
    public const int FSexpScene = 5;

    public const int BFtutScene = 6;
    public const int BFanfScene = 7;
    public const int BFforScene = 8;
    public const int BFexpScene = 9;

    public const int OFtutScene = 10;
    public const int OFanfScene = 11;
    public const int OFforScene = 12;
    public const int OFexpScene = 13;

    //constance for pressure level
    public const float Pre_Level0 = 0.0f;
    public const float Pre_Level1 = 1366.0f;
    public const float Pre_Level2 = 2732.0f;
    public const float Pre_Level3 = 4098.0f;

    //constance for ballonfahrt
    public const float Ballon_Yfly_Coefficient = 0.2f;

    //
    public const float Human_Avr_ReactionTime = 0.276f;
}


//Constances for new version insoles
public partial class PublicConstance
{
    public const string M_1 = "mtk_1";
    public const string M_2 = "mtk_2";
    public const string M_3 = "mtk_3";
    public const string M_4 = "mtk_4";
    public const string M_5 = "mtk_5";
    public const string H_1 = "heel_1";
    public const string H_2 = "heel_2";
    public const string H_3 = "heel_3";
    public const string H_4 = "heel_4";

    public const string T_1 = "Temp_4";

    public const string A_X = "acce_x";
    public const string A_Y = "acce_y";
    public const string A_Z = "acce_z";
}