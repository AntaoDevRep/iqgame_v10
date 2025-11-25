using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BfsPracticeEdgeBox : MonoBehaviour
{
    public BfsPracticeStep step;

    public BfsPracticeController bfsPracticeController;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        bfsPracticeController.OnBalloonCollisedWithEdgesEntered(this.gameObject.name);
    }


    private void OnCollisionExit2D(Collision2D collision)
    {
        bfsPracticeController.OnBalloonCollisedWithEdgesExited(this.gameObject.name);
    }




    private void OnTriggerEnter2D(Collider2D collision)
    {
        bfsPracticeController.OnBalloonTriggerInEdgeBox((int)step);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {

    }
}
