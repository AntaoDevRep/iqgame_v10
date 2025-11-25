using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Game
{
    public class TesterData 
    {
        public string tester { get; set; }

        public TesterData(string tester)
        {
            this.tester = tester ?? throw new ArgumentNullException(nameof(tester));
        }
    }
}
