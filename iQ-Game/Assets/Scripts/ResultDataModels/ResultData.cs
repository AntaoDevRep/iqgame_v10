using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using System.Text;

[Serializable]
public class ResultData : IJsonInterface
{


    private string folder = Application.persistentDataPath;

    public string testProtocol { set; get; }
    public string calibrations { set; get; }
    public string reactions { set; get; }
    public string balloonGame { set; get; }
    public string appleGame { set; get; }
    public string colorGame { set; get; }
    public string jumpGame { set; get; }
    public string resultCertificate { set; get; }




    public ResultData(string folder)
    {
        this.folder = folder ?? throw new ArgumentNullException(nameof(folder));
    }

    public string ToJsonString()
    {
        return JsonUtility.ToJson(this);
    }

    public void loadJson()
    {
        testProtocol = JsonIO.read(this.folder + Const.TESTPROTOCOLFILENAME + Const.TXTFILE);
        resultCertificate = JsonIO.read(this.folder + Const.RESULTSFILENAME + Const.TXTFILE);
        calibrations = JsonIO.read(this.folder + Const.CALIBRATIONSFILENAME + Const.TXTFILE);
        reactions = JsonIO.read(this.folder + Const.REACTIONSFILENAME + Const.TXTFILE);
        balloonGame = JsonIO.read(this.folder + Const.BALLOONGAMEFILENAME + Const.TXTFILE);
        appleGame = JsonIO.read(this.folder + Const.APPLEGAMEFILENAME + Const.TXTFILE);
        colorGame = JsonIO.read(this.folder + Const.COLORGAMEFILENAME + Const.TXTFILE);
        jumpGame = JsonIO.read(this.folder + Const.JUMPGAMEFILENAME + Const.TXTFILE);


        //if (testProtocol != null)
        //{
        //    Debug.Log(testProtocol);
        //    testProtocol = JsonUtility.FromJson<TestProtocol>(testProtocol);
        //}
    }

    public string getResultInJsonForm()
    {
        StringBuilder result = new StringBuilder();

        result.Append("{");
        result.Append("\"").Append("testProtocol").Append("\":").Append(this.testProtocol != "" ? this.testProtocol : ("\"" + "\"")).Append(",");
        result.Append("\"").Append("calibrations").Append("\":").Append(this.calibrations != "" ? this.calibrations : ("\"" + "\"")).Append(",");
        result.Append("\"").Append("reactions").Append("\":").Append(this.reactions != "" ? this.reactions : ("\"" + "\"")).Append(",");
        result.Append("\"").Append("balloonGame").Append("\":").Append(this.balloonGame != "" ? this.balloonGame : ("\"" + "\"")).Append(",");
        result.Append("\"").Append("appleGame").Append("\":").Append(this.appleGame != "" ? this.appleGame : ("\"" + "\"")).Append(",");
        result.Append("\"").Append("colorGame").Append("\":").Append(this.colorGame != "" ? this.colorGame : ("\"" + "\"")).Append(",");
        result.Append("\"").Append("jumpGame").Append("\":").Append(this.jumpGame != "" ? this.jumpGame : ("\"" + "\"")).Append(",");
        result.Append("\"").Append("resultCertificate").Append("\":").Append(this.resultCertificate != "" ? this.resultCertificate : ("\"" + "\""));
        result.Append("}");

        JsonIO.save(this.folder + Const.ONEFILENAME + Const.TXTFILE, result.ToString());

        return result.ToString();
    }



}
