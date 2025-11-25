
//------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
//------------------------------------------------------------------------------

namespace Sole
{

    // batteriestatus -> Battery
    // umgebungstemperatur -> EnvironmentTemperature
    // sensorendata-list
    // currentVector
    // currentFootTemperature
    // version firmware
    // version hardware
    // version sole
    // mac adress


    [Serializable]
    [XmlRoot("SoleData")]
    public class SoleData  //for Thorsis insole V1
    {
        [SerializeField]
        /************************Variable  declaration************************************************************************************/
        //public int exp { get; set; } only this kind of public declaration can be reflected by System.Reflection.PropertyInfo
        private float iTimeStamp { get; set; }       // time series of each frame
        /*************left insole**************/
        private string sLeftInsoleFirmwareVersion;	        // version firmware
        private string sLeftInsoleHardwareVersion;            // version hardware
        private string sLeftInsoleSoleVersion;                // version sole
        private string sLeftInsoleMacAdress;     // mac adress
        private float fLeftInsoleEnvironmentTemperature { get; set; }        // current environment tempreature
        private float fLeftInsoleCurrentTemperature { get; set; }        // current in-sole tempreature
        private float fLeftInsoleBatteryPower { get; set; }	// batteriestatus -> Battery
        private float fLeftInsoleAcceX { get; set; }
        private float fLeftInsoleAcceY { get; set; }
        private float fLeftInsoleAcceZ { get; set; }
        /*************right insole**************/
        private string sRightInsoleFirmwareVersion;	        // version firmware
        private string sRightInsoleHardwareVersion;            // version hardware
        private string sRightInsoleSoleVersion;                // version sole
        private string sRightInsoleMacAdress;     // mac adress
        private float fRightInsoleEnvironmentTemperature { get; set; }        // current environment tempreature
        private float fRightInsoleCurrentTemperature { get; set; }        // current in-sole tempreature
        private float fRightInsoleBatteryPower { get; set; }    // batteriestatus -> Battery
        private float fRightInsoleAcceX { get; set; }
        private float fRightInsoleAcceY { get; set; }
        private float fRightInsoleAcceZ { get; set; }
        /********************************************************/
        private float LeftFrontAverageValue { set; get; }      //Average pressure value of left front part of foot
        private float LeftBackAverageValue { set; get; }        //Average pressure value of left back part of foot
        private float RightFrontAverageValue { set; get; }      //Average pressure value of right front part of foot
        private float RightBackAverageValue { set; get; }       //Average pressure value of right back part of foot

        private float LeftfootAverageValue { set; get; }        //Average pressure value of left foot
        private float RightfootAverageValue { set; get; }       //Average pressure value of right foot
        private float FrontfootAverageValue { set; get; }      //Average pressure value of front foot
        private float BackfootAverageValue { set; get; }        //Average pressure value of back foot

        private float LeftFrontRightBackAvrValue { set; get; }
        private float RightFrontLeftBackAvrValue { set; get; }
        private List<SoleSensorData> lSensorDataList = new List<SoleSensorData>(); // list to save the data of 16 sensors

        private double dLF_LinearAve_P { set; get; }
        private double dLB_LinearAve_P { set; get; }
        private double dRF_LinearAve_P { set; get; }
        private double dRB_LinearAve_P { set; get; }

        private const int PRESSURESENSORSNUM = 18;


        /************************Getter or Setter  declaration************************************************************************************/
        //getter for fCurrentSoleTemperature
        public float /*Sole_Temp//*/GetfCurrentLeftSoleTemperature
        {
            get { return this.fLeftInsoleCurrentTemperature; }
        }
        //getter for fEnvironmentTemperature
        public float /*Envi_Temp//*/GetfLeftInsoleEnvironmentTemperature
        {
            get { return this.fLeftInsoleEnvironmentTemperature; }
        }
        //getter for fCurrentSoleTemperature
        public float /*Sole_Temp//*/GetfCurrentRightSoleTemperature
        {
            get { return this.fRightInsoleCurrentTemperature; }
        }
        //getter for fEnvironmentTemperature
        public float /*Envi_Temp//*/GetfRightInsoleEnvironmentTemperature
        {
            get { return this.fRightInsoleEnvironmentTemperature; }
        }


        //getter for fBatteryPower
        public float /*BatteryPower//*/GetfLeftBatteryPower
        {
            get { return this.fLeftInsoleBatteryPower; }
        }

