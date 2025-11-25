using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AfsPractice6Controller : AfsPracticeStepController, AfsPracticeAppleCallback, IPracticeStepControllerCallback
{
    public AfsPracticeController PracticeController;
    public List<GameObject> Apples;
    public int CurrentFallingApple = 0;

    // Start is called before the first frame update
    void Start()
    {
        this.practiceStepControllerCallback = this;


    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartAppleFalling()
    {
        WaitForNextApple();
    }

    private void WaitForNextApple()
    {
        StartCoroutine(delay(2));
    }

    IEnumerator delay(int seconds)
    {
        Debug.Log("start to wait for ... " + seconds + " for apple " + CurrentFallingApple);
        yield return new WaitForSeconds(seconds);
        Debug.Log("apple falls... " + CurrentFallingApple);
        Apples[CurrentFallingApple].GetComponentInChildren<AfsPracticeApple>().ActivateApple(this);


        if (Apples != null && Apples.Count > 0 && CurrentFallingApple < Apples.Count)
        {
            Debug.Log("apple falls... " + CurrentFallingApple);
            Apples[CurrentFallingApple].GetComponentInChildren<AfsPracticeApple>().ActivateApple(this);
            TaskFootSide = GetFootSide();

        }
        else
        {
            Debug.Log("all apples falled down... ");
        }
    }

    public void OnAppleFalled(GameObject apple)
    {
        Destroy(apple, 0.5f);
        CurrentFallingApple++;
        if (Apples != null && Apples.Count > 0 && CurrentFallingApple < Apples.Count)
        {
            WaitForNextApple();
        }
        else
        {
            Debug.Log("all apples falled down... ");
            PracticeController.OnAllApplesFalled();
        }
    }

    public FootSide GetFootSide()
    {
        if (CurrentFallingApple == 0 || CurrentFallingApple == 2)
        {
            return FootSide.RIGHT;
        } else
        {
            return FootSide.LEFT;
        }
    }

    /// <summary>
    /// Callback function of the AfsPracticeStepController basic class
    /// this method will be called when a new practice step is started
    /// </summary>
    public void OnPracticeStarted()
    {
        Debug.Log(this.gameObject.name + " step started ... ");
    }

    /// <summary>
    /// Callback function of the AfsPracticeStepController basic class
    /// this method will be called when a practice step audio has been played ...
    /// </summary>
    public void OnPracticeInfoUnderstood()
    {
        Debug.Log(this.gameObject.name + " practice understood ... ");

        StartAppleFalling();
    }
}
