using UnityEngine;



public enum GAME_STATE
{
    PAUSED,
    BUILD,
    SHIP
}
public class GameManager : MonoBehaviour
{


    public GAME_STATE State;

    public delegate void OnStartBuildMode();
    public OnStartBuildMode onStartBuildMode;

    public delegate void OnStartShipMode();
    public OnStartShipMode onStartShipMode;

    


    public static GameManager instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        State = GAME_STATE.PAUSED;
        if(instance == null)
        {
            instance = this;
        }
    }



    public void EnterBuildMode()
    {
        State = GAME_STATE.BUILD;
        onStartBuildMode?.Invoke();
    }

    public void EnterShipMode()
    {
        State = GAME_STATE.SHIP;
        onStartShipMode?.Invoke();
    }
}
