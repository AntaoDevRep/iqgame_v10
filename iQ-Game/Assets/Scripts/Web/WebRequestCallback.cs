using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWebRequestCallback
{
    void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText);

    void OnServerReachable();

    void OnServerUnreachable(long responseCode, string error);
}
