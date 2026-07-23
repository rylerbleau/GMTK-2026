using UnityEngine;
using UnityEngine.UI;

public class BuildMenuManager : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    //[SerializeField] private Image menuItemPrefab;


    [SerializeField] private Sprite menuOption1;
    [SerializeField] private Sprite menuOption2;
    [SerializeField] private Sprite menuOption3;


    
    
    public void AttachBuildPieceToCursor(GameObject prefab)
    {
      
        BuildController.instance.SetAttachedPiece(prefab);
    }


}
