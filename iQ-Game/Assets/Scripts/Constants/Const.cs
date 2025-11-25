public class Const
{
    //public const string BASE_URL = "http://localhost:8443/"; //deactivated for test purpose on 04.11.2021
    public const string BASE_URL = "http://knepsrv.med.uni-magdeburg.de/api/";

    public const string USER_LOGIN_IN = "auth/login";
    public const string CREATE_NEW_PROBAND = "patient";
    public const string DOWNLOAD_PROBAND_DATA = "patient/"; // add the studyId and patientId after ":"
    public const string GET_PROBANDS_LIST = "patient/getByStudyName/"; // add the studyId after ":"

    public const string TEST_PROTOCOL_URL = "iq-game/upload/testprotocol";
    public const string CALIBRATION_URL = "iq-game/upload/calibration";
    public const string GAIT_ANALYSIS_URL = "iq-game/upload/gaitanalysis";
    public const string REACTION_URL = "iq-game/upload/reaction";
    public const string BALLOON_GAME_URL = "iq-game/upload/balloongame";
    public const string APPLE_GAME_URL = "iq-game/upload/applegame";
    public const string COLOR_GAME_URL = "iq-game/upload/colorgame";
    public const string JUMP_GAME_URL = "iq-game/upload/jumpgame";
    public const string RESULT_CERTIFICATE_URL = "iq-game/upload/resultcertificate";
    public const string UPDATE_PROBAND_DATA = "patient/";// add the patientId after ":"
    //public const string GET_PROBANDS_LIST = "api/patients/5d515ea10bbd0383db56f603";

    public const string test_url = "http://localhost:8443/iq-game";
    public const string android_url = "http://localhost:8443/iq-game";

    public const string CALIBRATION_DATE_FORMAT = "HH:mm:ss";
    public const string DEFAULT_DATE_FORMAT = "dd-MM-yy HH-mm-ss";
    public const string TEST_ID_FORMART = "DddMMyyTHHmmss";
    public const string TIME_FORMART = "HHmmss";
    public const string FOLDERNAME = "IQGame/";
    public const string AuthHeaderSavePath = "ServerAuth";
    public const string USER_DATA_FOLDER = "IQGameUserData";

    public const string AUTHTOKENFILENAME = "AuthTokenFileOnly";
    public const string TESTPROTOCOLFILENAME = "TestProtocol";
    public const string CALIBRATIONSFILENAME = "Calibrations";
    public const string GAITANALYSISFILENAME = "GaitAnalysis";
    public const string REACTIONSFILENAME = "Reactions";
    public const string BALLOONGAMEFILENAME = "BalloonGame";
    public const string APPLEGAMEFILENAME = "AppleGame";
    public const string COLORGAMEFILENAME = "ColorGame";
    public const string JUMPGAMEFILENAME = "JumpGame";
    public const string RESULTSFILENAME = "ResultCertificate";
    public const string ONEFILENAME = "iqGameData";

    public const string SETTING_DATA = "Setting";
    public const string TASK_SUMMARY = "TaskSummaries";
    public const string FRAME_RECORD = "FrameRecords";


    public const string TXTFILE = ".txt";
    public const string CSVFILE = ".csv";

    public const string NOT_SET_STRING = "";
    public const string ANONYMOUS_ID = "AY";



    public const float FRAME_SAVING_INTERVAL = 0.05f;
    public const float FRAME_SAVING_COUNT = 9;
    public const float FRAME_SAVING_COUNT_GAIT_ANALYSIS = 1;
    public const float GAIT_ANALYSIS_FRAME_SAVING_INTERVAL = 0.03f;

    //Balloon Test

    public const float BALLOON_TEST_LEFT_MTK_MAX = 10.0f;
    public const float BALLOON_TEST_RIGHT_MTK_MAX = 10.0f;

    public const float BALLOON_TEST_LEFT_MTK_MIN = 0.0f;
    public const float BALLOON_TEST_RIGHT_MTK_MIN = 0.0f;

    public const float BALLOON_TEST_LEFT_HEEL_MAX = 10.0f;
    public const float BALLOON_TEST_RIGHT_HEEL_MAX = 10.0f;

    public const float BALLOON_TEST_LEFT_HEEL_MIN = 0.0f;
    public const float BALLOON_TEST_RIGHT_HEEL_MIN = 0.0f;

    public const float BALLOON_TEST_MAX_VALUE = 4096.0f;
    public const float BALLOON_TEST_MIN_VALUE = 0.0f;


    //Apfel Test
    public const float APPLE_TEST_LEFT_MTK_MAX = 10.0f;
    public const float APPLE_TEST_RIGHT_MTK_MAX = 10.0f;

    public const float APPLE_TEST_LEFT_MTK_MIN = 0.0f;   //26.10.2017 was 100.0f
    public const float APPLE_TEST_RIGHT_MTK_MIN = 0.0f;

    public const float APPLE_TEST_LEFT_HEEL_MAX = 10.0f;
    public const float APPLE_TEST_RIGHT_HEEL_MAX = 10.0f;

    public const float APPLE_TEST_LEFT_HEEL_MIN = 0.0f;
    public const float APPLE_TEST_RIGHT_HEEL_MIN = 0.0f;

    public const float APPLE_TEST_MAX_VALUE = 4096.0f;
    public const float APPLE_TEST_MIN_VALUE = 0.0f;


    //Color Test
    public const float COLOR_TEST_LEFT_MTK_MAX = 10.0f;
    public const float COLOR_TEST_RIGHT_MTK_MAX = 10.0f;

    public const float COLOR_TEST_LEFT_MTK_MIN = 0.0f;
    public const float COLOR_TEST_RIGHT_MTK_MIN = 0.0f;

    public const float COLOR_TEST_LEFT_HEEL_MAX = 10.0f;
    public const float COLOR_TEST_RIGHT_HEEL_MAX = 10.0f;

    public const float COLOR_TEST_LEFT_HEEL_MIN = 0.0f;
    public const float COLOR_TEST_RIGHT_HEEL_MIN = 0.0f;

    public const float COLOR_TEST_MAX_VALUE = 4096.0f;
    public const float COLOR_TEST_MIN_VALUE = 0.0f;

    public const float BALL_TEST_MAX_VALUE = 1.0f;
    public const float BALL_TEST_MIN_VALUE = 0.0f;

    public const float COLOR_TEST_YELLOW_VALUE = 4096.0f;
    public const float COLOR_TEST_GREEN_VALUE = 4096.0f;
    public const float COLOR_TEST_ZERO_VALUE = 4096.0f;


    // web response
    public const long SUCCESS = 200;
    public const long SUCCESS_CREATE = 201;
    public const long INTERNAL_SERVER_ERROR = 500;
    public const long ILLEGAL_ARGUMENTS_PROVIDED = 422;
    public const long MISSING_ARGUMENTS = 400;
    public const long NO_RESPONSE = -1;


    /*************Operation Ids*************/
    public const int CONVERT_BALLOON_SKYLINES = 999;

}