        public float /*BatteryPower//*/GetfRightBatteryPower
        {
            get { return this.fRightInsoleBatteryPower; }
        }
        //getter for iTimeStamp
        public float /*Frame//*/GetiTimeStamp
        {
            get { return this.iTimeStamp; }
        }
        //getter for sFirmwareVersion
        public string /*FirmwareVersion//*/GetFirmwareVersion
        {
            get { return this.sLeftInsoleFirmwareVersion; }
        }
        //getter for sHardwareVersion
        public string /*HardwareVersion//*/GetHardwareVersion
        {
            get { return this.sLeftInsoleHardwareVersion; }
        }
        //getter for sSoleVersion
        public string /*SoleVersion//*/GetSoleVersion
        {
            get { return this.sLeftInsoleSoleVersion; }
        }
        //getter for sMacAdress
        public string /*MacAdress//*/GetMacAdress
        {
            get { return this.sLeftInsoleMacAdress; }
        }
        //getter for LeftFrontAverageValue
        public float /*LF_Pres//*/GetLeftFrontAverageValue
        {
            get { return this.LeftFrontAverageValue; }

        }
        //getter for LeftBackAverageValue
        public float /*LB_Pres//*/GetLeftBackAverageValue
        {
            get { return this.LeftBackAverageValue; }
        }
        //getter for RightFrontAverageValue
        public float /*RF_Pres//*/GetRightFrontAverageValue
        {
            get { return this.RightFrontAverageValue; }
        }
        //getter for RightBackAverageValue
        public float /*RB_Pres//*/GetRightBackAverageValue
        {
            get { return this.RightBackAverageValue; }
        }
        //getter for LeftfootAverageValue
        public float /*L_Pres//*/GetLeftfootAverageValue
        {
            get { return this.LeftfootAverageValue; }
        }
        //getter for RightfootAverageValue
        public float /*R_Pres//*/GetRightfootAverageValue
        {
            get { return this.RightfootAverageValue; }
        }
        //getter for FrontfootAverageValue
        public float /*F_Pres//*/GetFrontfootAverageValue
        {
            get { return this.FrontfootAverageValue; }
        }
        //getter for BackfootAverageValue
        public float /*B_Pres*/GetBackfootAverageValue
        {
            get { return this.BackfootAverageValue; }
        }
        //getter for LeftFrontRightBackAvrValue
        public float GetLeftFrontRightBackAvrValue
        {
            get { return this.LeftFrontRightBackAvrValue; }
        }
        //getter for RightFrontLeftBackAvrValue
        public float GetRightFrontLeftBackAvrValue
        {
            get { return this.RightFrontLeftBackAvrValue; }
        }
        //getter for lSensorDataList
        public List<SoleSensorData> GetlSensorDataList
        {
            get { return this.lSensorDataList; }
        }
        //getter for LF_LinearAve_P
        public double GetdLF_LinearAve_P
        {
            get { return this.dLF_LinearAve_P; }
        }        //getter for LB_LinearAve_P
        public double GetdLB_LinearAve_P
        {
            get { return this.dLB_LinearAve_P; }
        }        //getter for RF_LinearAve_P
        public double GetdRF_LinearAve_P
        {
            get { return this.dRF_LinearAve_P; }
        }        //getter for RB_LinearAve_P
        public double GetdRB_LinearAve_P
        {
            get { return this.dRB_LinearAve_P; }
        }

        public float GetLeftInsoleAcceX { get { return this.fLeftInsoleAcceX; } }
        public float GetLeftInsoleAcceY { get { return this.fLeftInsoleAcceY; } }
        public float GetLeftInsoleAcceZ { get { return this.fLeftInsoleAcceZ; } }

        public float GetRightInsoleAcceX { get { return this.fRightInsoleAcceX; } }
        public float GetRightInsoleAcceY { get { return this.fRightInsoleAcceY; } }
        public float GetRightInsoleAcceZ { get { return this.fRightInsoleAcceZ; } }

        /************************************************************************************************************/
        public SoleData() { }

        public SoleData(List<SoleSensorData> lSensorList, float fLeftCurrEnviroTemp, float fLeftCurrSolTemp, float fLeftBatteryPow, float fRightCurrEnviroTemp, float fRightCurrSolTemp, float fRightBatteryPow, float iTime = 0f, string sHardwareVer = "-", string sSoleVer = "-", string sMacAdr = "-", string sFirmwareVer = "-")
        {
            this.lSensorDataList = lSensorList;
            this.fLeftInsoleEnvironmentTemperature = fLeftCurrEnviroTemp;
            this.fLeftInsoleCurrentTemperature = fLeftCurrSolTemp;
            this.fLeftInsoleBatteryPower = fLeftBatteryPow;

            //this.sLeftInsoleFirmwareVersion = sFirmwareVer;
            //this.sLeftInsoleHardwareVersion = sHardwareVer;
            //this.sLeftInsoleSoleVersion = sSoleVer;
            //this.sLeftInsoleMacAdress = sMacAdr;

            this.fRightInsoleEnvironmentTemperature = fRightCurrEnviroTemp;
            this.fRightInsoleCurrentTemperature = fRightCurrSolTemp;
            this.fRightInsoleBatteryPower = fRightBatteryPow;

            //this.sRightInsoleFirmwareVersion = sFirmwareVer;
            //this.sRightInsoleHardwareVersion = sHardwareVer;
            //this.sRightInsoleSoleVersion = sSoleVer;
            //this.sRightInsoleMacAdress = sMacAdr;

            this.iTimeStamp = iTime;
            //this.Calculating_AreasValue();
            this.calculateFilteredAreasValues();
            //   this.Calculating_Areas_withoutLateral_Value();


        }

