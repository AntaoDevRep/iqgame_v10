using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BleSoleListItemController : MonoBehaviour
{
    public Toggle SelectToggle;
    public Text NameText;
    public Text MacText;
    public Text SideText;
    public Button AreaButton;
    public IBleSoleListViewCallback callback;
    private IeeSole sole;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void initView(IeeSole ieeSole, IBleSoleListViewCallback bleSoleListViewCallback)
    {
        Debug.Log(" add a device to the BleSoleListView  " + ieeSole.name + " " + ieeSole.mac);
        this.sole = ieeSole;
        this.callback = bleSoleListViewCallback;
        if (SelectToggle != null)
        {
            SelectToggle.onValueChanged.AddListener((bool isOn) =>
            {
                Debug.Log("SelectToggle was  " + (isOn ? "selected   " : "unselected   ") + this.sole.mac);
                if (this.callback != null)
                {
                    this.callback.OnSelectToggleStatusChanged(this.sole, isOn);
                }
            });
        }

        if (NameText != null)
        {
            NameText.text = this.sole.name;
        }

        if (MacText != null)
        {
            MacText.text = this.sole.mac;
        }

        if (SideText != null)
        {
            SideText.text = this.sole.side.ToString();
        }

        if (AreaButton != null)
        {
            AreaButton.onClick.AddListener(() =>
            {
                SelectToggle.isOn = !SelectToggle.isOn;
                Debug.Log("SelectToggle was  " + (SelectToggle.isOn ? "selected   " : "unselected   ") + this.sole.mac);
            });
        }
    }

}
