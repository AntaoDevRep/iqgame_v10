using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A comprehensive callback with full functional methods to connect with the IEE soles
/// </summary>
public interface ISoleDataControllerCallback: ISoleDataCallback 
{
    void OnBluetoothEnabled();
    void OnBluetoothDisabled();

    void OnBleDiscoveryStarted();
    void OnBleDeviceFound(IeeSole ieeSole);
    void OnBleDiscoveryStopped();

    void OnBleDeviceConnected(string mac);
    void OnBleDeviceDisconnected(string mac);

    void OnBleNotifyEnabled(string mac);
    void OnBleNotifyDisabled(string mac);

    void OnCommandSucceed(string mac);
    void OnCommandFailed(string mac);
}
