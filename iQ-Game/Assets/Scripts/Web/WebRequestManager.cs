using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class WebRequestManager : MonoBehaviour
{
    //[Header("headline of the parameter")]
    //[Tooltip("show when the mouse moves on the parameter")]
    private IWebRequestCallback webRequestCallback;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetWebRequestCallback(IWebRequestCallback webRequestCallback)
    {
        this.webRequestCallback = webRequestCallback ?? throw new ArgumentNullException(nameof(webRequestCallback));
    }


    public void CheckIfServerIsReachable()
    {
        SendRequestToServer(WebRequestType.SERVER_CHECK, UnityWebRequest.kHttpVerbGET, "");
        //StartCoroutine(CheckServer());
    }

    public void LoginInToServer(string userName, string password)
    {
        StringBuilder result = new StringBuilder();
        result.Append("{");
        result.Append("\"").Append("username").Append("\":\"").Append(userName).Append("\"").Append(",");
        result.Append("\"").Append("password").Append("\":\"").Append(password).Append("\"");
        result.Append("}");
        //StartCoroutine(LoginIn(WebRequestType.USER_LOGIN_IN, result.ToString()));

        SendRequestToServer(WebRequestType.USER_LOGIN_IN, UnityWebRequest.kHttpVerbPOST, result.ToString());
    }

    public void CreateNewProbandData(Game.PlayerData playerData)
    {
        if (playerData == null)
        {
            Debug.LogError("No study ID was found by creating new proband...");
            return;
        }

        StringBuilder result = new StringBuilder();
        result.Append("{");
        //result.Append("\"").Append("name").Append("\":\"").Append(playerData.GivenName).Append("\"").Append(",");
        //result.Append("\"").Append("job").Append("\":\"").Append(playerData.Study).Append("\"");
        //result.Append("\"").Append("pseudonym").Append("\":\"").Append("").Append("\"");
        //result.Append("\"").Append("group").Append("\":\"").Append("tbd").Append("\"").Append(",");
        //result.Append("\"").Append("appVersion").Append("\":\"").Append("4.0.0").Append("\"").Append(",");
        result.Append("\"").Append("studyName").Append("\":\"").Append(playerData.Study).Append("\"");
        //result.Append("\"").Append("tester").Append("\":\"").Append(playerData.TesterId).Append("\"").Append(",");
        //result.Append("\"").Append("createdAt").Append("\":\"").Append(System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT)).Append("\"");
        result.Append("}");

        //SendRequestToServer(WebRequestType.CREATE_NEW_PROBAND, UnityWebRequest.kHttpVerbPOST, result.ToString());
        StartCoroutine(CreateNewProband(WebRequestType.CREATE_NEW_PROBAND, result.ToString()));
    }

    public void GetProbandDataFromServer(string studyId, string pseudonym)
    {
        //SendRequestToServer(WebRequestType.GET_PROBAND_DATA, UnityWebRequest.kHttpVerbGET, id);
        StartCoroutine(LoadProband(WebRequestType.GET_PROBAND_DATA, studyId, pseudonym));
    }

    public void GetProbandsListFromServer(string studyId)
    {
        //SendRequestToServer(WebRequestType.GET_PROBAND_DATA, UnityWebRequest.kHttpVerbGET, "");
        StartCoroutine(LoadProbandsList(WebRequestType.GET_PROBANDS_LIST, studyId));
    }

    public void SendRequestToServer(WebRequestType requestType, string kHttpVerb, string json)
    {
        //Debug.Log("Request type:  " + requestType +  " Function:  " + kHttpVerb + "  Content:  " + json);
        StartCoroutine(SendRequest(requestType, kHttpVerb, json));
    }

    IEnumerator SendRequest(WebRequestType requestType, string kHttpVerb, string json)
    {
        string uri = GetUriByWebRequestType(requestType);
        if (uri == null)
        {
            Debug.LogError("Invalid web request type in WebRequestManager");
        }
        else
        {
            UnityWebRequest request = null;
            if (kHttpVerb == UnityWebRequest.kHttpVerbGET)
            {
                Debug.Log("Webrequest to server, type: GET");
                request = UnityWebRequest.Get(uri);
            }
            else if (kHttpVerb == UnityWebRequest.kHttpVerbPOST)
            {
                Debug.Log("Webrequest to server, type: POST" + json);
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                Uri uriObject = new Uri(uri);
                request = new UnityWebRequest(uriObject, UnityWebRequest.kHttpVerbPOST, new DownloadHandlerBuffer(), new UploadHandlerRaw(bodyRaw));
            }

            if (request != null)
            {
                request.certificateHandler = new CustomCertificateHandler();
                request.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
                request.SetRequestHeader("Authorization", "Bearer " + GetWebRequestAutherzationHeader(requestType));
                // wait for reponse 
                yield return request.SendWebRequest();

                Debug.Log(kHttpVerb + " -> request to " + uri + (((request.responseCode == 200 || request.responseCode == 201) ? " succeed! (200) " : " failed! Response code: ") + request.responseCode + " error: " + request.error + " download: " + request.downloadHandler.text)); ;

                if (request.responseCode == 200 || request.responseCode == 201)
                {
                    ResaveAutherizationHeader(request);
                }
                else
                {
                    Debug.LogError("Sever connection failed, unable to get autheration header!");
                }

                if (this.webRequestCallback != null)
                {
                    if (requestType == WebRequestType.SERVER_CHECK)
                    {
                        if (request.responseCode == 200 || request.responseCode == 201)
                        {
                            this.webRequestCallback.OnServerReachable();
                        }
                        else
                        {
                            this.webRequestCallback.OnServerUnreachable(request.responseCode, request.error);
                        }
                    }
                    else
                    {
                        this.webRequestCallback.OnRequestFinished(requestType, request.responseCode, request.error, request.downloadHandler.text);
                    }
                }
                else
                {
                    Debug.LogError("WebRequestCallback is null in WebRequestManager! ");
                }
            }
            else
            {
                Debug.LogError("Unsupported request tpye" + kHttpVerb);
            }
        }
    }

    //
    // Summary:
    //     a method that returns a URI string based on the provided WebRequestType
    //     if no matched type was found, it returns null.
    //
    // Parameters:
    //   type:
    //     the type (data) of the web request
    //
    // Returns:
    //   string:
    //     a uri string for web connection
    private string GetUriByWebRequestType(WebRequestType type)
    {
        switch (type)
        {
            case WebRequestType.USER_LOGIN_IN:
                return Const.BASE_URL + Const.USER_LOGIN_IN;
            //case WebRequestType.USER_LOGIN_OUT:
            //    return Const.BASE_URL + Const.???;
            case WebRequestType.CREATE_NEW_PROBAND:
                return Const.BASE_URL + Const.CREATE_NEW_PROBAND;
            case WebRequestType.GET_PROBAND_DATA:
                return Const.BASE_URL + Const.DOWNLOAD_PROBAND_DATA;
            case WebRequestType.GET_PROBANDS_LIST:
                return Const.BASE_URL + Const.GET_PROBANDS_LIST;

            case WebRequestType.SERVER_CHECK:
                return Const.BASE_URL;
            case WebRequestType.UPLOAD_TEST_PROTOCOL:
                return Const.BASE_URL + Const.TEST_PROTOCOL_URL;
            case WebRequestType.UPLOAD_CALIBRATION:
                return Const.BASE_URL + Const.CALIBRATION_URL;
            case WebRequestType.UPLOAD_GAIT_ANALYSIS:
                return Const.BASE_URL + Const.GAIT_ANALYSIS_URL;
            case WebRequestType.UPLOAD_REACTION:
                return Const.BASE_URL + Const.REACTION_URL;
            case WebRequestType.UPLOAD_BALLOON_GAME:
                return Const.BASE_URL + Const.BALLOON_GAME_URL;
            case WebRequestType.UPLOAD_APPLE_GAME:
                return Const.BASE_URL + Const.APPLE_GAME_URL;
            case WebRequestType.UPLOAD_COLOR_GAME:
                return Const.BASE_URL + Const.COLOR_GAME_URL;
            case WebRequestType.UPLOAD_JUMP_GAME:
                return Const.BASE_URL + Const.JUMP_GAME_URL;
            case WebRequestType.UPLOAD_RESULT_CERTIFICATE:
                return Const.BASE_URL + Const.RESULT_CERTIFICATE_URL;
            default:
                return null;
        }
    }


    /// <summary>
    /// Reload the autherization header from local storage except for initial SERVER_CHECK, USER_LOGIN_IN, and USER_LOGIN_OUT
    /// </summary>
    /// <param name="type">type of the web request, see function: GetUriByWebRequestType()</param>
    /// <returns></returns>
    private string GetWebRequestAutherzationHeader(WebRequestType type)
    {
        String lastAuthHeader = "";
        if (type != WebRequestType.SERVER_CHECK && type != WebRequestType.USER_LOGIN_IN && type != WebRequestType.USER_LOGIN_OUT)
        {
            try
            {
                string applicationFolder = Application.persistentDataPath;
                string folder_name = Const.AuthHeaderSavePath;
                var path1 = System.IO.Path.Combine(applicationFolder, folder_name);
                lastAuthHeader = JsonIO.read(path1 + Const.AUTHTOKENFILENAME + Const.TXTFILE);
                Debug.Log("Reload auth header successed!   " + lastAuthHeader);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                Debug.LogError("Unable to reload auth header!");
            }
        }
        return lastAuthHeader;
    }


    /// <summary>
    /// Resave autherization header after successful web request
    /// </summary>
    /// <param name="request"></param>
    private void ResaveAutherizationHeader(UnityWebRequest request)
    {
        try
        {
            String authHeader = request.GetResponseHeader("x-access-token");
            if (authHeader != null)
            {
                Debug.Log("ResaveAutherizationHeader   " + authHeader);
                string applicationFolder = Application.persistentDataPath;
                string folder_name = Const.AuthHeaderSavePath;
                var path1 = System.IO.Path.Combine(applicationFolder, folder_name);
                JsonIO.saveNotAppend(path1 + Const.AUTHTOKENFILENAME + Const.TXTFILE, authHeader);
            }
            else
            {
                Debug.LogError("Sever connection successed, but autheration header is null! " + authHeader);
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            Debug.LogError("Sever connection successed, but unable to get autheration header!");
        }
    }

    IEnumerator CreateNewProband(WebRequestType requestType, string json)
    {
        string uri = Const.BASE_URL + Const.CREATE_NEW_PROBAND;
        if (uri == null)
        {
            Debug.LogError("Invalid web request type in WebRequestManager");
        }
        else
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            Uri uriObject = new Uri(uri);
            UnityWebRequest request = new UnityWebRequest(uriObject, UnityWebRequest.kHttpVerbPOST, new DownloadHandlerBuffer(), new UploadHandlerRaw(bodyRaw));
            request.certificateHandler = new CustomCertificateHandler();
            request.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
            request.SetRequestHeader("Authorization", "Bearer " + GetWebRequestAutherzationHeader(requestType));

            yield return request.SendWebRequest();

            Debug.Log("Request to " + uri + (request.responseCode == 200 || request.responseCode == 201 ? " succeed! " : " failed! Response code: " + request.responseCode + " error: " + request.error + " download: " + request.downloadHandler.text));

            if (request.responseCode == 200 || request.responseCode == 201)
            {
                ResaveAutherizationHeader(request);
            }
            else
            {
                Debug.LogError("Sever connection failed, unable to get autheration header!");
            }

            if (this.webRequestCallback != null)
            {
                this.webRequestCallback.OnRequestFinished(requestType, request.responseCode, request.error, request.downloadHandler.text);
            }
            else
            {
                Debug.LogError("WebRequestCallback is null in WebRequestManager! ");
            }
        }
    }

    IEnumerator LoadProband(WebRequestType requestType, string studyId, string pseudonym)
    {
        string uri = Const.BASE_URL + Const.DOWNLOAD_PROBAND_DATA + "?studyName=" + studyId + "&patientPseudonym=" + pseudonym;

        Uri uriObject = new Uri(uri);
        if (uri == null)
        {
            Debug.LogError("Invalid web request type in WebRequestManager");
        }
        else
        {
            UnityWebRequest webRequest = UnityWebRequest.Get(uriObject);
            webRequest.certificateHandler = new CustomCertificateHandler();
            webRequest.SetRequestHeader("Authorization", "Bearer " + GetWebRequestAutherzationHeader(requestType));
            yield return webRequest.SendWebRequest();
            Debug.Log("get proband data from server " + (webRequest.responseCode == 200 || webRequest.responseCode == 201 ? " succeed! " : " failed! Response code: " + webRequest.responseCode + " error: " + webRequest.error));

            if (webRequest.responseCode == 200 || webRequest.responseCode == 201)
            {
                ResaveAutherizationHeader(webRequest);
            }
            else
            {
                Debug.LogError("Sever connection failed, unable to get autheration header!");
            }

            if (this.webRequestCallback != null)
            {
                this.webRequestCallback.OnRequestFinished(requestType, webRequest.responseCode, webRequest.error, webRequest.downloadHandler.text);
            }
            else
            {
                Debug.LogError("WebRequestCallback is null in WebRequestManager! ");
            }
        }
    }

    IEnumerator LoadProbandsList(WebRequestType requestType, string studyId)
    {
        string uri = Const.BASE_URL + Const.GET_PROBANDS_LIST + studyId;

        Uri uriObject = new Uri(uri);
        if (uri == null)
        {
            Debug.LogError("Invalid web request type in WebRequestManager");
        }
        else
        {
            UnityWebRequest webRequest = UnityWebRequest.Get(uriObject);
            webRequest.certificateHandler = new CustomCertificateHandler();
            webRequest.SetRequestHeader("Authorization", "Bearer " + GetWebRequestAutherzationHeader(requestType));
            yield return webRequest.SendWebRequest();
            Debug.Log("get probands list from server " + (webRequest.responseCode == 200 || webRequest.responseCode == 201 ? " succeed! " : " failed! Response code: " + webRequest.responseCode + " error: " + webRequest.error));

            if (webRequest.responseCode == 200 || webRequest.responseCode == 201)
            {
                ResaveAutherizationHeader(webRequest);
            }
            else
            {
                Debug.LogError("Sever connection failed, unable to get autheration header!");
            }

            if (this.webRequestCallback != null)
            {
                this.webRequestCallback.OnRequestFinished(requestType, webRequest.responseCode, webRequest.error, webRequest.downloadHandler.text);
            }
            else
            {
                Debug.LogError("WebRequestCallback is null in WebRequestManager! ");
            }
        }
    }
}
