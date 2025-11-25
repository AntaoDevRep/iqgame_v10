using UnityEngine;
using System.Collections;

public class Scrollingbg : MonoBehaviour
{
    public float scrolling_speed = 0.5f;
    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        Vector2 Offset = new Vector2(Time.time * scrolling_speed, 0.0f);
        Renderer bg_Renderer = this.GetComponent<Renderer>();
        bg_Renderer.material.mainTextureOffset = Offset;
    }
}
