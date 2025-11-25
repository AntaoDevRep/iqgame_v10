using System;
using UnityEngine;
using UnityEngine.UI;

public class InsoleDataViewer : MainapplicationElement
{
    public TextMesh leftPresMTK1Text;
    public TextMesh leftPresMTK2Text;
    public TextMesh leftPresMTK3Text;
    public TextMesh leftPresMTK4Text;
    public TextMesh leftPresMTK5Text;
    public TextMesh leftPresC1Text;
    public TextMesh leftPresC2Text;
    public TextMesh leftPresC3Text;
    public TextMesh leftPresC4Text;
    public TextMesh leftAcceXText;
    public TextMesh leftAcceYText;
    public TextMesh leftAcceZText;
    public TextMesh leftBatteryText;

    public TextMesh rightPresMTK1Text;
    public TextMesh rightPresMTK2Text;
    public TextMesh rightPresMTK3Text;
    public TextMesh rightPresMTK4Text;
    public TextMesh rightPresMTK5Text;
    public TextMesh rightPresC1Text;
    public TextMesh rightPresC2Text;
    public TextMesh rightPresC3Text;
    public TextMesh rightPresC4Text;
    public TextMesh rightAcceXText;
    public TextMesh rightAcceYText;
    public TextMesh rightAcceZText;
    public TextMesh rightBatteryText;

    public GameObject leftInsole;
    public GameObject rightInsole;

    public InputField leftInsoleAcceXInputField = null;
    public InputField leftInsoleAcceYInputField = null;
    public InputField leftInsoleAcceZInputField = null;
    public InputField rightInsoleAcceXInputField = null;
    public InputField rightInsoleAcceYInputField = null;
    public InputField rightInsoleAcceZInputField = null;

    public Text leftInsoleAngleText;
    public Text rightInsoleAngleText;


    public Sole.SoleData insoleData = null;

    private Vector3 angleLeft = new Vector3();
    private Vector3 angleRight = new Vector3();

    private Vector3 baseAngleLeft = new Vector3(50.0f, 0.0f, 0.0f);
    private Vector3 baseAngleRight = new Vector3(-50.0f, 180.0f, 0.0f);

    // Use this for initialization
    void Start()
    {
        if (insoleData == null)
        {
            insoleData = new Sole.SoleData();
        }

        //   MainApp.My_Data_Receiver.DataReceiver_Initialization();
    }

    // Update is called once per frame
    void Update()
    {
        insoleData = MainApp.My_Data_Receiver.GetThorsisSole1Data();
        showInsoleDataToView(insoleData);

        //Quaternion qLeft = new Quaternion();
        //qLeft.eulerAngles = angleLeft + baseAngleLeft;
        //leftInsole.gameObject.transform.rotation = qLeft;

        //Quaternion qRight = new Quaternion();
        //qRight.eulerAngles = angleRight + baseAangleRight;
        //rightInsole.gameObject.transform.rotation = qRight;

        showAngleToInsolesModel(insoleData);
    }

    private void showInsoleDataToView(Sole.SoleData soledata)
    {
        if (soledata == null)
        {
            //Debug.LogError("The insole data to show is null.");
        }
        else if (soledata.GetlSensorDataList == null || soledata.GetlSensorDataList.Count != 18)
        {
            //Debug.LogError("The insole data to show has wrong number of sensor data. The wrong sensors data number is " + soledata.GetlSensorDataList.Count);
        }
        else
        {
            /**************left pressure****************/
            if (leftPresMTK1Text != null)
            {
                leftPresMTK1Text.text = soledata.GetLeftMtk1Pres().ToString();
            }

            if (leftPresMTK2Text != null)
            {
                leftPresMTK2Text.text = soledata.GetLeftMtk2Pres().ToString();
            }

            if (leftPresMTK3Text != null)
            {
                leftPresMTK3Text.text = soledata.GetLeftMtk3Pres().ToString();
            }

            if (leftPresMTK4Text != null)
            {
                leftPresMTK4Text.text = soledata.GetLeftMtk4Pres().ToString();
            }

            if (leftPresMTK5Text != null)
            {
                leftPresMTK5Text.text = soledata.GetLeftMtk5Pres().ToString();
            }

            if (leftPresC1Text != null)
            {
                leftPresC1Text.text = soledata.GetLeftC1Pres().ToString();
            }

            if (leftPresC2Text != null)
            {
                leftPresC2Text.text = soledata.GetLeftC2Pres().ToString();
            }

            if (leftPresC3Text != null)
            {
                leftPresC3Text.text = soledata.GetLeftC3Pres().ToString();
            }

            if (leftPresC4Text != null)
            {
                leftPresC4Text.text = soledata.GetLeftC4Pres().ToString();
            }

            /**************right pressure****************/
            if (rightPresMTK1Text != null)
            {
                rightPresMTK1Text.text = soledata.GetRightMtk1Pres().ToString();
            }

            if (rightPresMTK2Text != null)
            {
                rightPresMTK2Text.text = soledata.GetRightMtk2Pres().ToString();
            }

            if (rightPresMTK3Text != null)
            {
                rightPresMTK3Text.text = soledata.GetRightMtk3Pres().ToString();
            }

            if (rightPresMTK4Text != null)
            {
                rightPresMTK4Text.text = soledata.GetRightMtk4Pres().ToString();
            }

            if (rightPresMTK5Text != null)
            {
                rightPresMTK5Text.text = soledata.GetRightMtk5Pres().ToString();
            }

            if (rightPresC1Text != null)
            {
                rightPresC1Text.text = soledata.GetRightC1Pres().ToString();
            }

            if (rightPresC2Text != null)
            {
                rightPresC2Text.text = soledata.GetRightC2Pres().ToString();
            }

            if (rightPresC3Text != null)
            {
                rightPresC3Text.text = soledata.GetRightC3Pres().ToString();
            }

            if (rightPresC4Text != null)
            {
                rightPresC4Text.text = soledata.GetRightC4Pres().ToString();
            }
            /*************Battery***************/
            if (leftBatteryText != null)
            {
                leftBatteryText.text = soledata.GetLeftBattery().ToString();
            }
            if (rightBatteryText != null)
            {
                rightBatteryText.text = soledata.GetRightBattery().ToString();
            }
            /***************Accelerations****************/
            if (leftAcceXText != null && leftAcceYText != null && leftAcceZText != null)
            {
                Vector3 acc = soledata.GetLeftAcceleration();
                leftAcceXText.text = acc.x.ToString("00.00");
                leftAcceYText.text = acc.y.ToString("00.00");
                leftAcceZText.text = acc.z.ToString("00.00");
            }

            if (rightAcceXText != null && rightAcceYText != null && rightAcceZText != null)
            {
                Vector3 acc = soledata.GetRightAcceleration();
                rightAcceXText.text = acc.x.ToString("00.00");
                rightAcceYText.text = acc.y.ToString("00.00");
                rightAcceZText.text = acc.z.ToString("00.00");
            }
        }
    }

