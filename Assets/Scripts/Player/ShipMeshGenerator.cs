using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public struct Edge
{
    public Vector3 start;
    public Vector3 end;

    public Edge(Vector3 s, Vector3 e)
    {
        start = s;
        end = e;
    }

    

    
}


[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ShipMeshGenerator : MonoBehaviour
{
    private Vector3[] vertices;
    private Vector2[] uvs;
    private int[] triangles;
    private Edge[] edges;

    public string meshName = "Runtime2DShape";



  

    private void Start()
    {
        
        GameManager.instance.onStartBuildMode += GenerateMesh;
        PrepareMesh();

    }

    private void OnDisable()
    {
        GameManager.instance.onStartBuildMode -= GenerateMesh;

    }

    public void PrepareMesh()
    {
        


        vertices = new Vector3[]

        {
            new Vector3(0, 0, 0), // Bottom-Left  (Index 0)
            new Vector3(0, 1, 0), // Top-Left     (Index 1)
            new Vector3(1, 1, 0), // Top-Right    (Index 2)
            new Vector3(1, 0, 0)  // Bottom-Right (Index 3)
        };

        triangles = new int[]
        {
            0, 1, 2, // First Triangle (BL -> TL -> TR)
            0, 2, 3  // Second Triangle (BL -> TR -> BR)
        };

        uvs = new Vector2[]
        {
            new Vector2(0, 0), // Vertex 0
            new Vector2(0, 1), // Vertex 1
            new Vector2(1, 1), // Vertex 2
            new Vector2(1, 0)  // Vertex 3
        };

        /*edges = new Edge[]
        {
            new Edge(vertices[0], vertices[1]),
            new Edge(vertices[1], vertices[2]),
            new Edge(vertices[2], vertices[3]),
            new Edge(vertices[3], vertices[0]),



        };*/

        PrepareEdgeData();
    }

    private void GenerateMesh()
    {
        // square
        Mesh mesh = new Mesh();
        mesh.name = meshName;



        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshRenderer>().material.color = Color.red;

    }

    private void PrepareEdgeData()
    {
        edges = new Edge[vertices.Length];

        for (int i = 0; i < edges.Length; i++)
        {
            int s = i;
            int e = i >= vertices.Length-1 ? 0 : i + 1;   // loop back around
            edges[i] = new Edge(vertices[s], vertices[e]);
        }
    }

    public Edge[] GetEdges()
    {

        return edges;
    
    }

    public Vector3 CalculateCenter()
    {
        Vector3 center = Vector3.zero;

        foreach (var v in vertices)
        {
            center += v;
        }

        center /= vertices.Length;

        return center;

    }


}
