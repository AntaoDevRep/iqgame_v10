using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AfsPracticeColliderTrigger : MonoBehaviour
{
    public AfsPracticeController PracticeController;
    private bool Triggered = false;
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
        if (!Triggered)
        {
            PracticeController.OnEdgeColliderTriggered(this.gameObject.name);
            Triggered = true;
        } else
        {
            Debug.Log(this.gameObject.name + " has been already triggered, ignore this!");
        }
    }
}
