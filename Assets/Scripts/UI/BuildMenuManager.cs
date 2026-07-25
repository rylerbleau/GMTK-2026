using UnityEngine;
using UnityEngine.UI;

public class BuildMenuManager : MonoBehaviour
{
    [SerializeField] private Image menu;
    //[SerializeField] private Image menuItemPrefab;
    [SerializeField] private Button cancelButton;


    private void Start()
    {
        
        menu.gameObject.SetActive(false);
        
        GameManager.instance.onStartBuildMode += StartBuildMode;
        BuildController.instance.onPieceAttachedCursor += ToggleCancelButton;
        GameManager.instance.onStartShipMode += StartShipMode;

    }

    private void OnDisable()
    {
        GameManager.instance.onStartBuildMode -= StartBuildMode;
        BuildController.instance.onPieceAttachedCursor -= ToggleCancelButton;
        GameManager.instance.onStartShipMode -= StartShipMode;


    }

    private void StartBuildMode()
    {
        menu.gameObject.SetActive(true);
    }

    private void StartShipMode()
    {
        menu.gameObject.SetActive(false);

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
