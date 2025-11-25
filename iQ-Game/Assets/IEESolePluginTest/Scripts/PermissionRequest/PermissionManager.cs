using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;
#if PLATFORM_ANDROID
using UnityEngine.Android;
#endif

public class PermissionManager : MonoBehaviour, IMyDialogCallback
{
    private const int PERMISSION_DIALOG = 1013;
    public MyDialogManager MyDialogManager;

    // a string array that contains the required permissions of the app
    string[] permissions = new string[] {
        Permission.CoarseLocation,
        Permission.ExternalStorageRead,
        Permission.ExternalStorageWrite,
        Permission.Microphone,
        Permission.Camera
    };

    // a string array that contains the explanations of the required permissions 
    string[] permissionExplanations = new string[]
    {
        "Die App erfordert den Zugriff auf den groben Standort, um die verfügbaren Bluetooth-Geräte zu finden. Bitte zulassen Sie die Anforderung.",
        "Die App benötigt den Zugriff auf den externen Speicher, um Daten zu lesen. Bitte zulassen Sie die Anforderung.",
        "Die App benötigt den Zugriff auf den externen Speicher, um Daten zu schreiben. Bitte zulassen Sie die Anforderung.",
        "Die App benötigt den Zugriff auf das Mikrofon, um Sounds aufzunehmen. Bitte zulassen Sie die Anforderung.",
        "Die App benötigt den Zugriff auf die Kamera, um Fotos aufzunehmen. Bitte zulassen Sie die Anforderung."
    };

    // a list contains the denied permissions by the user
    List<string> deniedPermissions = null;
    // the next permission to be requested
    private string permissionToRequest;
    // a flag shows whether the explanation dialog is displaying or not
    private bool WindowOpen = false;
    // a enum flag that indicates different status of the PermissionManager
    private PermissionManagerStatus status;

    // Start is called before the first frame update
    void Start()
    {   
        CheckPermission();
    }

    // Update is called once per frame
    void Update()
    {
        ShowDialogIfPermissionDenied();
    }

    /// <summary>
    /// Check the permissions once by Start
    /// If all required permissions are approved, set the status to NULL, which destroys this gameobject
    /// Otherwise, initialize the MyDialogManager and set the status to CHECK_PERMISSION, 
    /// which checks the required permissions in Update()
    /// </summary>
    private void CheckPermission()
    {
#if PLATFORM_ANDROID
        bool allPermissionsApproved = true;
        foreach(string permission in permissions)
        {
            if (!Permission.HasUserAuthorizedPermission(permission))
            {
                Permission.RequestUserPermission(permission);
                Debug.Log(permission + " is denied by the user, request this permission once ");
                allPermissionsApproved = false;
            }
        }

        // initialize a dialog to show explanations of the required permissions 
        if (!allPermissionsApproved)
        {
            if (MyDialogManager == null)
            {
                MyDialogManager = GameObject.Find("DialogManager").GetComponent<MyDialogManager>();
            }
            status = PermissionManagerStatus.CHECK_PERMISSION;
        } else
        {
            status = PermissionManagerStatus.NULL;
        }
#endif
    }

    /// <summary>
    /// A method to check the required permissions in Update()
    /// </summary>
    private void ShowDialogIfPermissionDenied()
    {
#if PLATFORM_ANDROID
        if (status == PermissionManagerStatus.CHECK_PERMISSION)
        {
            // check whether all permissions are approvied...
            deniedPermissions = new List<string>();
            foreach (string permission in permissions)
            {
                if (!Permission.HasUserAuthorizedPermission(permission))
                {
                    Debug.Log(permission + " is still denied by the user, explan the permission with a dialog to allow the user to approve (or deny) the permission");
                    deniedPermissions.Add(permission);
                }
            }

            if (deniedPermissions.Count > 0)
            {            
                // if not, set status to SHOWING_EXPLAINATION_DIALOG, explain the user why the app requires the permission
                permissionToRequest = deniedPermissions[0];
                status = PermissionManagerStatus.SHOWING_EXPLAINATION_DIALOG;
            }
            else 
            {
                // if yes, set status to NULL, destroy this PermissionManager
                status = PermissionManagerStatus.NULL;
            }
        }
        else if (status == PermissionManagerStatus.SHOWING_EXPLAINATION_DIALOG)
        {
            // show a dialog when the dialog has not been displayed before and 
            // explain the user why the app requires the permission
            // If user clicks on "Yes", change status to REQUESTING_PERMISSION, show the system permission request to let the user approve the permission
            // If user clicks on "No", keep displaying this dialog...
            if (!WindowOpen && MyDialogManager != null)
            {
                MyDialogManager.ShowDialog(PERMISSION_DIALOG, "Berechtigungsanforderung", GetPermissionExplanation(permissionToRequest), "Ja", "Nein", this);
                WindowOpen = true;
            }
        }
        else if (status == PermissionManagerStatus.REQUESTING_PERMISSION)
        {
            // keep checking whether the user authorized the permission or not
            // if yes, change status to CHECK_PERMISSION, start to check the next denied permission
            if (Permission.HasUserAuthorizedPermission(permissionToRequest))
            {
                status = PermissionManagerStatus.CHECK_PERMISSION;
            }
        }
        else if (status == PermissionManagerStatus.NULL)
        {
            // all permissions have been authorized, destroy this PermissionManager
            Debug.Log(" all permissions are allowed, destroy the " + this.name);
            Destroy(this.gameObject);
        }
#endif
    }

    private string GetPermissionExplanation(string permission)
    {
        for(int i = 0; i < permissions.Length; i++)
        {
            if (permission == permissions[i])
            {
                return permissionExplanations[i];
            }
        }
        return "";
    }

    // If user clicks on "Yes", change status to REQUESTING_PERMISSION, 
    // show the system permission request to let the user approve the permission
    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        if (dialogId == PERMISSION_DIALOG)
        {
            Permission.RequestUserPermission(permissionToRequest);
            WindowOpen = false;
            status = PermissionManagerStatus.REQUESTING_PERMISSION;
        }
    }

    // If user clicks on "No", keep displaying this dialog...
    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == PERMISSION_DIALOG)
        {
            WindowOpen = false;
        }
    }
}

public enum PermissionManagerStatus
{
    CHECK_PERMISSION,
    SHOWING_EXPLAINATION_DIALOG,
    REQUESTING_PERMISSION,
    NULL
}
