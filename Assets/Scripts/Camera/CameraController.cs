using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;


public struct CamMoveData
{
    public Transform trackingTarget;
    public float targetOrtho;

    public CamMoveData(Transform _trackingTarget, float _targetOrtho)
    {
        trackingTarget = _trackingTarget;
        targetOrtho = _targetOrtho;

    }
}

public class CameraController : MonoBehaviour
{

    [SerializeField] public Dictionary<string, CamMoveData> cameraTargets = new Dictionary<string, CamMoveData>();
    [SerializeField] private List<Transform> camMovementTransforms = new List<Transform>();

    float targetOrtho;

    [SerializeField] private CinemachineCamera cinemachineCam;

    private CamMoveData buildCamData;
    private CamMoveData shipCamData;


    private void Start()
    {
        targetOrtho = cinemachineCam.Lens.OrthographicSize;
        buildCamData = new CamMoveData(cinemachineCam.Target.TrackingTarget, cinemachineCam.Lens.OrthographicSize);
        shipCamData = buildCamData;
        shipCamData.targetOrtho *= 1.5f;

        CameraMovement[] children = GetComponentsInChildren<CameraMovement>(true);

        foreach (CameraMovement child in children)
        {
            cameraTargets.Add(child.gameObject.name, child.GetCamMoveData());
        }
        
        cameraTargets.Add("Build", buildCamData);
        cameraTargets.Add("Ship", shipCamData);
       

        
    }
    public void StartCameraMovement(string key)
    {

        CamMoveData movement = new CamMoveData();

        
        if (cameraTargets.TryGetValue(key, out CamMoveData _movement))
        {
            movement = _movement;

        }

        else Debug.LogError("No Such CamMoveData");

        CameraTarget camTarget = new CameraTarget();
        camTarget.TrackingTarget = movement.trackingTarget;
        cinemachineCam.Target = camTarget;

        targetOrtho = movement.targetOrtho;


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