    private void showAngleToInsolesModel(Sole.SoleData soledata)
    {
        if (leftInsole != null)
        {
            Vector3 angleVec3Left = getAngleFromAcceleration(soledata.GetLeftAcceleration());
            leftInsoleAngleText.text = "x: " + angleVec3Left.x.ToString("00.00") + "\r\n";
            leftInsoleAngleText.text += "y: " + angleVec3Left.y.ToString("00.00") + "\r\n";
            leftInsoleAngleText.text += "z: " + angleVec3Left.z.ToString("00.00") + "\r\n";
            Quaternion q = new Quaternion();
            Vector3 vect3 = new Vector3();
            vect3.x = (angleVec3Left + baseAngleLeft).z;
            vect3.y = (angleVec3Left + baseAngleLeft).x;
            vect3.z = (angleVec3Left + baseAngleLeft).y;
            //q.eulerAngles = angleVec3Left + baseAngleLeft;
            q.eulerAngles = vect3;
            leftInsole.gameObject.transform.rotation = q;
        }

        if (rightInsole != null)
        {
            Vector3 angleVec3Right = getAngleFromAcceleration(soledata.GetRightAcceleration());
            rightInsoleAngleText.text = "x: " + angleVec3Right.x.ToString("00.00") + "\r\n";
            rightInsoleAngleText.text += "y: " + angleVec3Right.y.ToString("00.00") + "\r\n";
            rightInsoleAngleText.text += "z: " + angleVec3Right.z.ToString("00.00") + "\r\n";
            Quaternion q = new Quaternion();
            q.eulerAngles = angleVec3Right - baseAngleRight;
            rightInsole.gameObject.transform.rotation = q;
        }

    }


    private Vector3 getAngleFromAcceleration(Vector3 acc)
    {
        Vector3 angleVec3 = new Vector3(0.0f, 0.0f, 0.0f);
        angleVec3.x = (float)(180.0f * Math.PI * Math.Atan(acc.x / (Math.Sqrt(acc.y * acc.y + acc.z * acc.z))));
        angleVec3.y = (float)(180.0f * Math.PI * Math.Atan(acc.y / (Math.Sqrt(acc.x * acc.x + acc.z * acc.z))));
        angleVec3.z = (float)(180.0f * Math.PI * Math.Atan(acc.z / (Math.Sqrt(acc.x * acc.x + acc.y * acc.y))));
        return angleVec3;
    }

    public void baseAngleInputEventer(string id)
    {
        switch (id)
        {
            case "lx":
                this.baseAngleLeft.x = float.Parse(this.leftInsoleAcceXInputField.text);
                break;
            case "ly":
                this.baseAngleLeft.y = float.Parse(this.leftInsoleAcceYInputField.text);
                break;
            case "lz":
                this.baseAngleLeft.z = float.Parse(this.leftInsoleAcceZInputField.text);
                break;
            case "rx":
                this.baseAngleRight.x = float.Parse(this.rightInsoleAcceXInputField.text);
                break;
            case "ry":
                this.baseAngleRight.y = float.Parse(this.rightInsoleAcceYInputField.text);
                break;
            case "rz":
                this.baseAngleRight.z = float.Parse(this.rightInsoleAcceZInputField.text);
                break;
        }
    }
}
