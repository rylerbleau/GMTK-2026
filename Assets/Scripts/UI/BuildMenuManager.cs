using UnityEngine;
using UnityEngine.UI;

public class BuildMenuManager : MonoBehaviour
{
    [SerializeField] private Image menu;
    //[SerializeField] private Image menuItemPrefab;


    [SerializeField] private Sprite menuOption1;
    [SerializeField] private Sprite menuOption2;
    [SerializeField] private Sprite menuOption3;


    private void Start()
    {
        
        menu.gameObject.SetActive(false);
        
        GameManager.instance.onStartBuildMode += StartBuildMode;
    }

    private void OnDisable()
    {
        GameManager.instance.onStartBuildMode -= StartBuildMode;

    }

    private void StartBuildMode()
    {
        menu.gameObject.SetActive(true);

    }
    public void AttachBuildPieceToCursor(GameObject prefab)
    {
      
        BuildController.instance.SetAttachedPiece(prefab);
    }


}
