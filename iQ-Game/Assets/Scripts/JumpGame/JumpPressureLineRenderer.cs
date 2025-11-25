using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpPressureLineRenderer : MonoBehaviour
{
    private const int STAND_BY = 0;
    private const int ACTIVE = 1;


    private LineRenderer MyLineRenderer;
    private float counter;
    private float distance;

    public Transform GocekelTrans;
    public Transform Destination;

    public float LineDrawSpeed = 16f;
    public int Status= STAND_BY;

    public int LineSegementsCount = 11;
    public float LineArcHeight = 0.3f;
    public Vector3[] LineSegementsPositions;

    // Start is called before the first frame update
    void Start()
    {
        MyLineRenderer = GetComponent<LineRenderer>();
        //MyLineRenderer.SetPosition(0, GocekelTrans.position);
        //MyLineRenderer.SetWidth(0.45f, 0.45f);
        MyLineRenderer.numCornerVertices = 10;
        MyLineRenderer.positionCount = 5;
        MyLineRenderer.numCapVertices = 5;
        //MyLineRenderer.startWidth = 0.5f;
        //distance = Vector3.Distance(GocekelTrans.position, Destination.position);
    }

    // Update is called once per frame
    void Update()
    {
        //switch (Status)
        //{
        //    case STAND_BY:
        //        break;
        //    case ACTIVE:
        //        drawPressureLine();
        //        break;
        //    default:break;
        //}
    }

    private void drawPressureLine()
    {
        if (counter < distance)
        {
            counter += .1f / LineDrawSpeed;
            float x = Mathf.Lerp(0, distance, counter);
            Vector3 pointA = GocekelTrans.position;
            Vector3 pointB = Destination.position;

            Vector3 pointAlongLine = x * Vector3.Normalize(pointB - pointA) + pointA;
            MyLineRenderer.SetPosition(1, pointAlongLine);
        }
    }

    public void ResetPressureLine(Vector3 gocekelPos)
    {
        MyLineRenderer.numCornerVertices = 10;
        MyLineRenderer.numCapVertices = 5;
        MyLineRenderer.positionCount = 1;
        MyLineRenderer.SetWidth(0.45f, 0.45f);
        gocekelPos.y += 0.1f;
        MyLineRenderer.SetPosition(0, gocekelPos);
    }

    public void DrawPressureLine(Vector3 gocekelPos, Vector3 currentPressurePointedPos, float pressureMatchedPercent)
    {
        //Debug.Log("gocekelPos: " + gocekelPos + " currentPressurePointedPos: " + currentPressurePointedPos);
        //counter += .1f / LineDrawSpeed;
        //float x = Mathf.Lerp(0, distance, counter);
        //Vector3 pointAlongLine = x * Vector3.Normalize(currentPressurePointedPos - gocekelPos) + gocekelPos;
        //currentPressurePointedPos.y += 0.1f;
        //MyLineRenderer.SetPosition(0, gocekelPos);
        //MyLineRenderer.SetPosition(1, currentPressurePointedPos);

        MyLineRenderer.numCornerVertices = 10;
        MyLineRenderer.numCapVertices = 5;
        MyLineRenderer.positionCount = LineSegementsCount;

        LineSegementsPositions = new Vector3[LineSegementsCount];
        for (int i = 0; i < LineSegementsCount; i++)
        {
            Vector3 pos = gocekelPos;
            pos = gocekelPos + (currentPressurePointedPos - gocekelPos) / (LineSegementsCount - 1) * i;
            //pos.y += LineArcHeight / (LineSegementsCount - 1) * i + 0.05f;
            pos.y += 0.15f;
            LineSegementsPositions[i] = pos;
        }



        MyLineRenderer.SetPositions(LineSegementsPositions);
        MyLineRenderer.startColor = getLineColorByPressure(pressureMatchedPercent);
        MyLineRenderer.endColor = getLineColorByPressure(pressureMatchedPercent);
    }

    //private Color getLineColorByPressure(float pressureMatchedPercent)
    //{
    //    float matchedValue = 0;
    //    if (pressureMatchedPercent < 1)
    //    {
    //        matchedValue = (1.0f - pressureMatchedPercent) / 1.0f;
    //    } else
    //    {
    //        matchedValue = (pressureMatchedPercent-1.0f) / 1.0f;
    //    }
    //    if (matchedValue > 1.0f)
    //    {
    //        matchedValue = 1.0f;
    //    }

    //    Color startColor = new Color(0, 1, 0, 1);
    //    startColor.r = matchedValue;
    //    startColor.g = 1 - matchedValue;
    //    return (startColor);
    //}

    private Color getLineColorByPressure(float pressureMatchedPercent)
    {
        if (pressureMatchedPercent > 0.90f && pressureMatchedPercent < 1.1f)
        {
            return Color.green;
        }else if (pressureMatchedPercent > 0.80f && pressureMatchedPercent < 1.2f)
        {
            return Color.yellow;
        }
        else
        {
            return Color.red;
        }
    }
}
