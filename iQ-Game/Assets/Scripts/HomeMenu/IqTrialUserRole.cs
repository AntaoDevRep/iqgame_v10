using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum IqTrialUserRole 
{
    ADMIN = 1,
    TESTER = 2,
    PROBANDS = 3,
    MONITOR = 4,
    OTHERS
}

public class IqTrialUserRoleManager {

    public static IqTrialUserRole GetRoleFromString(string str)
    {
        if (str.Contains("admin"))
        {
            return IqTrialUserRole.ADMIN;
        }
        else if (str.Contains("arzt") || str.Contains("schwester"))
        {
            return IqTrialUserRole.TESTER;
        }
        else if (str.Contains("patient") || str.Contains("proband"))
        {
            return IqTrialUserRole.PROBANDS;
        }
        else if (str.Contains("monitor"))
        {
            return IqTrialUserRole.MONITOR;
        }
        {
            return IqTrialUserRole.TESTER;
        }
    }

}

