using System;
using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    //example score data class for apfel spiel
    public class ApfelspielScoredata 
    {
        private int Apfelnum = PublicConstance.Int_Null;

        public int GetApfelnum
        {
            get { return this.Apfelnum; }
        }

        //public constructer
        public ApfelspielScoredata()
        {

        }
    }
}