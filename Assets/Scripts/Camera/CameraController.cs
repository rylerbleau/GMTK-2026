using Unity.Cinemachine;
using UnityEngine;


public struct CameraMovement
{
    public Vector3 startPos;
    public Vector3 endPos;
    public float timeToTraverse;
    public float targetOrtho;

    public CameraMovement(Vector3 _startPos, Vector3 _endPos, float _timeToTraverse, float _targetOrtho)
    {
        startPos = _startPos;
        endPos = _endPos;
        timeToTraverse = _timeToTraverse;
        targetOrtho = _targetOrtho;

    }
}

public class CameraController : MonoBehaviour
{

    float targetOrtho;

    [SerializeField] private CinemachineCamera cinemachineCam;
    private CameraMovement activeCameraMovement;


    private void Start()
    {
        targetOrtho = cinemachineCam.Lens.OrthographicSize;
    }
    public void StartCameraMovement(CameraMovement _movement)
    {

    }

    public void SetTrackingTarget(Transform _target)
    {
        CameraTarget camTarget = new CameraTarget();
        camTarget.TrackingTarget = _target;
        cinemachineCam.Target = camTarget;
    }

    public void SetTargetOrtho(float _ortho)
    {
        targetOrtho = _ortho;
    }


    public void LerpOrtho(float dt)
    {
        cinemachineCam.Lens.OrthographicSize = Mathf.Lerp(cinemachineCam.Lens.OrthographicSize, targetOrtho, 0.25f);
    }

    private void FixedUpdate()
    {
        if (targetOrtho != cinemachineCam.Lens.OrthographicSize) LerpOrtho(Time.deltaTime);
    }

}
