using System.Collections.Generic;
using UnityEngine;

public class BfsTutController : MonoBehaviour
{
    public List<float> stepsDurationSet = new List<float>();
    public List<GameObject> stepsHeadlineSet = new List<GameObject>();
    public List<GameObject> stepsTextSet = new List<GameObject>();
    public List<GameObject> stepsAnimationsSet = new List<GameObject>();
    public string[] stepsAnimationsName = { "Bfs Tut1 Animation", "Bfs Tut2 Animation", "Bfs Tut3 Animation", "Bfs Tut4 Animation" };

    public int step = 0;
    public float stepWaitingTime = 0.0f;


    // Use this for initialization
    void Start()
    {
        initVariables();
        setStepText(step);
        setHeadlineText(step);
        setAnimations(step);
    }

    // Update is called once per frame
    void Update()
    {
        stepUpdate();
    }

    private void initVariables()
    {
        step = 0;
        stepWaitingTime = 0.0f;

    }

    private void stepUpdate()
    {
        if (step >= stepsDurationSet.Count)
        {
            step = 0;
            stepWaitingTime = 0.0f;
            setStepText(step);
            setHeadlineText(step);
            setAnimations(step);
        }
        else
        {
            if (stepWaitingTime < stepsDurationSet[step])
            {
                stepWaitingTime += Time.deltaTime;
            }
            else
            {
                step++;
                if (step >= 0 && step < stepsDurationSet.Count)
                {
                    stepWaitingTime = 0.0f;
                    setStepText(step);
                    setHeadlineText(step);
                    setAnimations(step);
                }
            }
        }
    }

    private void setStepText(int step)
    {
        if (step >= 0 && step < stepsDurationSet.Count)
        {
            if (stepsTextSet == null || stepsTextSet.Count != stepsDurationSet.Count)
            {
                //Debug.LogError("wrong setting of stepsTextSet.");
            }
            else
            {
                foreach (GameObject text in stepsTextSet)
                {
                    if (stepsTextSet.IndexOf(text) == step)
                    {
                        text.SetActive(true);
                    }
                    else
                    {
                        text.SetActive(false);
                    }
                }
            }

        }
        else
        {
            //Debug.LogError("wrong input parameter: step->" + step);
        }
    }

    private void setHeadlineText(int step)
    {
        if (step >= 0 && step < stepsDurationSet.Count)
        {
            if (stepsHeadlineSet == null || stepsHeadlineSet.Count != stepsDurationSet.Count)
            {
                //Debug.LogError("wrong setting of stepsHeadlineSet.");
            }
            else
            {
                foreach (GameObject text in stepsHeadlineSet)
                {
                    if (stepsHeadlineSet.IndexOf(text) == step)
                    {
                        text.SetActive(true);
                    }
                    else
                    {
                        text.SetActive(false);
                    }
                }
            }

        }
        else
        {
            //Debug.LogError("wrong input parameter: step->" + step);
        }
    }

    private void setAnimations(int step)
    {
        if (step >= 0 && step < stepsDurationSet.Count)
        {
            if (stepsAnimationsSet == null || stepsAnimationsSet.Count != stepsDurationSet.Count)
            {
                //Debug.LogError("wrong setting of stepsAnimationsSet.");
            }
            else
            {
                foreach (GameObject text in stepsAnimationsSet)
                {
                    if (stepsAnimationsSet.IndexOf(text) == step)
                    {
                        text.SetActive(true);
                    }
                    else
                    {
                        text.SetActive(false);
                    }
                }
            }

        }
        else
        {
            //Debug.LogError("wrong input parameter: step->" + step);
        }
    }

    public void setSubStep(int currentStep, float waittedTime)
    {
        if (step >= 0 && step < stepsDurationSet.Count)
        {
            step = currentStep;
            setStepText(step);
            setHeadlineText(step);
            setAnimations(step);
            //set the audio progress
            AudioSource audio = stepsTextSet[step].gameObject.GetComponent<AudioSource>();
            audio.PlayScheduled(waittedTime);
            //set the animation progress
            Animator ani = stepsAnimationsSet[step].gameObject.GetComponent<Animator>();
            ani.playbackTime = waittedTime;
        }
        else
        {
            //Debug.LogError("wrong parameter in " + this.name.ToString());
        }
    }


}
