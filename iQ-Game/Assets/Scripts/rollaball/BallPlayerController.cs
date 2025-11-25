using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallPlayerController : RABMainAppElement {
    private string PICK_UP_TAG = "pick up";
    private Rigidbody rd;
    private int score;
    private Console console;

    public float speed;
    public int pickUpsNum;

    public Text scoreText;
    public Text winText;
    public Dropdown consolesDropdown;
    public Slider speedSlider;

    // Use this for initialization
    void Start () {
        rd = GetComponent<Rigidbody>();
        score = 0;
        scoreText.text = "Score " + score;
        winText.text = "";
        speedSlider.value = speed;
        console = Console.INSOLE;
    }
	
	void FixedUpdate () {
        UpdatePlayerMovement();
    }


    private void UpdatePlayerMovement()
    {
        float moveHorizontal = 0.0f;
        float moveVertical = 0.0f;


        switch (console)
        {
            case Console.ACCELERATION:
                moveHorizontal = Input.acceleration.x;
                moveVertical = Input.acceleration.y;
                //winText.text = "x: " + Input.acceleration.x.ToString("0.0") + "  y: " + Input.acceleration.y.ToString("0.0") + "  z: " + Input.acceleration.z.ToString("0.0");
                break;

            case Console.KEYBOARD:
                moveHorizontal = Input.GetAxis("Horizontal");
                moveVertical = Input.GetAxis("Vertical");
                break;

            case Console.INSOLE:
                moveHorizontal = Mathf.Cos(45.0f) * (RabMainApp.RabModel.FootAreas_InputData.RightFront_InputValue +
                    RabMainApp.RabModel.FootAreas_InputData.RightBack_InputValue -
                    RabMainApp.RabModel.FootAreas_InputData.LeftFront_InputValue -
                    RabMainApp.RabModel.FootAreas_InputData.LeftBack_InputValue);
                moveVertical = Mathf.Sin(45.0f) * (RabMainApp.RabModel.FootAreas_InputData.RightFront_InputValue +
                    RabMainApp.RabModel.FootAreas_InputData.LeftFront_InputValue -
                    RabMainApp.RabModel.FootAreas_InputData.RightBack_InputValue -
                    RabMainApp.RabModel.FootAreas_InputData.LeftBack_InputValue);
                //winText.text = "LF: " + RabMainApp.RabModel.FootAreas_InputData.LeftFront_InputValue.ToString("0.0") + "\n" +
                //    "RF: " + RabMainApp.RabModel.FootAreas_InputData.RightFront_InputValue.ToString("0.0") + "\n" +
                //    "LB: " + RabMainApp.RabModel.FootAreas_InputData.LeftBack_InputValue.ToString("0.0") + "\n" +
                //    "RB: " + RabMainApp.RabModel.FootAreas_InputData.RightBack_InputValue.ToString("0.0") + "\n" +
                //    "hor: " + moveHorizontal + "\n" +
                //    "ver: " + moveVertical + "\n";
                break;

            default:
                Debug.LogError("Wrong value of consoles dropdown ");
                break;
        }

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
        rd.AddForce(movement * speed);
    }

    private void moveBallByInsole(FootAreasInputData inputData)
    {
        float moveHorizontal = Mathf.Cos(45.0f) * (inputData.RightFront_InputValue *  + inputData.RightBack_InputValue - inputData.LeftFront_InputValue  - inputData.LeftBack_InputValue );
        float moveVertical = Mathf.Sin(45.0f) * (inputData.RightFront_InputValue * +inputData.LeftFront_InputValue - inputData.RightBack_InputValue - inputData.LeftBack_InputValue);

    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PICK_UP_TAG))
        {
            other.gameObject.SetActive(false);
            score++;
            scoreText.text = "Score " + score;

            if (score >= pickUpsNum)
            {
                winText.text = "Herzliche Glückwunsch";
            }
        }
    }

    public void onSpeedSliderValueChanged()
    {
        speed = speedSlider.value;
    }

    public void onConsolesDropdownValueChanged()
    {
        switch (consolesDropdown.value)
        {
            case 0:
                console = Console.ACCELERATION;
                speed = 30.0f;
                speedSlider.value = speed;
                break;
            case 1:
                console = Console.KEYBOARD;
                speed = 10.0f;
                speedSlider.value = speed;
                break;
            case 2:
                console = Console.INSOLE;
                speed = 10.0f;
                speedSlider.value = speed;
                break;
            default:
                Debug.LogError("Wrong value of consoles dropdown ");
                break;
        }
    }

    public enum Console
    {
        ACCELERATION,
        KEYBOARD,
        INSOLE
    }

}
