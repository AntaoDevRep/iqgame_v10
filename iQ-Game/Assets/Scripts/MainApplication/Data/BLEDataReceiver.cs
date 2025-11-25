using UnityEngine;

/// <summary>
/// Receive data via Bluetooth Library...
/// </summary>
public class BLEDataReceiver : MonoBehaviour
{
    //a bool represents the foot sides: right or left
    private bool bFoot;
    //the battery value of insole
    private float fBattery;
    //an array saves the pressure values 
    private int[] aPressure;



    // Use this for initialization
    void Start()
    {
        initBLEDataReceiver();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public bool initBLEDataReceiver()
    {
        return true;
    }


    public Sole.SoleData updateBLEDataReceiver()
    {
        Sole.SoleData soledata = new Sole.SoleData();


        return soledata;

    }
}


