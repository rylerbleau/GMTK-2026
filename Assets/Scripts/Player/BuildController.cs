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
    private GameObject snapMarkerObject;
    private int snapEdgeIndex;
    [SerializeField] private GameObject snapMarkerPrefab;
    private SnapMarker snapMarker;
    [SerializeField] private int snapPointsPerEdge = 4;
    [SerializeField] private float snapPointInterval = 0.25f;

    public delegate void OnPieceAttachedCursor(bool attached);
    public OnPieceAttachedCursor onPieceAttachedCursor;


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
        snapMarkerObject = Instantiate(snapMarkerPrefab);
        snapMarkerObject.SetActive(false);
        snapMarker = snapMarkerObject.GetComponent<SnapMarker>();
        GameManager.instance.onStartBuildMode += StartBuildMode;

        if(snapPointsPerEdge > 0)
        {
            snapPointInterval = 1.0f/(snapPointsPerEdge+1);
        }

        snapEdgeIndex = -1;
    }

    private void OnRightClick()
    {
        CancelAttachedPiece();
    }

    public void CancelAttachedPiece()
    {
        if (attachedPiece == null) return;
        Destroy(attachedPiece.gameObject);
        attachedPiece = null;
        onPieceAttachedCursor?.Invoke(false);
    }

    
        
    private void OnLeftClick()
    {
        PlacePiece();
    }

    private void PlacePiece()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        if (attachedPiece == null) return;

        if (!edges[snapEdgeIndex].isValid) return;

        attachedPiece.transform.SetParent(transform, false);
        for (int i = 0; i < activePieces.Length; i++)
        {
            if (activePieces[i] == null)
            {
                activePieces[i] = attachedPiece;
                edges[snapEdgeIndex].isValid = false;
                break;
            }

        }

        onPieceAttachedCursor?.Invoke(false);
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
        onPieceAttachedCursor?.Invoke(true);
        
    }


    private bool GetClosestEdge(out Vector3 closestPoint, out Vector3 normal, out int edgeIndex)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        int closestEdgeIndex = -1;
        closestPoint = Vector3.positiveInfinity;
        normal = Vector3.zero;
        float bestDistance = Mathf.Infinity;
        bool foundPoint = false;
        edgeIndex = -1;

        for (int i = 0; i < edges.Length; i++)
        {

            Edge curEdge = edges[i];
            Vector3 AB = curEdge.end - curEdge.start;
            Vector3 AM = worldPos - curEdge.start;

            float t = Vector3.Dot(AM, AB) / AB.sqrMagnitude;

            t = Mathf.Clamp01(t);
            t = Mathf.Round(t / snapPointInterval) * snapPointInterval;
            if(t == 1.0f) t = 1.0f - snapPointInterval;
            else if(t == 0.0f) t = 0.0f + snapPointInterval;

            Vector3 currentPoint = curEdge.start + AB * t;

            float distance = Vector3.Distance(worldPos, currentPoint);

            Vector3 edgeDirection = AB.normalized;
            Vector3 currentNormal = new Vector3(-edgeDirection.y, edgeDirection.x, 0);
                

            Vector3 midpoint = (curEdge.start + curEdge.end) * 0.5f;
            if (Vector3.Dot(currentNormal, midpoint - meshCenter) < 0)
            {
                currentNormal = -currentNormal;
            }
            currentNormal = edges[i].normal; // ?

            if (distance < bestDistance && distance <= maxSnapDistance)
            {
                bestDistance = distance;
                closestEdgeIndex = i;
                closestPoint = currentPoint;
                normal = currentNormal;
                foundPoint = true;
                edgeIndex = i;
                
            }
        }

        
        Debug.DrawLine(worldPos, closestPoint, Color.red);
        return foundPoint;
        
    }


    private void HandleSnapping()   // called every frame
    {
        if (GetClosestEdge(out Vector3 closestPoint, out Vector3 normal, out int _snapEdgeIndex))
        {

            Debug.Log("snapping");
            snapMarkerObject.SetActive(true);
            snapMarkerObject.transform.position = closestPoint;
            snapEdgeIndex = _snapEdgeIndex;
            float angle = Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg;

            snapMarkerObject.transform.rotation = Quaternion.Euler(0, 0, angle + 90f);

            if (edges[snapEdgeIndex].isValid)  snapMarker.SetColour(Color.green); 
            else  snapMarker.SetColour(Color.red); 

        }
        else
        {
            Debug.Log("not snapping");
            snapMarkerObject.SetActive(false);
            snapEdgeIndex = -1;
        }
    }

    private void PieceFollowCursor() // called every frame
    {
        if (attachedPiece == null) return;

        attachedPiece.transform.position = snapMarkerObject.transform.position;
        attachedPiece.transform.rotation = snapMarkerObject.transform.rotation;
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
 