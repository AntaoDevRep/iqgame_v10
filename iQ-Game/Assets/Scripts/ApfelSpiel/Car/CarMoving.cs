using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CarMoving : AFS_Element
{
    //public List<WheelJoint2D> CarriageWheelJoints = new List<WheelJoint2D>();
    private JointMotor2D JointMotor = new JointMotor2D();

    public GameObject Car;
    public GameObject LeftWheel;
    public GameObject RightWheel;
    public GameObject LeftWheelImage;
    public GameObject RightWheelImage;
    public GameObject Pressure_Rect;

    public Sprite redRect;
    public Sprite yellowRect;
    public Sprite greenRect;
    public Sprite blackRect;

    public float Car_Width_in_Worldspace = 2.1f;
    private float lastframelocation = 0.0f;
    private float lastframeLocallocation = 0.0f;
    public float motorspeed = 0.0f;
    public float MostorSpeed_Unit; //when speed set as 100, unit is -0.0139, here set as 0.139 when speed is 1000
    public const float FARTEST_RIGHT_POSITION = 800.0f;
    public const float FARTEST_LEFT_POSITION = -800.0f;
    public float CarMoveMaxPressure = 4000.0f;
    public float CarMoveMinPressure = 10.0f * 4096.0f / 750.0f; //54.61f
    public float Car_Target_Position_x = 0.0f;

    public int Car_Moving_Mode;

    private CarSettingData carSettingData;

    // Use this for initialization
    void Start()
    {
        CarMoveMaxPressure = 4000.0f;
        CarMoveMinPressure = 10.0f * 4096.0f / 750.0f; //54.61f
        Car_Moving_Mode = 1;

        loadSavedSettings();
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void Pressure_Rect_Position_Controll_Fun(bool enableflag, int level)
    {
        return;//deprecated after no longer showing the pressure bar

        Image rectImage;
        rectImage = this.Pressure_Rect.GetComponent<Image>();
        this.Pressure_Rect.SetActive(enableflag);
        //Set the position of Pressure_Rect
        Vector3 Pressure_Rect_Position = this.Pressure_Rect.transform.position;
        Pressure_Rect_Position.x = this.Car_Target_Position_x;
        this.Pressure_Rect.transform.position = Pressure_Rect_Position;


        switch (level)
        {
            case 1:
                rectImage.sprite = greenRect;
                break;
            case 2:
                rectImage.sprite = yellowRect;
                break;
            case 3:
                rectImage.sprite = redRect;
                break;
            default:
                rectImage.sprite = blackRect;

                break;
        }

    }

    /// <summary>
    /// update the car position with pressure values from PressureManager 
    /// </summary>
    /// <param name="taskFootSide"> the side of the apple</param>
    /// <param name="leftPre"></param>
    /// <param name="rightPre"></param>
    public void UpdateCarPositionsWithJointMotor(FootSide taskFootSide, float leftPre, float rightPre)
    {
        float targetposition = 0.0f;
        Vector3 LocalPosition = Car.transform.localPosition;

        //// consider both left and right foot in controling the car...
        //targetposition = (rightPre - leftPre) / CarMoveMaxPressure * FARTEST_RIGHT_POSITION;

        if (taskFootSide == FootSide.LEFT)
        {
            if (leftPre < CarMoveMinPressure || leftPre <= 0.0f)
            {
                targetposition = 0.0f;
            }
            else if (leftPre > CarMoveMaxPressure)
            {
                targetposition = FARTEST_LEFT_POSITION;
            }
            else
            {
                targetposition = (leftPre / CarMoveMaxPressure) * FARTEST_LEFT_POSITION;
            }
        }
        else if (taskFootSide == FootSide.RIGHT)
        {
            if (rightPre < CarMoveMinPressure || rightPre <= 0.0f)
            {
                targetposition = 0.0f;
            }
            else if (rightPre > CarMoveMaxPressure)
            {
                targetposition = FARTEST_RIGHT_POSITION;
            }
            else
            {
                targetposition = (rightPre / CarMoveMaxPressure) * FARTEST_RIGHT_POSITION;
            }
        }

        float distance = targetposition - LocalPosition.x;

        //foreach (WheelJoint2D Wheel_WJ2D in CarriageWheelJoints)
        //{
        //    float speed = (Mathf.Abs(distance) < 2.0f ? 0.0f : (carSettingData.WheelSpeedChangeFactor * distance));
        //    //Debug.Log("Wheel Motor Speed is " + speed);
        //    if (speed > carSettingData.WheelMaxMotorSpeed)
        //    {
        //        speed = carSettingData.WheelMaxMotorSpeed;
        //    }
        //    else if (speed < -carSettingData.WheelMaxMotorSpeed)
        //    {
        //        speed = -carSettingData.WheelMaxMotorSpeed;
        //    }
        //    JointMotor.motorSpeed = speed;
        //    JointMotor.maxMotorTorque = 10000.0f;
        //    Wheel_WJ2D.motor = JointMotor;
        //}
    }

    /// <summary>
    /// update the position of the car according to applied foot pressures
    /// </summary>
    /// <param name="taskFootSide"></param>
    /// <param name="leftPre"></param>
    /// <param name="rightPre"></param>
    public void UpdateCarPositionWithTransform(FootSide taskFootSide, float leftPre, float rightPre)
    {
        float targetposition = 0.0f;
        Vector3 LocalPosition = this.gameObject.transform.localPosition;
        //// consider both left and right foot in controling the car...
        //targetposition = (rightPre - leftPre) / CarMoveMaxPressure * FARTEST_RIGHT_POSITION;

        if (taskFootSide == FootSide.LEFT)
        {
            if (leftPre < CarMoveMinPressure || leftPre <= 0.0f)
            {
                targetposition = 0.0f;
            }
            else if (leftPre > CarMoveMaxPressure)
            {
                targetposition = FARTEST_LEFT_POSITION;
            }
            else
            {
                targetposition = (leftPre / CarMoveMaxPressure) * FARTEST_LEFT_POSITION;
            }
        }
        else if (taskFootSide == FootSide.RIGHT)
        {
            if (rightPre < CarMoveMinPressure || rightPre <= 0.0f)
            {
                targetposition = 0.0f;
            }
            else if (rightPre > CarMoveMaxPressure)
            {
                targetposition = FARTEST_RIGHT_POSITION;
            }
            else
            {
                targetposition = (rightPre / CarMoveMaxPressure) * FARTEST_RIGHT_POSITION;
            }
        }

        float distance = targetposition - LocalPosition.x;
        if (distance > 1.0f)
        {


            LocalPosition.x += 1.0f + 0.04f * Mathf.Abs(distance);
            this.LeftWheelImage.transform.Rotate(0, 0, -0.04f * Mathf.Abs(distance));
            this.RightWheelImage.transform.Rotate(0, 0, -0.04f * Mathf.Abs(distance));
        }
        else if (distance < -1.0f)
        {
            LocalPosition.x -= 1.0f + 0.04f * Mathf.Abs(distance);
            this.LeftWheelImage.transform.Rotate(0, 0, 0.04f * Mathf.Abs(distance));
            this.RightWheelImage.transform.Rotate(0, 0, 0.04f * Mathf.Abs(distance));
        }
        else
        {
            LocalPosition.x = targetposition;
            this.LeftWheelImage.transform.Rotate(0, 0, 0);
            this.RightWheelImage.transform.Rotate(0, 0, 0);
        }
        this.gameObject.transform.localPosition = LocalPosition; 
    }

    /// <summary>
    /// Middle reset fun of car
    /// </summary> when Motor.motorSpeed= -100.0f, right move; when Motor.motorSpeed= 100.0f, left move; 
    /// <returns></returns>
    public bool Car_Middleposition_Reset()
    {
        float tartget_x = 0.0f;
        float realtime_x = this.Car.transform.localPosition.x; //(-750.0f~750.0f)
        float distance = tartget_x - realtime_x;
        if (Mathf.Abs(distance) <= 10.0f)
        {
            //foreach (WheelJoint2D Wheel_WJ2D in CarriageWheelJoints)
            //{
            //    JointMotor.motorSpeed = 0.0f;
            //    JointMotor.maxMotorTorque = 10000.0f;
            //    Wheel_WJ2D.motor = JointMotor;
            //}
            //Vector3 Car_Pos = this.Car.transform.localPosition;
            //Car_Pos.x = 0.0f;
            //this.Car.transform.localPosition = Car_Pos;

            return true; //the car is reset to the right position
        }
        else
        {
            //foreach (WheelJoint2D Wheel_WJ2D in CarriageWheelJoints)
            //{
            //    JointMotor.motorSpeed = carSettingData.WheelSpeedChangeFactor * (distance);
            //    JointMotor.maxMotorTorque = 10000.0f;
            //    Wheel_WJ2D.motor = JointMotor;
            //}

            return false; //the car still needs to be reseted to the right position
        }

    }

    /// <summary>
    /// reset the car without using Joint.Motor
    /// </summary>
    /// <returns></returns>
    public bool Car_Middleposition_Reset2()
    {
        float tartget_x = 0.0f;
        float realtime_x = this.gameObject.transform.localPosition.x; //(-750.0f~750.0f)
        float distance = tartget_x - realtime_x;
        if (Mathf.Abs(distance) <= 10.0f)
        {
            Vector3 carPos = this.gameObject.transform.localPosition;
            carPos.x = tartget_x;
            this.gameObject.transform.localPosition = carPos;
            this.LeftWheelImage.transform.Rotate(0, 0, 0);
            this.RightWheelImage.transform.Rotate(0, 0, 0);
            return true; //the car is reset to the right position
        }
        else if (distance > 10.0f)
        {
            Vector3 carPos = this.gameObject.transform.localPosition;
            carPos.x += 0.04f * Mathf.Abs(distance);
            this.gameObject.transform.localPosition = carPos;
            this.LeftWheelImage.transform.Rotate(0, 0, -0.04f * Mathf.Abs(distance));
            this.RightWheelImage.transform.Rotate(0, 0, -0.04f * Mathf.Abs(distance));
            return false; //the car still needs to be reseted to the right position
        }
        else 
        {
            Vector3 carPos = this.gameObject.transform.localPosition;
            carPos.x -= 0.04f * Mathf.Abs(distance);
            this.gameObject.transform.localPosition = carPos;
            this.LeftWheelImage.transform.Rotate(0, 0, 0.04f * Mathf.Abs(distance));
            this.RightWheelImage.transform.Rotate(0, 0, 0.04f * Mathf.Abs(distance));
            return false; //the car still needs to be reseted to the right position
        }

    }

    /// <summary>
    /// disable the movement of the car and block it to a position 
    /// </summary>
    public void LockCarPosition()
    {
        //foreach (WheelJoint2D Wheel_WJ2D in CarriageWheelJoints)
        //{
        //    JointMotor.motorSpeed = 0.0f;
        //    JointMotor.maxMotorTorque = 10000.0f;
        //    Wheel_WJ2D.motor = JointMotor;
        //}
    }


    public void changeWheelMaxMotorSpeed(int speed)
    {
        if (carSettingData == null)
        {
            loadSavedSettings();
        }

        if (carSettingData != null)
        {
            if (speed > 0)
            {
                carSettingData.WheelMaxMotorSpeed = speed;
                Debug.Log("change max motor speed to " + carSettingData.WheelMaxMotorSpeed);
                carSettingData.save();
            }
        }


    }

    public void changeWheelSpeedFactor(float factor)
    {
        if (carSettingData == null)
        {
            loadSavedSettings();
        }

        if (carSettingData != null)
        {
            if (factor > 0)
            {
                carSettingData.WheelSpeedChangeFactor = factor;
                Debug.Log("change max motor factor to " + carSettingData.WheelSpeedChangeFactor);
                carSettingData.save();
            }
        }
    }


    private void loadSavedSettings()
    {
        carSettingData = CarSettingData.reload();

        if (carSettingData == null)
        {
            carSettingData = new CarSettingData();
            carSettingData.WheelMaxMotorSpeed = 1500;
            carSettingData.WheelSpeedChangeFactor = 2.0f;
            carSettingData.save();
            Debug.Log(" initialize CarSettingData successfully with WheelMaxMotorSpeed " + carSettingData.WheelMaxMotorSpeed + "  and WheelSpeedChangeFactor " + carSettingData.WheelSpeedChangeFactor);
        }
        else
        {
            Debug.Log(" reload CarSettingData successfully with WheelMaxMotorSpeed " + carSettingData.WheelMaxMotorSpeed + "  and WheelSpeedChangeFactor " + carSettingData.WheelSpeedChangeFactor);
        }

        if (SpeedValue != null)
        {
            SpeedValue.text = carSettingData.WheelMaxMotorSpeed.ToString();
        }
        if (FactorValue != null)
        {
            FactorValue.text = carSettingData.WheelSpeedChangeFactor.ToString();
        }

        if (MaxSpeedSlider != null)
        {
            MaxSpeedSlider.value = carSettingData.WheelMaxMotorSpeed;
        }

        if (SpeedFactorSlider != null)
        {
            SpeedFactorSlider.value = carSettingData.WheelSpeedChangeFactor;
        }
    }


    public GameObject SettingPanel;
    public Slider MaxSpeedSlider;
    public Slider SpeedFactorSlider;
    public Text SpeedValue;
    public Text FactorValue;

    public void enableSettingPanel()
    {
        SettingPanel.SetActive(true);
    }

    public void disableSettingPanel()
    {
        SettingPanel.SetActive(false);
    }

    public void OnSaveSettingButtonClicked()
    {
        float factor = SpeedFactorSlider.value;
        float speed = MaxSpeedSlider.value;
        changeWheelMaxMotorSpeed((int)speed);
        changeWheelSpeedFactor(factor);

        disableSettingPanel();
    }

    public void OnSpeedSliderValueChanged()
    {
        SpeedValue.text = MaxSpeedSlider.value.ToString();
    }

    public void OnSpeedFactorSliderValueChanged()
    {
        FactorValue.text = SpeedFactorSlider.value.ToString();
    }
}
