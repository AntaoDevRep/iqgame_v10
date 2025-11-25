using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Reflection;

public static class JsonHelper
{
    public static T[] FromJson<T>(string json)
    {
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(json);
        return wrapper.Items;
    }

    public static string ToJson<T>(T[] array)
    {
        Wrapper<T> wrapper = new Wrapper<T>();
        wrapper.Items = array;
        return JsonUtility.ToJson(wrapper);
    }

    public static string ToJson<T>(T[] array, bool prettyPrint)
    {
        Wrapper<T> wrapper = new Wrapper<T>();
        wrapper.Items = array;
        return JsonUtility.ToJson(wrapper, prettyPrint);
    }

    [Serializable]
    private class Wrapper<T>
    {
        public T[] Items;
    }

    // # region 将List<>转换为Json
    public static string ListToJSON<T>(List<T> objlist, string classname) where T : class
    {
        string result = "{";
        if (classname.Equals(string.Empty))//如果没有给定类的名称，那么自做聪明地安一个
        {
            T o = objlist[0];
            classname = o.GetType().ToString();
        }
        result += "\"" + classname + "\":[";
        bool firstline = true;//处理第一行前面不加","号

        for(int i = 0; i< objlist.Count; i++)
        {
            T oo = objlist[i];
            if (!firstline)
            {
                //result = result + "," + JsonUtility.ToJson(oo);
                result = result + "," + OneObjectToJSON<T>(oo); //implementations of {set; get;} is required
            }
            else
            {
                //result = result + JsonUtility.ToJson(oo);
                result = result + OneObjectToJSON<T>(oo); //implementations of {set; get;} is required
                firstline = false;
            }
        }
        return result + "]}";
    }

    /* A function to convert an object to json form
     * Make sure the object has implemented {set; get;},
     * otherwise, GetObjectProperty will not work!!!
     * **/
    public static string OneObjectToJSON <T>(T o) where T : class
    {
        string result = "{";
        List<string> ls_propertys = new List<string>();
        ls_propertys = GetObjectProperty<T>(o);
        for (int i= 0; i< ls_propertys.Count; i++)
        {
            string str_property = ls_propertys[i];
            if (result.Equals("{"))
            {
                result = result + str_property;
            }
            else
            {
                result = result + "," + str_property + "";
            }
        }
        return result + "}";
    }

    /* A function to get property from an object 
    * Make sure the object has implemented {set; get;},
    * otherwise, GetObjectProperty will not work!!!
    * **/
    private static List<string> GetObjectProperty<T>(T o) where T : class
    {
        List<string> propertyslist = new List<string>();
        PropertyInfo[] propertys = o.GetType().GetProperties();
        for (int i = 0; i < propertys.Length; i++) {
            PropertyInfo p = propertys[i];
            propertyslist.Add("\"" + p.Name.ToString() + "\":\"" + p.GetValue(o, null) + "\"");
        }
        return propertyslist;
    }



}
