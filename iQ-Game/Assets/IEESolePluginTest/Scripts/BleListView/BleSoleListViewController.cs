using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BleSoleListViewController : MonoBehaviour
{

    [Header("List that contans the data")]
    public List<IeeSole> SoleList;
    [Header("Gameobject of the list view")]
    public GameObject ScrollListView;
    [Header("Content view for a list item")]
    public GameObject ScrollContentView;
    [Header("Instance of the list item")]
    public GameObject ListItem;
    [Header("A text field to be displayed if no data was found")]
    public Text NoDataFoundText;

    public IBleSoleListViewCallback Callback;

    // Start is called before the first frame update
    void Start()
    {
        Init();
        //ShowDataOnList();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Init()
    {
        SoleList = new List<IeeSole>();
        RemoveAllData();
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
    public void SetListData(List<IeeSole> stringList)
    {
        RemoveAllData();
        if (stringList == null)
        {
            Debug.LogError("null string list...");
        }
        else
        {
            this.SoleList = stringList;
        }
    }

    private void RemoveAllData()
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

    public void SetCallback(IBleSoleListViewCallback bleSoleListViewCallback)
    {
        this.Callback = bleSoleListViewCallback;
    }

    /**
     * Show the data set on the list view
     */
    public void ShowDataOnList()
    {
        if (this.SoleList == null || this.SoleList.Count == 0)
        {
            NoDataFoundText.gameObject.SetActive(true);
        }
        else
        {
            NoDataFoundText.gameObject.SetActive(false);

            RectTransform rt = (RectTransform)ScrollContentView.transform;
            foreach (IeeSole sole in SoleList)
            {
                GameObject newItem = (GameObject)Instantiate(ListItem);
                newItem.transform.SetParent(ScrollContentView.transform);
                newItem.transform.localScale = new Vector3(1, 1, 1);
                newItem.transform.localPosition = new Vector3(0, 0, 0);
                BleSoleListItemController itemController = newItem.GetComponentInChildren<BleSoleListItemController>();
                itemController.initView(sole, this.Callback);
            }
        }
    }
}
