using UnityEngine;
using UnityEngine.UI;

public class BuildMenuManager : MonoBehaviour
{
    [SerializeField] private Image menu;
    //[SerializeField] private Image menuItemPrefab;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button retryButton;


    private void Start()
    {
        
        menu.gameObject.SetActive(false);
        retryButton.gameObject.SetActive(false);
        
        GameManager.instance.onStartBuildMode += StartBuildMode;
        BuildController.instance.onPieceAttachedCursor += ToggleCancelButton;
        GameManager.instance.onStartShipMode += StartShipMode;
        GameManager.instance.onLevelComplete += HideRetryButton;
       

    }

    private void OnDisable()
    {
        GameManager.instance.onStartBuildMode -= StartBuildMode;
        BuildController.instance.onPieceAttachedCursor -= ToggleCancelButton;
        GameManager.instance.onStartShipMode -= StartShipMode;
        GameManager.instance.onLevelComplete -= HideRetryButton;



    }

    private void StartBuildMode()
    {
        menu.gameObject.SetActive(true);
    }

    private void StartShipMode()
    {
        Debug.Log("StartShipMode");

        retryButton.gameObject.SetActive(true);
        menu.gameObject.SetActive(false);

    }

    public void RetryButtonPressed()
    {
        HideRetryButton();
        GameManager.instance.RetryLevel();

    }

    public void HideRetryButton()
    {

        Debug.Log("Before: " + retryButton.gameObject.activeSelf);

        retryButton.gameObject.SetActive(false);

        Debug.Log("After: " + retryButton.gameObject.activeSelf);
        //Debug.Log("HIDING CAN YOUI FIND ME");
        retryButton.gameObject.SetActive(false);

    }


    public void AttachBuildPieceToCursor(GameObject prefab)
    {
      
        BuildController.instance.SetAttachedPiece(prefab);
    }

    public void ToggleCancelButton(bool enabled)
    {
        cancelButton.gameObject.SetActive(enabled);
        
    }

    public void CancelButtonPressed()
    {
        BuildController.instance.CancelAttachedPiece();
    }

    
}
