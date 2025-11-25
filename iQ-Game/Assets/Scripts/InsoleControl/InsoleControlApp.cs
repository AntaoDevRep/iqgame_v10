using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsoleControlApp : MainapplicationElement
{
    public InsoleController Controller;
    public InsoleControlEventer Eventer;
}

public class Insole_Control_Element : MainapplicationElement
{
    // Gives access to the application and all instances.
    public InsoleControlApp MyInsoleControlApp;
}