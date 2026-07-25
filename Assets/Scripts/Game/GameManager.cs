using System.Collections;
using UnityEditor;
using UnityEngine;



public enum GAME_STATE
{
    PAUSED,
    BUILD,
    SHIP,
    TRANSITION
}
public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject endLevelTarget;
    [SerializeField] private GameObject startLevelTransform;
    [SerializeField] private CameraController cameraController;


    public GAME_STATE State { get;private set; }

    public delegate void OnStartBuildMode();
    public OnStartBuildMode onStartBuildMode;

    public delegate void OnPrepareForBuildMode();
    public OnStartBuildMode onPrepareForBuildMode;

    public delegate void OnStartShipMode();
    public OnStartShipMode onStartShipMode;

    public delegate void OnStartGame();
    public OnStartGame onStartGame; 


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

        cameraController.StartCameraMovement("Default");
    }

    public void PrepareForBuildMode()
    {
        State = GAME_STATE.TRANSITION;
        onPrepareForBuildMode?.Invoke();

        cameraController.StartCameraMovement("LevelOverview");
        StartCoroutine(PauseOnLevelView());
    }

    IEnumerator PauseOnLevelView()
    {
        yield return new WaitForSeconds(3);

        EnterBuildMode();
    }

    public void EnterShipMode()
    {

        State = GAME_STATE.SHIP;
        onStartShipMode?.Invoke();

        cameraController.StartCameraMovement("LevelOverview");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void StartGame()
    {
        onStartGame?.Invoke();
    }

    
}
