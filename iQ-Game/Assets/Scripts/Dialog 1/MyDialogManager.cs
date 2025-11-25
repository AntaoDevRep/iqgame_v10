using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyDialogManager : MonoBehaviour
{
    public GameObject Dialog;
    public Text Headline;
    public Text Message;
    public Button PositiveButton;
    public Button NegativeButton;
    public Image ProgressCircle;

    // Start is called before the first frame update
    void Start()
    {
        if (Dialog != null)
        {
            Dialog.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowDialog(int dialogId, string headline, string message, string positiveStr, string negativeStr, IMyDialogCallback dialogCallback)
    {
        if (Dialog != null)
        {
            Dialog.SetActive(true);
        }

        if (Headline != null)
        {
            Headline.text = headline;
        }

        if (Message != null)
        {
            Message.text = message;
        }

        if (positiveStr != null)
        {
            if (positiveStr == null || positiveStr == "")
            {
                PositiveButton.gameObject.SetActive(false);
            } else
            {
                PositiveButton.gameObject.SetActive(true);
                PositiveButton.GetComponentInChildren<Text>().text = positiveStr;
                PositiveButton.onClick.AddListener(() => {
                    if (Dialog != null)
                    {
                        Dialog.SetActive(false);
                    }
                    if (dialogCallback != null)
                    {
                        dialogCallback.OnDialogPositiveButtonClicked(dialogId);
                    }
                });
            }
        }

        if (negativeStr != null)
        {
            if (negativeStr == null || negativeStr == "")
            {
                NegativeButton.gameObject.SetActive(false);
            }
            else
            {
                NegativeButton.gameObject.SetActive(true);
                NegativeButton.GetComponentInChildren<Text>().text = negativeStr;
                NegativeButton.onClick.AddListener(() => {
                    if (Dialog != null)
                    {
                        Dialog.SetActive(false);
                    }
                    if (dialogCallback != null)
                    {
                        dialogCallback.OnDialogNegativeButtonClicked(dialogId);
                    }
                });
            }
        }

        if (ProgressCircle != null)
        {
            ProgressCircle.gameObject.SetActive(false);
        }
    }


    public void ShowProgress(string headline, string message)
    {
        if (Dialog != null)
        {
            Dialog.SetActive(true);
        }

        if (Headline != null)
        {
            Headline.text = headline;
        }

        if (Message != null)
        {
            Message.text = message;
        }

        if (ProgressCircle != null)
        {
            ProgressCircle.gameObject.SetActive(true);
            ProgressCircle.gameObject.transform.Rotate(0, 0, -Time.time*0.003f);
        }

        PositiveButton.gameObject.SetActive(false);
        NegativeButton.gameObject.SetActive(false);
    }

    public void CloseProgress()
    {
        if (ProgressCircle != null)
        {
            ProgressCircle.gameObject.SetActive(false);
        }
        if (Dialog != null)
        {
            Dialog.SetActive(false);
        }
    }

    private int toastDuration;
    public void ShowToast(string headline, string message, int duration)
    {
        toastDuration = duration;
        if (Dialog != null)
        {
            Dialog.SetActive(true);
        }

        if (Headline != null)
        {
            Headline.text = headline;
        }

        if (Message != null)
        {
            Message.text = message;
        }

        if (ProgressCircle != null)
        {
            ProgressCircle.gameObject.SetActive(false);
        }

        PositiveButton.gameObject.SetActive(false);
        NegativeButton.gameObject.SetActive(false);

        StartCoroutine(Wait());
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(toastDuration);
        if (Dialog != null)
        {
            Dialog.SetActive(false);
        }
    }

}

public interface IMyDialogCallback
{
    void OnDialogPositiveButtonClicked(int dialogId);
    void OnDialogNegativeButtonClicked(int dialogId);

}

