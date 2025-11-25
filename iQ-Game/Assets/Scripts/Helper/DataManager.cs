using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class DataManager : MonoBehaviour 
{

	public bool saveReceiver(String s)
	{
		var path = System.IO.Path.Combine(Application.persistentDataPath, "sole");
		var file = string.Format("foottap-input.xml");
		file = System.IO.Path.Combine(path, file);
		XmlIO.Save<String>(file, s);
		return true;
	}
	

}
