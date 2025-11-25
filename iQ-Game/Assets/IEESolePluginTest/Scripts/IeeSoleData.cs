using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Sole
{
    [Serializable]
    public class IeeSoleData 
    {
        private const int SOLE_DATA_LENGTH = 41;

        [SerializeField]
        public int side { get; set; }     // 0: LEFT 1: RIGHT 2: NONE
        public string timeStamp { get; set; }
        public string mac { get; set; }
        public int halluxPre { get; set; }
        public int toesPre { get; set; }     
        public int met1Pre { get; set; }     
        public int met3Pre { get; set; }     
        public int met5Pre { get; set; }     
        public int archPre { get; set; }
        public int heelLPre { get; set; }     
        public int heelRPre { get; set; }
        public int accX { get; set; }     
        public int accY { get; set; }     
        public int accZ  { get; set; }
        public int gyroX { get; set; }     
        public int gyroY { get; set; }     
        public int gyroZ { get; set; }
        public int magX { get; set; }     
        public int magY { get; set; }     
        public int magZ { get; set; }     
        public int temp { get; set; }

        public IeeSoleData()
        {

        }

        public IeeSoleData(byte[] data, string macAddress)
        {
            this.mac = macAddress;
            if (data.Length != SOLE_DATA_LENGTH)
            {
                Debug.LogError("IeeSoleData: invalid data array" + data.Length);
            }
            else
            {
                this.side = bytes2Int(data[0]);
                this.timeStamp = (bytes2Int(data[1], data[2], data[3], data[4])).ToString();

                this.halluxPre = bytes2Int(data[5], data[6]);
                this.toesPre = bytes2Int(data[7], data[8]);
                this.met1Pre = bytes2Int(data[9], data[10]);
                this.met3Pre = bytes2Int(data[11], data[12]);
                this.met5Pre = bytes2Int(data[13], data[14]);
                this.archPre = bytes2Int(data[15], data[16]);
                this.heelLPre = bytes2Int(data[17], data[18]);
                this.heelRPre = bytes2Int(data[19], data[20]);

                this.accX = bytes2Int(data[21], data[22]);
                this.accY = bytes2Int(data[23], data[24]);
                this.accZ = bytes2Int(data[25], data[26]);

                this.gyroX = bytes2Int(data[27], data[28]);
                this.gyroY = bytes2Int(data[29], data[30]);
                this.gyroZ = bytes2Int(data[31], data[32]);

                this.magX = bytes2Int(data[33], data[34]);
                this.magY = bytes2Int(data[35], data[36]);
                this.magZ = bytes2Int(data[37], data[38]);

                this.temp = bytes2Int(data[39], data[40]);

                this.timeStamp += " " + DateTime.Now.Minute + ":" + DateTime.Now.Second + ":" + DateTime.Now.Millisecond;
            }
        }

        public void Simulate(FootSide side, int mtk, int cal)
        {
            this.side = (int)side;
            this.timeStamp = DateTime.Now.Minute + ":" + DateTime.Now.Second + ":" + DateTime.Now.Millisecond;
            this.mac = "00:00:00:00:00:00";
            this.halluxPre = mtk;
            this.toesPre = mtk;
            this.met1Pre = mtk;
            this.met3Pre = mtk;
            this.met5Pre = mtk;
            this.archPre = mtk;
            this.heelLPre = cal;
            this.heelRPre = cal;
            this.accX  = 0;
            this.accY  = 0;
            this.accZ  = 0;
            this.gyroX = 0;
            this.gyroY = 0;
            this.gyroZ = 0;
            this.magX  = 0;
            this.magY  = 0;
            this.magZ  = 0;
            this.temp = 0;

        }

        public IeeSoleData(string macAddress, int side)
        {
            this.mac = macAddress;
            this.side = side;
            this.timeStamp = DateTime.Now.Minute + ":" + DateTime.Now.Second + ":" + DateTime.Now.Millisecond;


            this.halluxPre = Random.Range(3000, 4095);
            this.toesPre = Random.Range(3000, 4095);
            this.met1Pre =  Random.Range(3000, 4095);
            this.met3Pre =  Random.Range(3000, 4095);
            this.met5Pre =  Random.Range(3000, 4095);
            this.archPre =  Random.Range(3000, 4095);
            this.heelLPre = Random.Range(3000, 4095);
            this.heelRPre = Random.Range(3000, 4095);

            this.accX = Random.Range(3000, 65535);
            this.accY = Random.Range(3000, 65535);
            this.accZ = Random.Range(3000, 65535);

            this.gyroX = Random.Range(3000, 65535);
            this.gyroY = Random.Range(3000, 65535);
            this.gyroZ = Random.Range(3000, 65535);


            this.magX = Random.Range(3000, 65535);
            this.magY = Random.Range(3000, 65535);
            this.magZ = Random.Range(3000, 65535);


            this.temp = Random.Range(0, 40);
        }

        public float GetMtkAveragePre()
        {
            return (this.met1Pre + this.met3Pre + this.met5Pre) / 3.0f;
        }

        public float GetCalAveragePre()
        {
            return (this.heelLPre + this.heelRPre) / 2.0f;
        }

        // the smaller the value is, the higher the perssure is
        public float GetMtkMaxPre()
        {
            float max = this.met1Pre;
            if (this.met3Pre < max)
            {
                max = this.met3Pre;
            }
            if (this.met5Pre < max)
            {
                max = this.met5Pre;
            }
            return max;
        }

        public float GetCalMaxPre()
        {
            if (this.heelLPre < this.heelRPre)
            {
                return this.heelLPre;
            }
            else
            {
                return this.heelRPre;
            }
        }

        // byte数组长度为4, bytes[3]为高8位
        private int bytes2Int(byte byte1, byte byte2, byte byte3, byte byte4)
        {
            int value = 0;
            value = ((byte4 & 0xff) << 24) |
                    ((byte3 & 0xff) << 16) |
                    ((byte2 & 0xff) << 8) |
                    (byte1 & 0xff);
            return value;
        }

        // byte数组长度为2, byte2为高8位
        private int bytes2Int(byte byte1, byte byte2)
        {
            int value = 0;
            value = ((byte2 & 0xff) << 8) |
                    (byte1 & 0xff);
            return value;
        }

        private int bytes2Int(byte byte1)
        {
            int value = 0;
            value = byte1 & 0xff;
            return value;
        }

        public string PressuresToString()
        {
            return " timeStamp: " + timeStamp + " mac " + mac
                + " halluxPre " + halluxPre 
                + " toesPre  " + toesPre 
                + " met1Pre  " + met1Pre 
                + " met3Pre  " + met3Pre 
                + " met5Pre  " + met5Pre 
                + " archPre  " + archPre 
                + " heelLPre " + heelLPre 
                + " heelRPre " + heelRPre;
        }


        private int maxAcce = 0;
        private int minAcce = 0;

        public float convertAccelerationToGravity(int acce)
        {
            if (maxAcce < acce)
            {
                maxAcce = acce;
            }

            if (minAcce > acce)
            {
                minAcce = acce;
            }

            Debug.Log("IeeSoleData: Acceleration Range " + minAcce + " - " + maxAcce);

            return (float) (acce /  16384.0f ) -2.0f ; 
        }

        private int maxGyro = 0;
        private int minGyro = 0;
        public float convertGyroscopeToAngularRate(int gyro)
        {
            if (maxGyro < gyro)
            {
                maxGyro = gyro;
            }

            if (minGyro > gyro)
            {
                minGyro = gyro;
            }

            Debug.Log("IeeSoleData: Gyro Range " + minGyro + " - " + maxGyro);

            return (float)(gyro / 32.8f) - 1000.0f ;
        }

        private int maxMag = 0;
        private int minMag = 0;
        public float convertMagneticFluxDensity(int mag)
        {
            if (maxMag < mag)
            {
                maxMag = mag;
            }

            if (minMag > mag)
            {
                minMag = mag;
            }

            Debug.Log("IeeSoleData: Mag Range " + minMag + " - " + maxMag);

            return (float)(mag * 0.15f) - 4912.0f;
        }
    }
}

