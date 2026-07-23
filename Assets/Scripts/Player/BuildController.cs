using UnityEngine;
using UnityEngine.InputSystem;

public class BuildController : MonoBehaviour
{
    private PlayerControls playerControls;
    private Edge[] edges;
    private GameObject snapMarker;
    [SerializeField] private GameObject snapMarkerPrefab;
    [SerializeField] private int snapPointsPerEdge = 4;
    [SerializeField] private float snapPointInterval = 0.25f;

    private float maxSnapDistance = 100f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = new PlayerControls();
        snapMarker = Instantiate(snapMarkerPrefab); 
        snapMarker.SetActive(false);
        GameManager.instance.onStartBuildMode += StartBuildMode;

        if(snapPointsPerEdge > 0)
        {
            snapPointInterval = 1.0f/(snapPointsPerEdge+1);
        }
    }

    private void OnJump()
    {
        Debug.Log("jump");
    }

    private void OnDisable()
    {
        GameManager.instance.onStartBuildMode += StartBuildMode;

    }

    private void StartBuildMode()
    {
        edges = this.GetComponent<ShipMeshGenerator>().GetEdges();
    }

    private void EquipPiece()
    {

    }


    private bool GetClosestEdge(out Vector3 closestPoint)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        int closestEdgeIndex = -1;
        closestPoint = Vector3.positiveInfinity;
        float bestDistance = Mathf.Infinity;
        bool foundPoint = false;

        for (int i = 0; i < edges.Length; i++)
        {

            Edge edge = edges[i];
            Vector3 AB = edge.end - edge.start;
            Vector3 AM = worldPos - edge.start;

            float t = Vector3.Dot(AM, AB) / AB.sqrMagnitude;

            t = Mathf.Clamp01(t);

            t = Mathf.Round(t / snapPointInterval) * snapPointInterval;

            if(t == 1.0f) t = 1.0f - snapPointInterval;
            else if(t == 0.0f) t = 0.0f + snapPointInterval;

            Vector3 currentPoint = edge.start + AB * t;

            float distance = Vector3.Distance(worldPos, currentPoint);

            if (distance < bestDistance && distance <= maxSnapDistance)
            {
                bestDistance = distance;
                closestEdgeIndex = i;
                closestPoint = currentPoint;
                foundPoint = true;
            }
        }

        
      
        return foundPoint;
        
    }

    private void FixedUpdate()
    {
        if(GameManager.instance.State == GAME_STATE.BUILD)
        {
            if(GetClosestEdge(out Vector3 closestPoint)){
                Debug.Log("snapping");
                snapMarker.SetActive(true);
                snapMarker.transform.position = closestPoint;
            }
            else
            {
                Debug.Log("not snapping");
                snapMarker.SetActive(false);
            }
        }
    }
}
 