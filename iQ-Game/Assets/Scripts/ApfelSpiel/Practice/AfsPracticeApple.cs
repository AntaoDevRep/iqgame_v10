using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AfsPracticeApple : MonoBehaviour
{
    private const float GROW_UP_DURATION = 4.0f;
    public Rigidbody2D rigidbody2D;
    public float FallSpeed;
    private AfsPracticeAppleCallback practiceAppleCallback;
    private bool Triggered = false;

    public bool Activated = false;

    public float ActiveTime;
    // Start is called before the first frame update
    void Start()
    {
        rigidbody2D = this.gameObject.GetComponentInChildren<Rigidbody2D>();
        rigidbody2D.gravityScale = 0.0f;
        gameObject.transform.localScale = new Vector3(20.0f, 20.0f, 20.0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Activated)
        {
            ActiveTime += Time.deltaTime;
            if (ActiveTime < GROW_UP_DURATION)
            {
                AppleGrowsUp();
            } else
            {
                Fall();
                Activated = false;
            }
        }

    }

    public void ActivateApple(AfsPracticeAppleCallback callback)
    {
        practiceAppleCallback = callback;
        ActiveTime = 0.0f;
        Triggered = false;
        Activated = true;
    }

    private void AppleGrowsUp()
    {
        Vector3 scale = gameObject.transform.localScale;
        if (scale.x < 80.0f)
        {
            scale += new Vector3(2.0f, 2.0f, 2.0f);
            gameObject.transform.localScale = scale;
        }
    }

    private void Fall()
    {
        if (rigidbody2D != null)
        {
            rigidbody2D.gravityScale = 0.5f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {       
        if (!Triggered)
        {
            practiceAppleCallback.OnAppleFalled(this.gameObject);
            Triggered = true;
        }
        else
        {
            Debug.Log(this.gameObject.name + " has been already triggered, ignore this!");
        }
    }
}
