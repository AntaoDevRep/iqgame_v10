using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A small callback with only important methods to connect with the IEE soles
/// </summary>
public interface ISoleDataCallback 
{
    /// <summary>
    /// callback that will be triggered when a new sole data was received in SoleDataController
    /// </summary>
    /// <param name="ieeSoleData"> data packet of a single sole</param>
    void OnIeeSoleUpdated(Sole.IeeSoleData ieeSoleData);

    void OnBothIeeSolesUpdated(Sole.IeeSoleData leftSoleData, Sole.IeeSoleData rightSoleData);

}
