using UnityEngine;
using System;

namespace Score
{
    [Serializable]
    public class BfsTaskSummary : IJsonInterface
    {
        private string testId { set; get; }
        public string taskId { set; get; }              //"V1B1A1" ... "V1B1A12"
        public FootArea footarea { set; get; }          //"LV" or "RV"
        public PressureLevel pressureLevel { set; get; }                //"leichter", "maessiger" or "hoher" Druck
        public bool taskIsCompleted { set; get; }             //Erfolg or Misserfolg
        public int trajectoryCorrection1 { set; get; }             //
        public int trajectoryCorrection2 { set; get; }
        public int trajectoryCorrection3 { set; get; }
        public int restart1 { set; get; }              //
        public int restart2 { set; get; }              //
        public int restart3 { set; get; }              //

        public float MainSmileyPosX { set; get; }
        public float MainSmileyPosY { set; get; }
        public float SubSmiley1PosX { set; get; }
        public float SubSmiley1PosY { set; get; }
        public float SubSmiley2PosX { set; get; }
        public float SubSmiley2PosY { set; get; }
        public float SubSmiley3PosX { set; get; }
        public float SubSmiley3PosY { set; get; }

        // the distance when the balloon collied with the smiley. If the value is equal to Zero, it means the smiley was not collected by the balloon.
        public float MainSmileyCollectedDistanceX { set; get; }
        public float MainSmileyCollectedDistanceY { set; get; }
        public float SubSmiley1CollectedDistanceX { set; get; }
        public float SubSmiley1CollectedDistanceY { set; get; }
        public float SubSmiley2CollectedDistanceX { set; get; }
        public float SubSmiley2CollectedDistanceY { set; get; }
        public float SubSmiley3CollectedDistanceX { set; get; }
        public float SubSmiley3CollectedDistanceY { set; get; }
        public float CollisionDuration { set; get; }

        private int savedSubSmileyNum = 0;
        public float SmileyPoints { set; get; }
        public int difficultyLevel { set; get; } // the difficulty level that changed with the player´s performance 

        public BfsTaskSummary()
        {
            this.savedSubSmileyNum = 0;
        }

        public void BFS_Zusammenfassung_Init(Game.PlayerData userData, string aufgabe, FootArea fussbereiche, PressureLevel druck)
        {
            this.testId = userData.TestId;
            this.taskId = aufgabe;
            this.footarea = fussbereiche;
            this.pressureLevel = druck;
            this.taskIsCompleted = false;
            this.trajectoryCorrection1 = 0;
            this.trajectoryCorrection2 = 0;
            this.trajectoryCorrection3 = 0;
            this.restart1 = 0;
            this.restart2 = 0;
            this.restart3 = 0;
            this.SmileyPoints = 0;
            this.CollisionDuration = 0;
        }

        public void BFS_Zusammenfassung_Reset()
        {
            this.taskIsCompleted = false;
            this.savedSubSmileyNum = 0;
            this.CollisionDuration = 0;
        }

        public void updateMissionMainSmileyData(Vector3 mainSmileyPos)
        {
            this.MainSmileyPosX = mainSmileyPos.x;
            this.MainSmileyPosY = mainSmileyPos.y;
        }

        public void updateMissionSubSmileyData(Vector3 subSmileyPos)
        {
            switch (savedSubSmileyNum)
            {
                case 0:
                    this.SubSmiley1PosX = subSmileyPos.x;
                    this.SubSmiley1PosY = subSmileyPos.y;
                    savedSubSmileyNum++;
                    break;

                case 1:
                    this.SubSmiley2PosX = subSmileyPos.x;
                    this.SubSmiley2PosY = subSmileyPos.y;
                    savedSubSmileyNum++;
                    break;

                case 2:
                    this.SubSmiley3PosX = subSmileyPos.x;
                    this.SubSmiley3PosY = subSmileyPos.y;
                    savedSubSmileyNum++;
                    break;

                default:
                    break;
            }
        }

        public string ToJsonString()
        {
            return JsonUtility.ToJson(this);
        }
    }




}

