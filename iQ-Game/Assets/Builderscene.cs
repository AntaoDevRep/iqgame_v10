using UnityEngine;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class Builderscene : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
#if UNITY_EDITOR
        for (int i = 0; i < UnityEditor.EditorBuildSettings.scenes.Length; i++) { Debug.Log(string.Format("scene {0} enabled: {1}", UnityEditor.EditorBuildSettings.scenes[i].path, UnityEditor.EditorBuildSettings.scenes[i].enabled)); }
#endif
    }
}
