using System.Collections;
using UnityEditor;
using UnityEngine;



public enum GAME_STATE
{
    MAIN_MENU,
    BUILD,
    SHIP,
    PRESENT_LEVEL,
    LEVEL_COMPLETE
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

    public delegate void OnLevelComplete();
    public OnStartGame onLevelComplete;

    public delegate void OnBeginMainMenu();
    public OnLevelComplete onBeginMainMenu;

    public delegate void OnSpawnLevel();
    public OnLevelComplete onSpawnLevel;

    public delegate void OnRetryLevel();
    public OnRetryLevel onRetryLevel;


    public static GameManager instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        State = GAME_STATE.MAIN_MENU;
        if(instance == null)
        {
            instance = this;
        }
    }



    public void EnterBuildMode()
    {
        State = GAME_STATE.BUILD;
        onStartBuildMode?.Invoke();

        cameraController.StartCameraMovement("Build");
    }

    public void StartLevel()
    {
        State = GAME_STATE.PRESENT_LEVEL;
        onPrepareForBuildMode?.Invoke();
        onSpawnLevel?.Invoke();

        cameraController.StartCameraMovement("LevelOverview");
        StartCoroutine(PauseOnLevelView());
    }

    public void RetryLevel()
    {
        State = GAME_STATE.PRESENT_LEVEL;
        cameraController.StartCameraMovement("LevelOverview");
        onRetryLevel?.Invoke();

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

        cameraController.StartCameraMovement("Ship");
    }

    public void LevelCompleted()
    {
        State = GAME_STATE.LEVEL_COMPLETE;
        onLevelComplete?.Invoke();
        Debug.Log("GAME WON");
    }

    public void BeginMainMenu()
    {
        State = GAME_STATE.MAIN_MENU;
        onBeginMainMenu?.Invoke();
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
