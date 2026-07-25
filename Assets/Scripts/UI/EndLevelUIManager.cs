using UnityEngine;
using System.Collections;

public class EndLevelUIManager : MonoBehaviour
{
    [SerializeField] private EndLevelUI splash;
    [SerializeField] private EndLevelUI menuButton;

    [SerializeField] private EndLevelUI nextButton;

    [SerializeField] private GameObject container;

    private void Awake()
    {
        container.SetActive(false);
    }

    private void Start()
    {
        GameManager.instance.onLevelComplete += LevelComplete;
    }

    private void OnDisable()
    {
        GameManager.instance.onLevelComplete -= LevelComplete;


    }


    private void LevelComplete()
    {
        container.SetActive(true);
        splash.StartGrow();
        menuButton.StartGrow();
        nextButton.StartGrow();


    }

    public void NavigateToMainMenu()
    {
        splash.StartShrink();
        menuButton.StartShrink();
        nextButton.StartShrink();
        StartCoroutine(WaitForUI());
    }

    IEnumerator WaitForUI()
    {
        yield return new WaitForSeconds(1);

        container.SetActive(false);
        GameManager.instance.BeginMainMenu();
    }


}
