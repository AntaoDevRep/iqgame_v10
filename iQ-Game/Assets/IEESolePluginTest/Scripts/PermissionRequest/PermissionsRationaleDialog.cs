using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if PLATFORM_ANDROID
using UnityEngine.Android;
#endif

public class PermissionsRationaleDialog : MonoBehaviour
{
    const int kDialogWidth = 800;
    const int kDialogHeight = 400;
    private bool windowOpen = true;

    void DoMyWindow(int windowID)
    {
        GUI.Label(new Rect(10, 20, kDialogWidth - 60, kDialogHeight - 100), "Please let me use the CoarseLocation.");
        GUI.Button(new Rect(10, kDialogHeight - 30, 200, 60), "No");
        if (GUI.Button(new Rect(kDialogWidth - 170, kDialogHeight - 30, 200, 60), "Yes"))
        {
#if PLATFORM_ANDROID
            Debug.Log("user clicked Yes...");
            Permission.RequestUserPermission(Permission.CoarseLocation);
#endif
            windowOpen = false;
        }
    }

    void OnGUI()
    {
        if (windowOpen)
        {
            Rect rect = new Rect((Screen.width / 2) - (kDialogWidth / 2), (Screen.height / 2) - (kDialogHeight / 2), kDialogWidth, kDialogHeight);
            GUI.ModalWindow(0, rect, DoMyWindow, "Permissions Request Dialog");
        }
    }
}
