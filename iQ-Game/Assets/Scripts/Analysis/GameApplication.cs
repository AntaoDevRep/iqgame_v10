using UnityEngine;
using System.Collections;

public class GameElement : MonoBehaviour
{
    public GameApplication app { get { return GameObject.FindObjectOfType<GameApplication>(); } }
}


public class GameApplication : MonoBehaviour
{
    public GameModel gamemodel;
    public GameController gamecontroller;
    public MyReceiver datareceiver;
    public GameView gameview;
	
}
