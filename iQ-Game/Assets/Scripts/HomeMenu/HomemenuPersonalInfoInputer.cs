using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomemenuPersonalInfoInputer : HomemenuApplicationElement, IWebRequestCallback, IMyDialogCallback, ScrollListViewCallback
{
    public TMP_InputField AgeInputField;
    public TMP_InputField WeightInputField;
    public TMP_InputField HeightInputField;
    public TMP_InputField ShoeSizeInputField;

    public Toggle GenderToggle1;
    public Toggle GenderToggle2;
    public Toggle GenderToggle3;

    public Text GenderInputErrorReminder;
    public Text AgeInputErrorReminder;
    public Text WeightInputErrorReminder;
    public Text HeightInputErrorReminder;
    public Text ShoesizeInputErrorReminder;

    public string gender;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Init()
    {

    }

    public void OnGenderFemaleTogglesChanged(bool value)
    {
        if (value)
        {
            gender = "female";
        }
        GenderInputErrorReminder.gameObject.SetActive(false);
    }

    public void OnGenderMaleTogglesChanged(bool value)
    {
        if (value)
        {
            gender = "male";
        }
        GenderInputErrorReminder.gameObject.SetActive(false);
    }

    public void OnGenderOthersTogglesChanged(bool value)
    {
        if (value)
        {
            gender = "other";
        }
        GenderInputErrorReminder.gameObject.SetActive(false);
    }

    public void OnAgeInputChanged()
    {
        AgeInputErrorReminder.gameObject.SetActive(false);
    }
    public void OnWeightInputChanged()
    {
        WeightInputErrorReminder.gameObject.SetActive(false);
    }

    public void OnHeightInputChanged()
    {
        HeightInputErrorReminder.gameObject.SetActive(false);
    }

    public void OnShoeSizeInputChanged()
    {
        ShoesizeInputErrorReminder.gameObject.SetActive(false);
    }

    public void OnNextStepButtonClicked()
    {
        bool gender_ok = false;
        if (GenderToggle1.isOn || GenderToggle2.isOn || GenderToggle3.isOn)
        {
            gender_ok = true;
        }

        bool age_ok = false;
        if (AgeInputField.text != null && AgeInputField.text != "")
        {
            int age_value = Convert.ToInt32(AgeInputField.text);
            if (age_value >= 0 && age_value < 200)
            {
                age_ok = true;
            }
        }

        bool weight_ok = false;
        if (WeightInputField.text != null && WeightInputField.text != "")
        {
            decimal weight_value = Convert.ToDecimal(WeightInputField.text);
            if (weight_value >= 0 && weight_value < 400)
            {
                weight_ok = true;
            }
        }

        bool height_ok = false;
        if (HeightInputField.text != null && HeightInputField.text != "")
        {
            decimal height_value = Convert.ToDecimal(HeightInputField.text);
            if (height_value >= 0 && height_value < 300)
            {
                height_ok = true;
            }
        }

        bool shoesize_ok = false;
        if (ShoeSizeInputField.text != null && ShoeSizeInputField.text != "")
        {
            int shoesize_value = Convert.ToInt32(ShoeSizeInputField.text);
            if (shoesize_value >= 10 && shoesize_value < 50)
            {
                shoesize_ok = true;
            }
        }
        GenderInputErrorReminder.gameObject.SetActive(!gender_ok);
        AgeInputErrorReminder.gameObject.SetActive(!age_ok);
        WeightInputErrorReminder.gameObject.SetActive(!weight_ok);
        HeightInputErrorReminder.gameObject.SetActive(!height_ok);
        ShoesizeInputErrorReminder.gameObject.SetActive(!shoesize_ok);
        Debug.Log("Gender:" + gender + " Age:" + AgeInputField.text + " Weight:" + WeightInputField.text + " Height:" + HeightInputField.text + " Shoesize:" + ShoeSizeInputField.text);

        if (gender_ok&& age_ok&& weight_ok&& height_ok&& shoesize_ok)
        {            
            // save personal data to game data container
            if (HomemenuApp.Model.Gamedatacontainer.Userdata != null)
            {
                HomemenuApp.Model.Gamedatacontainer.Userdata.Gender = gender;
                HomemenuApp.Model.Gamedatacontainer.Userdata.Age = AgeInputField.text;
                HomemenuApp.Model.Gamedatacontainer.Userdata.Weight = WeightInputField.text;
                HomemenuApp.Model.Gamedatacontainer.Userdata.Height = HeightInputField.text;
                HomemenuApp.Model.Gamedatacontainer.Userdata.Shoesize = ShoeSizeInputField.text;
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnNextStepButtonClicked()/" + "HomemenuApp.Model.Gamedatacontainer.Userdata is null");
            }

            HomemenuApp.Model.SaveUserInputs();
            HomemenuApp.Model.saveTesterData();

            if (HomemenuApp.Model.Gamedatacontainer.GameData !=null)
            {
                if (HomemenuApp.Model.Gamedatacontainer.GameData.isStandardCalibrationEnabled())
                {
                    // show the fault calibration thresholds and go to next scene directly
                    HomemenuApp.View.EnablePanel(HomemenuView.THIRD_PANEL);
                }
                else
                {
                    // inform the user to calibrate the insole before playing games
                    HomemenuApp.View.EnablePanel(HomemenuView.SECOND_PANEL);
                }
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnNextStepButtonClicked()/" + "HomemenuApp.Model.Gamedatacontainer.GameData is null");
            }
        }
    }

    public void onButtonClicked(int position)
    {
        throw new System.NotImplementedException();
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        throw new System.NotImplementedException();
    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        throw new System.NotImplementedException();
    }

    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        throw new System.NotImplementedException();
    }

    public void OnServerReachable()
    {
        throw new System.NotImplementedException();
    }

    public void OnServerUnreachable(long responseCode, string error)
    {
        throw new System.NotImplementedException();
    }


   
}
