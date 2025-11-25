using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ReactionDataSet : IJsonInterface
{
    private List<ReactionDataArray> reactionDataArrays;

    public ReactionDataSet()
    {
        this.reactionDataArrays = new List<ReactionDataArray>();
    }

    public void add(ReactionDataArray reaction)
    {
        this.reactionDataArrays.Add(reaction);
    }

    public string ToJsonString()
    {



        var json = JsonHelper.ListToJSON<ReactionDataArray>(this.reactionDataArrays, "records");
        //Debug.Log(json);
        return json;
    }


}
