using System.Collections;
using UnityEngine;

public class SplashUIManager : MonoBehaviour
{
    [SerializeField] private UIPlanetRotate planet;
    [SerializeField] private UIButtonOrbit button1;
    [SerializeField] private UIButtonOrbit button2;


    private void Start()
    {
        GameManager.instance.onStartGame += GetRidOfUI;
    }

    private void OnDisable()
    {
        GameManager.instance.onStartGame -= GetRidOfUI;

    }

    private void GetRidOfUI()
    {
        planet.GetRidOfUI();
        button1.GetRidOfUI();
        button2.GetRidOfUI();
    }

    IEnumerator DelayedCall(float delay)
    {
        yield return new WaitForSeconds(delay);

        StartBuildMode();
    }

    void StartBuildMode()
    {
        GameManager.instance.PrepareForBuildMode();
    }
}
