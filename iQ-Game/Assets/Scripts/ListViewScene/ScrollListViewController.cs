using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollListViewController : MonoBehaviour
{
    [Header("List that contans the data")]
    public List<string> StringList;
    [Header("Gameobject of the list view")]
    public GameObject ScrollListView;
    [Header("Content view for a list item")]
    public GameObject ScrollContentView;
    [Header("Instance of the list item")]
    public GameObject ListItem;
    [Header("A text field to be displayed if no data was found")]
    public Text NoDataFoundText;

    public ScrollListViewCallback Callback;

    // Start is called before the first frame update
    void Start()
    {
        //InitListData();
        //ShowDataOnList();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void InitListData()
    {

    }

    /**
     * Set the list view Enable/Diable
    */
    public void SetListView(bool enable)
    {
        if (ScrollListView != null)
        {
            ScrollListView.SetActive(enable);
        }
    }

    /**
     * Set the data set of the list view
     */
    public void SetListData(List<string> stringList)
    {
       if (stringList == null)
        {
            Debug.LogError("null string list...");
        } else
        {
            this.StringList = stringList;
        }
    }

    public void RemoveAllData()
    {
        if (this.ScrollContentView == null)
        {
            Debug.LogError("null ScrollContentView...");
        }
        else
        {
            foreach (Transform child in ScrollContentView.transform)
            {
                GameObject.Destroy(child.gameObject);
            }
        }
    }

    public void SetCallback(ScrollListViewCallback scrollListViewCallback)
    {
        this.Callback = scrollListViewCallback;
    }

    /**
     * Show the data set on the list view
     */
    public void ShowDataOnList()
    {
        if (this.StringList == null || this.StringList.Count == 0)
        {
            NoDataFoundText.gameObject.SetActive(true);
        }
        else
        {
            NoDataFoundText.gameObject.SetActive(false);

            RectTransform rt = (RectTransform)ScrollContentView.transform;
            foreach(string value in StringList)
            {
                GameObject newItem = (GameObject)Instantiate(ListItem);
                newItem.transform.SetParent(ScrollContentView.transform);
                newItem.transform.localScale = new Vector3(1, 1, 1);
                newItem.transform.localPosition = new Vector3(0, 0, 0);
                Text textItem = newItem.GetComponentInChildren<Text>();
                if (textItem != null)
                {
                    textItem.text = value;
                }

                Button buttonItem = newItem.GetComponentInChildren<Button>();
                if (buttonItem != null)
                {
                    buttonItem.GetComponentInChildren<Text>().text = value;
                    buttonItem.onClick.AddListener(() =>
                    {
                        Debug.Log("button was clicked " + value);
                        if (Callback != null)
                        {
                            Callback.onButtonClicked(this.StringList.IndexOf(value));
                        }
                    });
                }
            }
        }
    }


}
