using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public struct Edge
{
    public Vector3 start;
    public Vector3 end;
    public Vector3 normal;
    public bool isValid;

    public Edge(Vector3 s, Vector3 e)
    {
        isValid = true;

        start = s;
        end = e;

        Vector3 v = e - s;
        normal = new Vector3(-v.y, v.x, 0);
    }

    

    
}


[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ShipMeshGenerator : MonoBehaviour
{
    private Vector3[] vertices;
    private Vector2[] verticesVec2;
    private Vector2[] uvs;
    private int[] triangles;
    private Edge[] edges;

    public string meshName = "Runtime2DShape";


    public Color shipColour;
  

    private void Start()
    {
        
        GameManager.instance.onPrepareForBuildMode += GenerateMesh;
        PrepareMesh();

    }

    private void OnDisable()
    {
        GameManager.instance.onPrepareForBuildMode -= GenerateMesh;

    }

    public void PrepareMesh()
    {
       
       


        vertices = new Vector3[]

        {
            new Vector3(0, 0, 0), 
            new Vector3(0, 1, 0),
            new Vector3(0,2,0),
            new Vector3(0,3,0),
            new Vector3(0,4,0),
            new Vector3(1,4,0),
            new Vector3(1,3,0),
            new Vector3(1,2,0),

            new Vector3(1, 1, 0), 
            new Vector3(1, 0, 0),
            new Vector3(1, -1, 0),
            new Vector3(0,-1,0),
            new Vector3(-1,-1,0),
            new Vector3(-2,-1,0),
            new Vector3(-3,-1,0),
            new Vector3(-4,-1,0),
            new Vector3(-5,-1,0),
            new Vector3(-5,0,0),
            new Vector3(-4,0,0),
            new Vector3(-3,0,0),
            new Vector3(-2,0,0),
            new Vector3(-1,0,0),

        };

        


        GenerateVerticesVec2();
        GenerateUVs();
        GenerateTriangles();
        GenerateEdges();
    }

    private void GenerateMesh()
    {
        // square
        Mesh mesh = new Mesh();
        mesh.name = meshName;

        GetComponent<PolygonCollider2D>().SetPath(0, verticesVec2);

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        //mesh.uv = uvs;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshRenderer>().material.color = shipColour;

    }


    public void ResetMesh()
    {
        MeshFilter mf = GetComponent<MeshFilter>();

        if(mf.mesh != null)
        {
            Destroy(mf.mesh);
            mf.sharedMesh = null;
        }
        PrepareMesh();

    }

    private void GenerateEdges()
    {
        edges = new Edge[vertices.Length];

        for (int i = 0; i < edges.Length; i++)
        {
            int s = i;
            int e = i >= vertices.Length-1 ? 0 : i + 1;   // loop back around
            edges[i] = new Edge(vertices[s], vertices[e]);
        }
    }

    private void GenerateVerticesVec2()
    {
        verticesVec2 = new Vector2[vertices.Length];
        for(int i = 0; i<vertices.Length; i++)
        {
            int j = vertices.Length - 1 - i;
            verticesVec2[i] = new Vector2(vertices[i].x, vertices[i].y);
        }
       
    }

    private void GenerateTriangles()
    {

        Triangulator tr = new Triangulator(verticesVec2);
        triangles = tr.Triangulate();
        /*triangles = new int[vertices.Length * 3];
        int triangleCount = 0;


        for (int i = 0; i < vertices.Length; i++)
        {
            int startingIndex = i + (triangleCount * 3);
            for(int j = 0; j < 3; j++)
            {
                int vertexIndex = i + j;
                if(vertexIndex >= vertices.Length - 1) vertexIndex = vertexIndex - vertices.Length - 1;
                triangles[startingIndex + j] = vertexIndex;
            }
            triangleCount++;
        }*/
    }

    private void GenerateUVs()
    {
        uvs = new Vector2[vertices.Length];
        for(int i = 0; i < vertices.Length; i++)
        {
            uvs[i] = new Vector2(vertices[i].x, vertices[i].y);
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
