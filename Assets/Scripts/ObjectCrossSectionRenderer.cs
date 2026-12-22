using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectCrossSectionRenderer : MonoBehaviour
{
    public List<GameObject> intersectingGOs = new List<GameObject>();
    private WorldPlane worldPlane;
    private List<Vector3> intersectPoints;
    Mesh mesh;

    void Start()
    {
        worldPlane = FindAnyObjectByType<WorldPlane>();
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
    }

    void Update()
    {
        FindIntersectPoints();
    }

    void FindIntersectPoints()
    {
        for(int i = 0; i < intersectingGOs.Count; i++)
        {
            Vector3[] vertices = intersectingGOs[i].GetComponent<MeshFilter>().mesh.vertices;
            int[] triangles = intersectingGOs[i].GetComponent<MeshFilter>().mesh.triangles;
            for(int v = 0; v < vertices.Length; v++)
            {
                vertices[v] = intersectingGOs[i].transform.TransformPoint(vertices[v]);
            }

            //loop through every edge
            //check if an edge is intersecting
            //if it's intersecting, check where it's intersecting
            //place a point there
            for(int v = 0; v < vertices.Length; v += 3)
            {
                for(int t = 0; t < 3; t++)
                {
                    Vector3 pointA = vertices[v+t];
                    Vector3 pointB;
                    if(t == 2)
                    {
                        pointB = vertices[v];
                    }
                    else
                    {
                        pointB = vertices[v+t+1];
                    }
                    float isNegPointA =  pointA.z - worldPlane.dimensionLocation;
                    float isNegPointB =  pointB.z - worldPlane.dimensionLocation;
                    if(isNegPointA * isNegPointB < 0)
                    {
                        //find intersect point
                        float intersectPointRatio = Mathf.InverseLerp(pointA.z, pointB.z, worldPlane.dimensionLocation);
                        Vector3 intersectPoint = Vector3.Lerp(pointA,pointB,intersectPointRatio);
                        intersectPoints.Add(intersectPoint);
                        DrawX(intersectPoint, 0.1f, Color.white);
                    }
                }

            }
        }
    }

    void DrawMesh()
    {
        
    }


    void DrawX(Vector3 pos, float size, Color color)
    {
        Debug.DrawLine(pos - Vector3.right * size, pos + Vector3.right * size, color);
        Debug.DrawLine(pos - Vector3.up * size, pos + Vector3.up * size, color);
    }
}
