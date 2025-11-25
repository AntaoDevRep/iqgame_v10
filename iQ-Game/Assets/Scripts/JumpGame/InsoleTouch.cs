using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InsoleTouch : MonoBehaviour, IPointerClickHandler, IPointerUpHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler  {
    public InsoleTouchEventID eventID;
    public JumpPlayerController jumpPlayerController;

    // Use this for initialization
    void Start () {

    }
	
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("OnPointerClick on " + this.eventID);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        jumpPlayerController.OnTouchStopped(this.eventID);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        jumpPlayerController.OnTouchStarted();
        //Debug.Log("OnPointerDown on " + this.eventID);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("OnPointerEnter on " + this.eventID);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("OnPointerExit on " + this.eventID);
    }
}

public enum InsoleTouchEventID
{
    LEFT_INSOLE_TOUCHED,
    RIGHT_INSOLE_TOUCHED,
    BOTH_TOUCHED
}
