using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BfsPracticeInfoPointTrigger : BFS_Element
{
    public BfsPracticeController BfsPracticeController;
    public BfsPracticeStep step;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        BfsPracticeController.OnBalloonTriggerInEdgeBox((int)step);
    }
}
