using System.Collections;
using UnityEngine;

public class SplashUIManager : MonoBehaviour
{
    [SerializeField] private UIPlanetRotate planet;
    [SerializeField] private UIPlanetRotate logo;

    [SerializeField] private UIButtonOrbit button1;
    [SerializeField] private UIButtonOrbit button2;
    [SerializeField] private UIButtonOrbit button3; 

    [SerializeField] private float timeToPrepare;

    private void Start()
    {
        GameManager.instance.onStartGame += GetRidOfUI;
        GameManager.instance.onBeginMainMenu += StartUI;
    }

    private void OnDisable()
    {

        GameManager.instance.onStartGame -= GetRidOfUI;
        GameManager.instance.onBeginMainMenu -= StartUI;

    }

    private void GetRidOfUI()
    {
        planet.GetRidOfUI();
        logo.GetRidOfUI();
        button1.gameObject.SetActive(false);
        button2.gameObject.SetActive(false);
        button3.gameObject.SetActive(false);
        StartCoroutine(DelayedCall());
    }

    private void StartUI()
    {

        Debug.Log("starting ui");
        planet.ResetUI();
        planet.gameObject.SetActive(true);
        logo.ResetUI();
        logo.gameObject.SetActive(true);
        button1.ResetUI();
        button1.gameObject.SetActive(true);
        button2.ResetUI();
        button2.gameObject.SetActive(true);
        button3.ResetUI();
        button3.gameObject.SetActive(true);

    }

    IEnumerator DelayedCall()
    {
        yield return new WaitForSeconds(timeToPrepare);

        StartBuildMode();
    }

    void StartBuildMode()
    {
        Debug.Log("PREPARE BUILD MODE");
        planet.gameObject.SetActive(false);
        logo.gameObject.SetActive(false);
        GameManager.instance.StartLevel();
    }
}