        public void updateSoleDataAcceleration(float lx, float ly, float lz, float rx, float ry, float rz)
        {
            this.fLeftInsoleAcceX = lx;
            this.fLeftInsoleAcceY = ly;
            this.fLeftInsoleAcceZ = lz;

            this.fRightInsoleAcceX = rx;
            this.fRightInsoleAcceY = ry;
            this.fRightInsoleAcceZ = rz;
        }

        //deprecated 
        public bool SoleDataUpdate(List<SoleSensorData> lSensorList, float fCurrEnviroTemp, float fCurrSolTemp, float fBatteryPow, float iTime = 0f)
        {
            this.lSensorDataList = lSensorList;
            this.fLeftInsoleEnvironmentTemperature = fCurrEnviroTemp;
            this.fLeftInsoleCurrentTemperature = fCurrSolTemp;
            this.fLeftInsoleBatteryPower = fBatteryPow;
            this.iTimeStamp = iTime;
            //this.Calculating_AreasValue();
            this.calculateFilteredAreasValues();
            // this.Calculating_Areas_withoutLateral_Value();
            return true;
        }

        //deprecated
        private void Calculating_Areas_withoutLateral_Value()
        {

            float sum_LF = 0;
            float sum_LB = 0;
            float sum_RF = 0;
            float sum_RB = 0;

            double Sum_lf = 0.0f;
            double Sum_lb = 0.0f;
            double Sum_rf = 0.0f;
            double Sum_rb = 0.0f;


            foreach (var SoleSensorData in this.lSensorDataList)
            {
                if (SoleSensorData.Get_sSensorID == "D1-Right")
                {
                    //big toe is not included
                }
                if (SoleSensorData.Get_sSensorID == "MTK1-Right")
                {
                    //    sum_RF += ( SoleSensorData.iSensorValue - SoleSensorData.iStartSensorValue);
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK2-Right")
                {
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK3-Right")
                {
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK4-Right")
                {
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK5-Right")
                {
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "Lateral-Right")
                {


                }

                if (SoleSensorData.Get_sSensorID == "C-Right")
                {
                    sum_RB += SoleSensorData.Get_fSensorForce;
                    Sum_rb += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "D1-Left")
                {
                }

                if (SoleSensorData.Get_sSensorID == "MTK1-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK2-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK3-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK4-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK5-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "Lateral-Left")
                {

                }

                if (SoleSensorData.Get_sSensorID == "C-Left")
                {
                    sum_LB += SoleSensorData.Get_fSensorForce;
                    Sum_lb += SoleSensorData.Get_dSensorLinearValue;
                }
            }
            this.LeftFrontAverageValue = sum_LF / 5.0f;
            this.LeftBackAverageValue = sum_LB / 1.0f;
            this.RightFrontAverageValue = sum_RF / 5.0f;
            this.RightBackAverageValue = sum_RB / 1.0f;
            this.BackfootAverageValue = (this.LeftBackAverageValue + this.RightBackAverageValue) / 2.0f;
            this.FrontfootAverageValue = (this.LeftFrontAverageValue + this.RightFrontAverageValue) / 2.0f;
            this.LeftfootAverageValue = (this.LeftBackAverageValue + this.LeftFrontAverageValue) / 2.0f;
            this.RightfootAverageValue = (this.RightBackAverageValue + this.RightFrontAverageValue) / 2.0f;
            this.LeftFrontRightBackAvrValue = (this.RightBackAverageValue + this.LeftFrontAverageValue) / 2.0f;
            this.RightFrontLeftBackAvrValue = (this.LeftBackAverageValue + this.RightFrontAverageValue) / 2.0f;

            this.dLF_LinearAve_P = Sum_lf / 5.0f;
            this.dLB_LinearAve_P = Sum_lb / 1.0f;
            this.dRF_LinearAve_P = Sum_rf / 5.0f;
            this.dRB_LinearAve_P = Sum_rb / 1.0f;

        }

        //deprecated
        private void Calculating_AreasValue()
        {

            float sum_LF = 0;
            float sum_LB = 0;
            float sum_RF = 0;
            float sum_RB = 0;

            double Sum_lf = 0.0f;
            double Sum_lb = 0.0f;
            double Sum_rf = 0.0f;
            double Sum_rb = 0.0f;


            foreach (var SoleSensorData in this.lSensorDataList)
            {
                if (SoleSensorData.Get_sSensorID == "MTK1-Right")
                {
                    //    sum_RF += ( SoleSensorData.iSensorValue - SoleSensorData.iStartSensorValue);
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK2-Right")
                {
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK3-Right")
                {
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK4-Right")
                {
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK5-Right")
                {
                    sum_RF += SoleSensorData.Get_fSensorForce;
                    Sum_rf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "C1-Right")
                {
                    sum_RB += SoleSensorData.Get_fSensorForce;
                    Sum_rb += SoleSensorData.Get_dSensorLinearValue;
                }
                if (SoleSensorData.Get_sSensorID == "C2-Right")
                {
                    sum_RB += SoleSensorData.Get_fSensorForce;
                    Sum_rb += SoleSensorData.Get_dSensorLinearValue;
                }
                if (SoleSensorData.Get_sSensorID == "C3-Right")
                {
                    sum_RB += SoleSensorData.Get_fSensorForce;
                    Sum_rb += SoleSensorData.Get_dSensorLinearValue;
                }
                if (SoleSensorData.Get_sSensorID == "C4-Right")
                {
                    sum_RB += SoleSensorData.Get_fSensorForce;
                    Sum_rb += SoleSensorData.Get_dSensorLinearValue;
                }


                if (SoleSensorData.Get_sSensorID == "MTK1-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK2-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK3-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK4-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "MTK5-Left")
                {
                    sum_LF += SoleSensorData.Get_fSensorForce;
                    Sum_lf += SoleSensorData.Get_dSensorLinearValue;
                }

                if (SoleSensorData.Get_sSensorID == "C1-Left")
                {
                    sum_LB += SoleSensorData.Get_fSensorForce;
                    Sum_lb += SoleSensorData.Get_dSensorLinearValue;
                }
                if (SoleSensorData.Get_sSensorID == "C2-Left")
                {
                    sum_LB += SoleSensorData.Get_fSensorForce;
                    Sum_lb += SoleSensorData.Get_dSensorLinearValue;
                }
                if (SoleSensorData.Get_sSensorID == "C3-Left")
                {
                    sum_LB += SoleSensorData.Get_fSensorForce;
                    Sum_lb += SoleSensorData.Get_dSensorLinearValue;
                }
                if (SoleSensorData.Get_sSensorID == "C4-Left")
                {
                    sum_LB += SoleSensorData.Get_fSensorForce;
                    Sum_lb += SoleSensorData.Get_dSensorLinearValue;
                }
            }
            this.LeftFrontAverageValue = sum_LF / 5.0f;
            ////Debug.Log("left front foot value" + this.LeftFrontAverageValue);
            this.LeftBackAverageValue = sum_LB / 4.0f;
            ////Debug.Log("left back foot value" + this.LeftBackAverageValue);

            this.RightFrontAverageValue = sum_RF / 5.0f;
            this.RightBackAverageValue = sum_RB / 4.0f;
            this.BackfootAverageValue = (this.LeftBackAverageValue + this.RightBackAverageValue) / 2.0f;
            this.FrontfootAverageValue = (this.LeftFrontAverageValue + this.RightFrontAverageValue) / 2.0f;
            this.LeftfootAverageValue = (this.LeftBackAverageValue + this.LeftFrontAverageValue) / 2.0f;
            this.RightfootAverageValue = (this.RightBackAverageValue + this.RightFrontAverageValue) / 2.0f;
            this.LeftFrontRightBackAvrValue = (this.RightBackAverageValue + this.LeftFrontAverageValue) / 2.0f;
            this.RightFrontLeftBackAvrValue = (this.LeftBackAverageValue + this.RightFrontAverageValue) / 2.0f;

            this.dLF_LinearAve_P = Sum_lf / 5.0f;
            this.dLB_LinearAve_P = Sum_lb / 4.0f;
            this.dRF_LinearAve_P = Sum_rf / 5.0f;
            this.dRB_LinearAve_P = Sum_rb / 4.0f;

        }

        private void calculateFilteredAreasValues()
        {
            this.LeftFrontAverageValue = SoleDataCalculator.calculateAverageOfTopSensors(this, FootRegion.LEFT_MTK);
            this.RightFrontAverageValue = SoleDataCalculator.calculateAverageOfTopSensors(this, FootRegion.RIGHT_MTK);
            this.LeftBackAverageValue = SoleDataCalculator.calculateAverageOfTopSensors(this, FootRegion.LEFT_HEEL);
            this.RightBackAverageValue = SoleDataCalculator.calculateAverageOfTopSensors(this, FootRegion.RIGHT_HEEL);
        }

        //for old version insole 
        //private void Calculating_AreasValue()
        //{

        //    float sum_LF = 0;
        //    float sum_LB = 0;
        //    float sum_RF = 0;
        //    float sum_RB = 0;

        //    double Sum_lf = 0.0f;
        //    double Sum_lb = 0.0f;
        //    double Sum_rf = 0.0f;
        //    double Sum_rb = 0.0f;


        //    foreach (var SoleSensorData in this.lSensorDataList)
        //    {
        //        if (SoleSensorData.Get_sSensorID == "D1-Right")
        //        {
        //            //big toe is not included
        //        }
        //        if (SoleSensorData.Get_sSensorID == "MTK1-Right")
        //        {
        //            //    sum_RF += ( SoleSensorData.iSensorValue - SoleSensorData.iStartSensorValue);
        //            sum_RF += SoleSensorData.Get_fSensorForce;
        //            Sum_rf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK2-Right")
        //        {
        //            sum_RF += SoleSensorData.Get_fSensorForce;
        //            Sum_rf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK3-Right")
        //        {
        //            sum_RF += SoleSensorData.Get_fSensorForce;
        //            Sum_rf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK4-Right")
        //        {
        //            sum_RF += SoleSensorData.Get_fSensorForce;
        //            Sum_rf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK5-Right")
        //        {
        //            sum_RF += SoleSensorData.Get_fSensorForce;
        //            Sum_rf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "Lateral-Right")
        //        {
        //            sum_RB += SoleSensorData.Get_fSensorForce;
        //            Sum_rb += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "C-Right")
        //        {
        //            sum_RB += SoleSensorData.Get_fSensorForce;
        //            Sum_rb += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "D1-Left")
        //        {
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK1-Left")
        //        {
        //            sum_LF += SoleSensorData.Get_fSensorForce;
        //            Sum_lf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK2-Left")
        //        {
        //            sum_LF += SoleSensorData.Get_fSensorForce;
        //            Sum_lf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK3-Left")
        //        {
        //            sum_LF += SoleSensorData.Get_fSensorForce;
        //            Sum_lf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK4-Left")
        //        {
        //            sum_LF += SoleSensorData.Get_fSensorForce;
        //            Sum_lf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "MTK5-Left")
        //        {
        //            sum_LF += SoleSensorData.Get_fSensorForce;
        //            Sum_lf += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "Lateral-Left")
        //        {
        //            sum_LB += SoleSensorData.Get_fSensorForce;
        //            Sum_lb += SoleSensorData.Get_dSensorLinearValue;
        //        }

        //        if (SoleSensorData.Get_sSensorID == "C-Left")
        //        {
        //            sum_LB += SoleSensorData.Get_fSensorForce;
        //            Sum_lb += SoleSensorData.Get_dSensorLinearValue;
        //        }
        //    }
        //    this.LeftFrontAverageValue = sum_LF / 5;
        //    this.LeftBackAverageValue = sum_LB / 2;
        //    this.RightFrontAverageValue = sum_RF / 5;
        //    this.RightBackAverageValue = sum_RB / 2;
        //    this.BackfootAverageValue = (this.LeftBackAverageValue + this.RightBackAverageValue) / 2;
        //    this.FrontfootAverageValue = (this.LeftFrontAverageValue + this.RightFrontAverageValue) / 2;
        //    this.LeftfootAverageValue = (this.LeftBackAverageValue + this.LeftFrontAverageValue) / 2;
        //    this.RightfootAverageValue = (this.RightBackAverageValue + this.RightFrontAverageValue) / 2;
        //    this.LeftFrontRightBackAvrValue = (this.RightBackAverageValue + this.LeftFrontAverageValue) / 2;
        //    this.RightFrontLeftBackAvrValue = (this.LeftBackAverageValue + this.RightFrontAverageValue) / 2;

        //    this.dLF_LinearAve_P = Sum_lf / 5.0f;
        //    this.dLB_LinearAve_P = Sum_lb / 2.0f;
        //    this.dRF_LinearAve_P = Sum_rf / 5.0f;
        //    this.dRB_LinearAve_P = Sum_rb / 2.0f;

        //}


        ///// <summary>
        ///// Save the Sole data into the CSV file
        ///// </summary>
        //public bool SerializetoCSV()
        //{
        //    if (this == null)
        //        throw new ArgumentNullException("Soledata is empty to save！");

        //    System.Text.StringBuilder sb = new StringBuilder();


        //    foreach (System.Reflection.PropertyInfo info in this.GetType().GetProperties())
        //    {
        //       // 只能索引到 public 的元素
        //        if (info.Name != "lSensorDataList")
        //        {
        //            sb.Append(info.Name);
        //            sb.Append(", ");
        //            //Debug.Log(info.Name);
        //            //Debug.Log(info.Module);
        //            //Debug.Log(info.DeclaringType);
        //            //Debug.Log(info.ReflectedType);
        //            //Debug.Log(info.ToString());
        //            //Debug.Log(info.PropertyType);
        //        }
        //    }
        //    sb.AppendLine();
        //    //foreach (System.Reflection.PropertyInfo info in this.GetType().GetProperties())
        //    //{
        //    //    if (info.Name != "lSensorDataList")
        //    //    {
        //    //        object value = info.GetValue(this, null);
        //    //        sb.Append(value);
        //    //        //Debug.Log(value.ToString());
        //    //        //Debug.Log(value);
        //    //        sb.Append(", ");
        //    //    }
        //    //}
        //    //sb.AppendLine();
        //    var path1 = System.IO.Path.Combine(Application.persistentDataPath, "soledata");

        //    XmlIO.Save<String>(path1+"/exp.csv", sb.ToString());

        //    return true;
        //}

        public void SoledataSimulation(float Value_LF, float Value_LB, float Value_RF, float Value_RB)
        {
            this.dLF_LinearAve_P = Value_LF;
            this.dLB_LinearAve_P = Value_LB;
            this.dRF_LinearAve_P = Value_RF;
            this.dRB_LinearAve_P = Value_RB;
        }

        public float GetLeftMtk1Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[9].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk2Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[10].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk3Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[11].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk4Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[12].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk5Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[13].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }


        public float GetLeftC1Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[14].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftC2Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[15].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftC3Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[16].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftC4Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[17].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk1Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[0].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk2Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[1].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk3Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[2].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk4Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[3].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk5Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[4].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightC1Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[5].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightC2Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[6].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightC3Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[7].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightC4Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[8].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightBattery()
        {
            return this.fRightInsoleBatteryPower;
        }

        public float GetLeftBattery()
        {
            return this.fLeftInsoleBatteryPower;
        }

        public Vector3 GetRightAcceleration()
        {
            float g = 9.8f;
            float m = 64.0f;

            Vector3 acc = new Vector3(this.fRightInsoleAcceX / m * g, this.fRightInsoleAcceY / m * g, this.fRightInsoleAcceZ / m * g);
            return acc;
        }

        public Vector3 GetLeftAcceleration()
        {
            float g = 9.8f;
            float m = 64.0f;
            Vector3 acc = new Vector3(this.fLeftInsoleAcceX / m * g, this.fLeftInsoleAcceY / m * g, this.fLeftInsoleAcceZ / m * g);
            return acc;
        }



    }

    [Serializable]
    [XmlRoot("SoleData2")]
    public class SoleData2  //for Thorsis insole V2
    {
        [SerializeField]
        /************************Variable  declaration************************************************************************************/
        //public int exp { get; set; } only this kind of public declaration can be reflected by System.Reflection.PropertyInfo
        private float iTimeStamp { get; set; }       // time series of each frame
        /*************left insole**************/
        private string sLeftInsoleFirmwareVersion;	        // version firmware
        private string sLeftInsoleHardwareVersion;            // version hardware
        private string sLeftInsoleSoleVersion;                // version sole
        private string sLeftInsoleMacAdress;     // mac adress
        private float fLeftInsoleEnvironmentTemperature { get; set; }        // current environment tempreature
        private float fLeftInsoleBatteryPower { get; set; }	// batteriestatus -> Battery
        private float fLeftInsoleAcceX { get; set; }
        private float fLeftInsoleAcceY { get; set; }
        private float fLeftInsoleAcceZ { get; set; }
        /*************right insole**************/
        private string sRightInsoleFirmwareVersion;	        // version firmware
        private string sRightInsoleHardwareVersion;            // version hardware
        private string sRightInsoleSoleVersion;                // version sole
        private string sRightInsoleMacAdress;     // mac adress
        private float fRightInsoleEnvironmentTemperature { get; set; }        // current environment tempreature
        private float fRightInsoleBatteryPower { get; set; }    // batteriestatus -> Battery
        private float fRightInsoleAcceX { get; set; }
        private float fRightInsoleAcceY { get; set; }
        private float fRightInsoleAcceZ { get; set; }
        /********************************************************/
        private float LeftFrontAverageValue { set; get; }      //Average pressure value of left front part of foot
        private float LeftBackAverageValue { set; get; }        //Average pressure value of left back part of foot
        private float RightFrontAverageValue { set; get; }      //Average pressure value of right front part of foot
        private float RightBackAverageValue { set; get; }       //Average pressure value of right back part of foot

        private float LeftfootAverageValue { set; get; }        //Average pressure value of left foot
        private float RightfootAverageValue { set; get; }       //Average pressure value of right foot
        private float FrontfootAverageValue { set; get; }      //Average pressure value of front foot
        private float BackfootAverageValue { set; get; }        //Average pressure value of back foot

        private float LeftFrontRightBackAvrValue { set; get; }
        private float RightFrontLeftBackAvrValue { set; get; }
        private List<SoleSensorData> lSensorDataList = new List<SoleSensorData>(); // list to save the data of 16 sensors

        private double dLF_LinearAve_P { set; get; }
        private double dLB_LinearAve_P { set; get; }
        private double dRF_LinearAve_P { set; get; }
        private double dRB_LinearAve_P { set; get; }

        private const int PRESSURESENSORSNUM = 20;


        /************************Getter or Setter  declaration************************************************************************************/
        //getter for fEnvironmentTemperature
        public float /*Envi_Temp//*/GetfLeftInsoleEnvironmentTemperature
        {
            get { return this.fLeftInsoleEnvironmentTemperature; }
        }
        //getter for fEnvironmentTemperature
        public float /*Envi_Temp//*/GetfRightInsoleEnvironmentTemperature
        {
            get { return this.fRightInsoleEnvironmentTemperature; }
        }


        //getter for fBatteryPower
        public float /*BatteryPower//*/GetfLeftBatteryPower
        {
            get { return this.fLeftInsoleBatteryPower; }
        }

        public float /*BatteryPower//*/GetfRightBatteryPower
        {
            get { return this.fRightInsoleBatteryPower; }
        }
        //getter for iTimeStamp
        public float /*Frame//*/GetiTimeStamp
        {
            get { return this.iTimeStamp; }
        }
        //getter for sFirmwareVersion
        public string /*FirmwareVersion//*/GetFirmwareVersion
        {
            get { return this.sLeftInsoleFirmwareVersion; }
        }
        //getter for sHardwareVersion
        public string /*HardwareVersion//*/GetHardwareVersion
        {
            get { return this.sLeftInsoleHardwareVersion; }
        }
        //getter for sSoleVersion
        public string /*SoleVersion//*/GetSoleVersion
        {
            get { return this.sLeftInsoleSoleVersion; }
        }
        //getter for sMacAdress
        public string /*MacAdress//*/GetMacAdress
        {
            get { return this.sLeftInsoleMacAdress; }
        }
        //getter for LeftFrontAverageValue
        public float /*LF_Pres//*/GetLeftFrontAverageValue
        {
            get { return this.LeftFrontAverageValue; }

        }
        //getter for LeftBackAverageValue
        public float /*LB_Pres//*/GetLeftBackAverageValue
        {
            get { return this.LeftBackAverageValue; }
        }
        //getter for RightFrontAverageValue
        public float /*RF_Pres//*/GetRightFrontAverageValue
        {
            get { return this.RightFrontAverageValue; }
        }
        //getter for RightBackAverageValue
        public float /*RB_Pres//*/GetRightBackAverageValue
        {
            get { return this.RightBackAverageValue; }
        }
        //getter for LeftfootAverageValue
        public float /*L_Pres//*/GetLeftfootAverageValue
        {
            get { return this.LeftfootAverageValue; }
        }
        //getter for RightfootAverageValue
        public float /*R_Pres//*/GetRightfootAverageValue
        {
            get { return this.RightfootAverageValue; }
        }
        //getter for FrontfootAverageValue
        public float /*F_Pres//*/GetFrontfootAverageValue
        {
            get { return this.FrontfootAverageValue; }
        }
        //getter for BackfootAverageValue
        public float /*B_Pres*/GetBackfootAverageValue
        {
            get { return this.BackfootAverageValue; }
        }
        //getter for LeftFrontRightBackAvrValue
        public float GetLeftFrontRightBackAvrValue
        {
            get { return this.LeftFrontRightBackAvrValue; }
        }
        //getter for RightFrontLeftBackAvrValue
        public float GetRightFrontLeftBackAvrValue
        {
            get { return this.RightFrontLeftBackAvrValue; }
        }
        //getter for lSensorDataList
        public List<SoleSensorData> GetlSensorDataList
        {
            get { return this.lSensorDataList; }
        }
        //getter for LF_LinearAve_P
        public double GetdLF_LinearAve_P
        {
            get { return this.dLF_LinearAve_P; }
        }        //getter for LB_LinearAve_P
        public double GetdLB_LinearAve_P
        {
            get { return this.dLB_LinearAve_P; }
        }        //getter for RF_LinearAve_P
        public double GetdRF_LinearAve_P
        {
            get { return this.dRF_LinearAve_P; }
        }        //getter for RB_LinearAve_P
        public double GetdRB_LinearAve_P
        {
            get { return this.dRB_LinearAve_P; }
        }

        public float GetLeftInsoleAcceX { get { return this.fLeftInsoleAcceX; } }
        public float GetLeftInsoleAcceY { get { return this.fLeftInsoleAcceY; } }
        public float GetLeftInsoleAcceZ { get { return this.fLeftInsoleAcceZ; } }

        public float GetRightInsoleAcceX { get { return this.fRightInsoleAcceX; } }
        public float GetRightInsoleAcceY { get { return this.fRightInsoleAcceY; } }
        public float GetRightInsoleAcceZ { get { return this.fRightInsoleAcceZ; } }

        /************************************************************************************************************/
        public SoleData2() { }

        public SoleData2(List<SoleSensorData> lSensorList, float fLeftCurrEnviroTemp, float fLeftBatteryPow, float fRightCurrEnviroTemp, float fRightBatteryPow, float iTime = 0f, string sHardwareVer = "-", string sSoleVer = "-", string sMacAdr = "-", string sFirmwareVer = "-")
        {
            this.lSensorDataList = lSensorList;
            this.fLeftInsoleEnvironmentTemperature = fLeftCurrEnviroTemp;
            this.fLeftInsoleBatteryPower = fLeftBatteryPow;

            //this.sLeftInsoleFirmwareVersion = sFirmwareVer;
            //this.sLeftInsoleHardwareVersion = sHardwareVer;
            //this.sLeftInsoleSoleVersion = sSoleVer;
            //this.sLeftInsoleMacAdress = sMacAdr;

            this.fRightInsoleEnvironmentTemperature = fRightCurrEnviroTemp;
            this.fRightInsoleBatteryPower = fRightBatteryPow;

            //this.sRightInsoleFirmwareVersion = sFirmwareVer;
            //this.sRightInsoleHardwareVersion = sHardwareVer;
            //this.sRightInsoleSoleVersion = sSoleVer;
            //this.sRightInsoleMacAdress = sMacAdr;

            this.iTimeStamp = iTime;
            //this.Calculating_AreasValue();
            this.calculateFilteredAreasValues();
            //   this.Calculating_Areas_withoutLateral_Value();


        }

        public void updateSoleDataAcceleration(float lx, float ly, float lz, float rx, float ry, float rz)
        {
            this.fLeftInsoleAcceX = lx;
            this.fLeftInsoleAcceY = ly;
            this.fLeftInsoleAcceZ = lz;

            this.fRightInsoleAcceX = rx;
            this.fRightInsoleAcceY = ry;
            this.fRightInsoleAcceZ = rz;
        }

        //deprecated 
        public bool SoleDataUpdate(List<SoleSensorData> lSensorList, float fCurrEnviroTemp, float fBatteryPow, float iTime = 0f)
        {
            this.lSensorDataList = lSensorList;
            this.fLeftInsoleEnvironmentTemperature = fCurrEnviroTemp;
            this.fLeftInsoleBatteryPower = fBatteryPow;
            this.iTimeStamp = iTime;
            //this.Calculating_AreasValue();
            this.calculateFilteredAreasValues();
            // this.Calculating_Areas_withoutLateral_Value();
            return true;
        }

        private void calculateFilteredAreasValues()
        {
            this.LeftFrontAverageValue = SoleDataCalculator.calculateAverageOfTopSensors(this, FootRegion.LEFT_MTK);
            this.RightFrontAverageValue = SoleDataCalculator.calculateAverageOfTopSensors(this, FootRegion.RIGHT_MTK);
            this.LeftBackAverageValue = SoleDataCalculator.calculateAverageOfTopSensors(this, FootRegion.LEFT_HEEL);
            this.RightBackAverageValue = SoleDataCalculator.calculateAverageOfTopSensors(this, FootRegion.RIGHT_HEEL);
        }

        public void SoledataSimulation(float Value_LF, float Value_LB, float Value_RF, float Value_RB)
        {
            this.dLF_LinearAve_P = Value_LF;
            this.dLB_LinearAve_P = Value_LB;
            this.dRF_LinearAve_P = Value_RF;
            this.dRB_LinearAve_P = Value_RB;
        }

        public float GetLeftMtk1Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[10].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk2Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[11].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk3Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[12].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk4Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[13].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk5Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[14].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftMtk6Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[15].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftC1Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[16].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftC2Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[17].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftC3Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[18].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetLeftC4Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[19].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk1Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[0].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk2Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[1].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk3Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[2].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk4Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[3].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk5Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[4].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightMtk6Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[5].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }
    
        public float GetRightC1Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[6].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightC2Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[7].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightC3Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[8].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightC4Pres()
        {
            if (this.lSensorDataList.Count == PRESSURESENSORSNUM)
            {
                return this.lSensorDataList[9].Get_fSensorForce;
            }
            else
            {
                return 0.0f;
            }
        }

        public float GetRightBattery()
        {
            return this.fRightInsoleBatteryPower;
        }

        public float GetLeftBattery()
        {
            return this.fLeftInsoleBatteryPower;
        }

        public Vector3 GetRightAcceleration()
        {
            float g = 9.8f;
            float m = 64.0f;

            Vector3 acc = new Vector3(this.fRightInsoleAcceX / m * g, this.fRightInsoleAcceY / m * g, this.fRightInsoleAcceZ / m * g);
            return acc;
        }

        public Vector3 GetLeftAcceleration()
        {
            float g = 9.8f;
            float m = 64.0f;
            Vector3 acc = new Vector3(this.fLeftInsoleAcceX / m * g, this.fLeftInsoleAcceY / m * g, this.fLeftInsoleAcceZ / m * g);
            return acc;
        }



    }

}