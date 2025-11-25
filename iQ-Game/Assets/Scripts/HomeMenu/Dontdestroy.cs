using UnityEngine;
using UnityEngine.SceneManagement;

public class Dontdestroy : Singleton<Dontdestroy>
{
    [Header("Last Scene")]
    public int LastScene;
    // Use this for initialization
    void Awake()
    {
        DontDestroyOnLoad(this);
    }

    void Start()
    {
        //int sceneLoaded = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    void Update()
    {

    }


    public int GetLastScene()
    {
        return PlayerPrefs.GetInt("Scene");
    }

    //runs a lot of time during navigation
    public void SaveSceneIndex()
    {
        PlayerPrefs.SetInt("Scene", SceneManager.GetActiveScene().buildIndex);

        ////Return_Scene = SceneManager.GetActiveScene().name;
        //LastScene = SceneManager.GetActiveScene().buildIndex;
        //Debug.Log("I am update during navigation");

        //return true;
    }
}
