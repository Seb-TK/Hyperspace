using System.Collections.Generic;
using UnityEngine;

public class ObjectCrossSectionRenderer : MonoBehaviour
{
    public List<GameObject> intersectingGOs = new List<GameObject>();
    private WorldPlane worldPlane;

    void Start()
    {
        worldPlane = FindAnyObjectByType<WorldPlane>();
    }

    void Update()
    {
        for(int i = 0; i < intersectingGOs.Count; i++)
        {
            Mesh objMesh = intersectingGOs[i].GetComponent<MeshFilter>().sharedMesh;
            Vector3[] vertices = objMesh.vertices;
            int[] triangles = objMesh.triangles;
            for(int v = 0; v < vertices.Length; v++)
            {
                vertices[v] = intersectingGOs[i].transform.TransformPoint(vertices[v]);
            }
            for(int t = 0;  t< triangles.Length; t += 3)
            {
                for(int v = 0; v < 3; v++)
                {
                    Vector3 pointA = vertices[triangles[t + v]];
                    Vector3 pointB = vertices[triangles[t + (v + 1) % 3]];
                    float dimensionLocation = worldPlane.dimensionLocation;
                    float isNegPointA = pointA.z - dimensionLocation;
                    float isNegPointB = pointB.z - dimensionLocation;
                    float isCrossing = isNegPointA * isNegPointB;

                    if (isCrossing < 0f)
                    {
                        float intersectZ = Mathf.InverseLerp(pointA.z,pointB.z,dimensionLocation);
                        Vector3 intersectPoint = Vector3.Lerp(pointA,pointB,intersectZ);
                        Gizmos.color = Color.white;
                        Debug.Log("drawing");
                        DrawX(intersectPoint,0.1f,Color.white);
                        DrawX(Vector3.zero,0.1f,Color.white);
                    }
                }
            }
        }

    void DrawX(Vector3 pos, float size, Color color)
    {
        Debug.DrawLine(pos - Vector3.right * size, pos + Vector3.right * size, color);
        Debug.DrawLine(pos - Vector3.up * size, pos + Vector3.up * size, color);
    }
    }
}
