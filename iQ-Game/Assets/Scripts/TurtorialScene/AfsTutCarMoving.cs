using UnityEngine;

public class AfsTutCarMoving : MonoBehaviour
{
    public WheelJoint2D[] Wheel_WJ2Ds;
    JointMotor2D Motor = new JointMotor2D();

    public float leftMoveTime = 0.0f;
    public float leftResetTime = 0.0f;
    public float rightMoveTime = 0.0f;
    public float rightResetTime = 0.0f;
    public float catchSpeed = 100.0f;
    public float resetSpeed = 150.0f;

    public float waitedTime = 0.0f;

    public int step = 0;
    // Use this for initialization
    void Start()
    {
        Wheel_WJ2Ds = this.gameObject.GetComponentsInChildren<WheelJoint2D>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (step)
        {
            case 0:
                if (waitedTime < leftMoveTime)
                {
                    waitedTime += Time.deltaTime;
                    setCarSpeed(catchSpeed);
                }
                else
                {
                    waitedTime = 0.0f;
                    step = 1;
                }
                break;
            case 1:
                if (waitedTime < leftResetTime)
                {
                    waitedTime += Time.deltaTime;
                    setCarSpeed(-resetSpeed);
                }
                else
                {
                    waitedTime = 0.0f;
                    step = 2;
                }
                break;
            case 2:
                if (waitedTime < rightMoveTime)
                {
                    waitedTime += Time.deltaTime;
                    setCarSpeed(-catchSpeed);
                }
                else
                {
                    waitedTime = 0.0f;
                    step = 3;
                }
                break;
            case 3:
                if (waitedTime < rightResetTime)
                {
                    waitedTime += Time.deltaTime;
                    setCarSpeed(resetSpeed);
                }
                else
                {
                    waitedTime = 0.0f;
                    step = 0;
                }
                break;
            case 4:
                break;
        }
    }

    private void setCarSpeed(float speed)
    {
        foreach (WheelJoint2D Wheel_WJ2D in Wheel_WJ2Ds)
        {
            Motor.motorSpeed = speed;
            Motor.maxMotorTorque = 10000.0f;
            Wheel_WJ2D.motor = Motor;
        }
    }
}
