using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class WebTest : MonoBehaviour, IWebRequestCallback
{
    public string SavedFilePath;
    public string TestProtocolJson;
    public string uri;
    public WebRequestManager webRequestManager;

    // Start is called before the first frame update
    void Start()
    {
        //uri = Const.test_url; 
        uri = Const.BASE_URL + Const.TEST_PROTOCOL_URL; 

        if (webRequestManager!= null)
        {
            webRequestManager.SetWebRequestCallback(this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        Debug.Log(requestType.ToString() + (responseCode == 200 ? " succeed (200)! " : " failed! Response code: " + responseCode + " error: " + error + " download: " + downloadText));
    }

    public void OnLoadDataButtonClicked()
    {
        TestProtocolJson = JsonIO.read(SavedFilePath);

        //TestProtocol protocol = new TestProtocol("P001D12212T12321", "P001", "sdxda", "190201", "sadsad", "saxxx", "ssxed", "sdsa", "ddd", "sasd", "path");
        //TestProtocolJson = protocol.ToJsonString();
    }


    public void OnUploadButtonClicked()
    {
        webRequestManager.SendRequestToServer(WebRequestType.UPLOAD_TEST_PROTOCOL, UnityWebRequest.kHttpVerbPOST, TestProtocolJson) ;

        //StartCoroutine(Get());
        //StartCoroutine(TestUpload());
        //StartCoroutine(SendRequest());
    }

    IEnumerator Get()
    {
        Uri uriObject = new Uri(Const.BASE_URL);

        UnityWebRequest webRequest = UnityWebRequest.Get(uriObject);
        webRequest.certificateHandler = new CustomCertificateHandler();
        yield return webRequest.SendWebRequest();

        if (webRequest.isHttpError || webRequest.isNetworkError)
        {
            Debug.Log(webRequest.error);
        }
        else
        {
            Debug.Log(webRequest.downloadHandler.text);
        }
    }

    IEnumerator upload()
    {
        if (TestProtocolJson == null || TestProtocolJson == "")
        {
            Debug.Log("TestProtocal is empty");
        }
        else
        {
            Debug.Log("start to upload data ...");

            //UnityWebRequest request = UnityWebRequest.Put(Const.test_url, TestProtocolJson);
            UnityWebRequest request = UnityWebRequest.PostWwwForm(uri, TestProtocolJson);
            request.SetRequestHeader("Content-Type", "application/json");
            yield return request.SendWebRequest();
            Debug.Log("upload finished ..." + request.responseCode);
        }
    }

    IEnumerator SendRequest()
    {

        //string TestProtocolJson = JsonUtility.ToJson(new User("morpheus", "leader"));
        //string TestProtocolJson = JsonUtility.ToJson(new TestProtocol("morpheus","", "", "", "", "", "", "","","", "leader"));

        Debug.Log("send request to server: " + TestProtocolJson);

        byte[] bodyRaw = Encoding.UTF8.GetBytes(TestProtocolJson);
        Uri uriObject = new Uri(uri);
        UnityWebRequest request = new UnityWebRequest(uriObject, UnityWebRequest.kHttpVerbPOST, new DownloadHandlerBuffer(), new UploadHandlerRaw(bodyRaw));
        request.certificateHandler = new CustomCertificateHandler();
        //request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        //request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json; charset=utf-8");


        yield return request.SendWebRequest();

        if (request.isNetworkError)
        {

            Debug.Log("http" +
                " :" + request.error + " request code " + request.responseCode + " request text " + request.downloadHandler.text);

        }
        else
        {

            Debug.Log("upload finished ..." + request.responseCode  + " with response: " + request.downloadHandler.text);

        }

    }

    private IEnumerator TestUpload()
    {
        string TestProtocolJson = JsonUtility.ToJson(new User("morpheus", "leader"));
        Debug.Log("start to upload data ...");

        //UnityWebRequest request = UnityWebRequest.Put(Const.test_url, TestProtocolJson);
        UnityWebRequest request = UnityWebRequest.PostWwwForm(uri, TestProtocolJson);
        request.SetRequestHeader("Content-Type", "application/json");
        yield return request.SendWebRequest();
        Debug.Log("upload finished ..." + request.responseCode);
    }

    public void OnServerReachable()
    {
    }

    public void OnServerUnreachable(long responseCode, string error)
    {

    }
}



public class User
{
    public string name;

    public string job;

    private int id;
    private string createdAt;

    public User(string name, string job)
    {
        this.name = name ?? throw new ArgumentNullException(nameof(name));
        this.job = job ?? throw new ArgumentNullException(nameof(job));
    }
}