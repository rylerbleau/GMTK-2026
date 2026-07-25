using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class BuildController : MonoBehaviour
{
    private PlayerControls playerControls;
    private Edge[] edges;
    private Vector3 meshCenter;
    private GameObject snapMarker;
    [SerializeField] private GameObject snapMarkerPrefab;
    [SerializeField] private int snapPointsPerEdge = 4;
    [SerializeField] private float snapPointInterval = 0.25f;


    private PieceBase[] activePieces = new PieceBase[8];

    public static BuildController instance;


    private float maxSnapDistance = 100f;

    private PieceBase attachedPiece;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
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

    private void OnRightClick()
    {
        if (attachedPiece == null) return;
        Destroy(attachedPiece.gameObject);
        attachedPiece = null;
    }

    private void OnLeftClick()
    {
        if(attachedPiece == null) return;

        attachedPiece.transform.SetParent(transform, false);
        for(int i = 0; i < activePieces.Length; i++)
        {
            if (activePieces[i] == null)
            {
                activePieces[i] = attachedPiece;
                break;
            }

        }


        attachedPiece = null;
    }

    private void OnDisable()
    {
        GameManager.instance.onStartBuildMode += StartBuildMode;

    }


    public PieceBase[] GetActivePieces()
    {
        return activePieces;
    }

    private void StartBuildMode()
    {
        ShipMeshGenerator shipMeshGenerator = this.GetComponent<ShipMeshGenerator>();   
        edges = shipMeshGenerator.GetEdges();
        meshCenter = shipMeshGenerator.CalculateCenter();

        GetComponent<Rigidbody2D>().centerOfMass = meshCenter;

    }

    public void SetAttachedPiece(GameObject prefab)
    {
        GameObject g = Instantiate(prefab);
        attachedPiece = g.GetComponent<PieceBase>();
        
        
    }


    private bool GetClosestEdge(out Vector3 closestPoint, out Vector3 normal)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        int closestEdgeIndex = -1;
        closestPoint = Vector3.positiveInfinity;
        normal = Vector3.zero;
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

            Vector3 edgeDirection = AB.normalized;
            Vector3 currentNormal = new Vector3(-edgeDirection.y, edgeDirection.x, 0);

            Vector3 midpoint = (edge.start + edge.end) * 0.5f;
            if (Vector3.Dot(currentNormal, midpoint - meshCenter) < 0)
            {
                currentNormal = -currentNormal;
            }


            if (distance < bestDistance && distance <= maxSnapDistance)
            {
                bestDistance = distance;
                closestEdgeIndex = i;
                closestPoint = currentPoint;
                normal = currentNormal;
                foundPoint = true;
                
            }
        }

        
        Debug.DrawLine(worldPos, closestPoint, Color.red);
        return foundPoint;
        
    }


    private void HandleSnapping()   // called every frame
    {
        if (GetClosestEdge(out Vector3 closestPoint, out Vector3 normal))
        {
            Debug.Log("snapping");
            snapMarker.SetActive(true);
            snapMarker.transform.position = closestPoint;
            float angle = Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg;

            snapMarker.transform.rotation = Quaternion.Euler(0, 0, angle + 90f);


        }
        else
        {
            Debug.Log("not snapping");
            snapMarker.SetActive(false);
        }
    }

    private void PieceFollowCursor() // called every frame
    {
        if (attachedPiece == null) return;

        attachedPiece.transform.position = snapMarker.transform.position;
        attachedPiece.transform.rotation = snapMarker.transform.rotation;
    }

    private void FixedUpdate()
    {
        if(GameManager.instance.State == GAME_STATE.BUILD)
        {
            HandleSnapping();
            PieceFollowCursor();
        }

        
    }
}
 