using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameView : GameElement
{
    //DataInputs
    //public MyReceiver MyRECEIVER;


    //UI outputs
    public Scrollbar PressureBar_R_D;
    public Scrollbar PressureBar_R_MTK1;
    public Scrollbar PressureBar_R_MTK2;
    public Scrollbar PressureBar_R_MTK3;
    public Scrollbar PressureBar_R_MTK4;
    public Scrollbar PressureBar_R_MTK5;
    public Scrollbar PressureBar_R_L;
    public Scrollbar PressureBar_R_C;

    public Scrollbar PressureBar_L_D;
    public Scrollbar PressureBar_L_MTK1;
    public Scrollbar PressureBar_L_MTK2;
    public Scrollbar PressureBar_L_MTK3;
    public Scrollbar PressureBar_L_MTK4;
    public Scrollbar PressureBar_L_MTK5;
    public Scrollbar PressureBar_L_L;
    public Scrollbar PressureBar_L_C;

    public Text Messagebox;
    public Text MessageboxforSensorTimeSeries;
    public Text MessageboxforSoleTimeSeries;



    public void PressureBar_Fun(Sole.SoleData Soledata)
    {
        if (Soledata != null)
        {
            Messagebox.text = "Soledata != null";
            if (Soledata.GetlSensorDataList != null)
            {
                foreach (Sole.SoleSensorData Solesensordata in Soledata.GetlSensorDataList)
                {
                    if (Solesensordata.Get_sSensorID == "D1-Right")
                    {
                        PressureBar_R_D.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK1-Right")
                    {
                        PressureBar_R_MTK1.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK2-Right")
                    {
                        PressureBar_R_MTK2.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK3-Right")
                    {
                        PressureBar_R_MTK3.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK4-Right")
                    {
                        PressureBar_R_MTK4.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK5-Right")
                    {
                        PressureBar_R_MTK5.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "Lateral-Right")
                    {
                        PressureBar_R_L.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "C-Right")
                    {
                        PressureBar_R_C.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    //----------------------------------------------------------------------//
                    if (Solesensordata.Get_sSensorID == "D1-Left")
                    {
                        PressureBar_L_D.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK1-Left")
                    {
                        PressureBar_L_MTK1.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK2-Left")
                    {
                        PressureBar_L_MTK2.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK3-Left")
                    {
                        PressureBar_L_MTK3.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK4-Left")
                    {
                        PressureBar_L_MTK4.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "MTK5-Left")
                    {
                        PressureBar_L_MTK5.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "Lateral-Left")
                    {
                        PressureBar_L_L.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }
                    if (Solesensordata.Get_sSensorID == "C-Left")
                    {
                        PressureBar_L_C.size = Solesensordata.Get_fSensorForce / PublicConstance.Pre_Level3;
                    }

                }
            }
            else {

            }


        }
        else
        {
            Soledata = new Sole.SoleData();
            Messagebox.text = "Soledata.GetlSensorDataList.Count != 0";
        }
    }

}
