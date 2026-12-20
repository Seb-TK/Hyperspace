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
            Vector3[] vertices = intersectingGOs[i].GetComponent<ObjectBehavior>().vertices;
            int[] triangles = intersectingGOs[i].GetComponent<ObjectBehavior>().triangles;
            for(int t = 0;  t< triangles.Length; t += 3)
            {
                for(int v = 0; v < vertices.Length; v++)
                {
                    Vector3 pointA = vertices[t + v];
                    Vector3 pointB = vertices[t + (v + 1) % 3];
                    float dimensionLocation = worldPlane.dimensionLocation;
                    float isNegPointA = dimensionLocation - pointA.z;
                    float isNegPointB = dimensionLocation - pointB.z;
                    float isCrossing = isNegPointA * isNegPointB;
                    if (isCrossing > 0)
                    {
                        float intersectZ = Mathf.InverseLerp(pointA.z,pointB.z,dimensionLocation);
                        Vector3 intersectPoint = Vector3.Lerp(pointA,pointB,intersectZ);
                        Gizmos.color = Color.white;
                        Debug.Log("drawing");
                        Gizmos.DrawSphere(intersectPoint,0.1f);
                        Gizmos.DrawSphere(Vector3.zero,0.1f);
                    }
                }
            }
        }
    }
}
