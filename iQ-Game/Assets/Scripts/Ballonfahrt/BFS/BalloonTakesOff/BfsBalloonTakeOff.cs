using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BfsBalloonTakeOff : BFS_Element
{
    public GameObject UseLeftFootPanel;
    public GameObject UseRightFootPanel;



    // Start is called before the first frame update
    void Start()
    {
        OnEnable();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnEnable()
    {
        if (BfsApp.Controller.ControlFootArea == Score.FootArea.LM)
        {
            UseLeftFootPanel.SetActive(true);
            UseRightFootPanel.SetActive(false);
        } else if (BfsApp.Controller.ControlFootArea == Score.FootArea.RM)
        {
            UseLeftFootPanel.SetActive(false);
            UseRightFootPanel.SetActive(true);
        }
    }
}
