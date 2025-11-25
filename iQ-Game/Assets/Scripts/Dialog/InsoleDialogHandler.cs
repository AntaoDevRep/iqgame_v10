using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InsoleDialogHandler : MonoBehaviour
{
    public GameObject dialog;
    public GameObject leftInsoleBatteryAlarm;
    public GameObject rightInsoleBatteryAlarm;
    public GameObject bothInsolesBatteryAlarm;
    public GameObject afterBatteryChangedView;
    private bool batteryCheckingIgnored = false;
    private const float LowBatteryValue = 3.4f;

    private bool batteryIsLow = false;


    // Use this for initialization
    void Start()
    {
        insoleDialogHandlerInit();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public Text Timertext;
    

    public void gameResumeAfterSeconds(int delay)
    {
        if (dialog != null)
        {
            dialog.SetActive(true);
        }
        StartCoroutine(resumeAfterSeconds(delay));
    }

    private IEnumerator resumeAfterSeconds(int resumetime)
    {
        Time.timeScale = 0.0001f;
        float pauseEndTime = Time.realtimeSinceStartup + resumetime; // 10 + 4 = 13

        float number3 = Time.realtimeSinceStartup + 1; // 10 + 1 = 11
        float number2 = Time.realtimeSinceStartup + 2; // 10 + 2 = 12
        float number1 = Time.realtimeSinceStartup + 3; // 10 + 3 = 13

        while (Time.realtimeSinceStartup < pauseEndTime) // 10 < 13
        {
            if (Time.realtimeSinceStartup <= number3 && Timertext != null)      // 10 < 11
                Timertext.text = "3";
            else if (Time.realtimeSinceStartup <= number2 && Timertext != null) // 11 < 12
                Timertext.text = "2";
            else if (Time.realtimeSinceStartup <= number1 && Timertext != null) // 12 < 13
                Timertext.text = "1";
            yield return null;
        }
        if (dialog != null)
        {
            dialog.SetActive(false);
        }
        Time.timeScale = 1;
    }






    private void insoleDialogHandlerInit()
    {
        batteryIsLow = false;
        batteryCheckingIgnored = false;
        if (dialog != null)
        {
            dialog.SetActive(false);
        }
        if (leftInsoleBatteryAlarm != null)
        {
            leftInsoleBatteryAlarm.SetActive(false);
        }
        if (rightInsoleBatteryAlarm != null)
        {
            rightInsoleBatteryAlarm.SetActive(false);
        }
        if (bothInsolesBatteryAlarm != null)
        {
            bothInsolesBatteryAlarm.SetActive(false);
        }
        if (afterBatteryChangedView != null)
        {
            afterBatteryChangedView.SetActive(false);
        }
    }

    public bool checkBatteryLevel(float leftBattery, float rightBattery)
    {
        if (batteryIsLow)
        {
            // stop checking the again and display the information
            Debug.Log("Battery level is low, wait for change the battery...");
            return false;
        } else
        {
            if (batteryCheckingIgnored)
            {
                if (leftBattery >= LowBatteryValue && rightBattery >= LowBatteryValue)
                {
                    batteryCheckingIgnored = false;
                    batteryIsLow = false;
                }
                return true;
            }
            else
            {
                if (leftBattery < LowBatteryValue && rightBattery < LowBatteryValue)
                {
                    Debug.Log("Critical battery level: (L) " + leftBattery + " (R) " + rightBattery);
                    diplayCriticalBatteryLevelDialog(BatterySide.BOTH);
                    batteryIsLow = true;
                    Time.timeScale = 0.0f;
                    return false;
                }
                else if (rightBattery < LowBatteryValue)
                {
                    Debug.Log("Critical battery level: (R) " + rightBattery);
                    diplayCriticalBatteryLevelDialog(BatterySide.RIGHT);
                    batteryIsLow = true;
                    Time.timeScale = 0.0f;
                    return false;
                }
                else if (leftBattery < LowBatteryValue)
                {
                    Debug.Log("Critical battery level: (L) " + leftBattery);
                    diplayCriticalBatteryLevelDialog(BatterySide.LEFT);
                    batteryIsLow = true;
                    Time.timeScale = 0.0f;
                    return false;
                }
                else
                {
                    closeCriticalBatteryLevelDialog();
                    batteryIsLow = false;
                    //Debug.Log("Good battery level: (L) " + leftBattery + "  (R) "+ rightBattery);
                    return true;
                }
            }
        }

        
    }
    private void diplayCriticalBatteryLevelDialog(BatterySide battery)
    {
        dialog.SetActive(true);
        switch (battery)
        {
            case BatterySide.LEFT:
                leftInsoleBatteryAlarm.SetActive(true);
                rightInsoleBatteryAlarm.SetActive(false);
                bothInsolesBatteryAlarm.SetActive(false);
                break;
            case BatterySide.RIGHT:
                leftInsoleBatteryAlarm.SetActive(false);
                rightInsoleBatteryAlarm.SetActive(true);
                bothInsolesBatteryAlarm.SetActive(false);
                break;
            case BatterySide.BOTH:
                leftInsoleBatteryAlarm.SetActive(false);
                rightInsoleBatteryAlarm.SetActive(false);
                bothInsolesBatteryAlarm.SetActive(true);
                break;
        }
    }
    private void closeCriticalBatteryLevelDialog()
    {
        dialog.SetActive(false);
    }

    private void showAfterBatteryChangedView()
    {
        if (afterBatteryChangedView != null)
        {
            afterBatteryChangedView.SetActive(true);
        }
    }

    public void batteryAlarmOkButton()
    {
        //closeCriticalBatteryLevelDialog();
        showAfterBatteryChangedView();
    }

    public void ignorebatteryAlarmButton()
    {
        closeCriticalBatteryLevelDialog();
        batteryCheckingIgnored = true;
        batteryIsLow = false;
        Time.timeScale = 1.0f;
        Debug.Log("battery alarm is ignored");
    }

    public void refershBatteryButton()
    {
        if (afterBatteryChangedView != null)
        {
            afterBatteryChangedView.SetActive(false);
        }
        closeCriticalBatteryLevelDialog();
        batteryCheckingIgnored = false;
        batteryIsLow = false;
        Time.timeScale = 1.0f;
        Debug.Log("refresh the battery ....");
    }
}

public enum BatterySide
{
    LEFT,
    RIGHT,
    BOTH
}
