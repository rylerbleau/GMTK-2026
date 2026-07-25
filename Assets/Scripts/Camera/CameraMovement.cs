using UnityEngine;

public class CameraMovement : MonoBehaviour
{

    [SerializeField] private float targetOrtho;
    public CamMoveData GetCamMoveData()
    {
        return new CamMoveData(this.transform, targetOrtho);
    }
}
