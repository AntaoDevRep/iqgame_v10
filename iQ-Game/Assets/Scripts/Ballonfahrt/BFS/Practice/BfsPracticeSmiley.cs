using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BfsPracticeSmiley : MonoBehaviour
{
    public BfsPracticeController bfsPracticeController;
    public Animator MyAnimator;

    public bool ShowGetSmiley = false;
    public float GetSmileyEffectSpeedX;
    public float GetSmileyEffectSpeedY;

    private Vector3 SmileyPos;

    // Start is called before the first frame update
    void Start()
    {
        MyAnimator = this.gameObject.GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (ShowGetSmiley)
        {
            ShowGetSmileyEffect();
        }   
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        bfsPracticeController.OnBalloonCollisedWithSmiley();
        ShowGetSmiley = true;
        GetSmileyEffectSpeedX = 2.0f;
        GetSmileyEffectSpeedY = 3.0f;
        MyAnimator.enabled = false;
        //MyAnimator.SetBool("collected", true);
        //Destroy(this.gameObject, 1.0f);


    }


    private void ShowGetSmileyEffect()
    {
        SmileyPos = this.gameObject.transform.position;
        Vector3 scale = this.gameObject.transform.localScale;
        if (SmileyPos.y < 4.32f)
        {
            SmileyPos.y += Time.deltaTime * GetSmileyEffectSpeedY;
            SmileyPos.x += Time.deltaTime * GetSmileyEffectSpeedX;
            scale.y -= 0.015f;
            scale.x -= 0.015f;
            this.gameObject.transform.position = SmileyPos;
            this.gameObject.transform.localScale = scale;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
}
