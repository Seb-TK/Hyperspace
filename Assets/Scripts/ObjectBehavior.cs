using System;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectBehavior : MonoBehaviour
{
    
    private GameObject gameManager;
    public float objectWidth;
    public float objectHitBoxWidth;
    public float sizeChangeMultiplier;
    public float sizeChangeOffset;
    private GameObject worldPlaneGameObject;
    private Transform worldPlanePos;
    private ObjectCrossSectionRenderer crossSectionRenderer;
    private GameObject visualMesh;
    private Bounds bounds;
    public static float CollisionDistance;
    private Mesh mesh;
    public Vector3[] vertices;
    public int[] triangles;
    private bool previousIsColliding;
    private bool isColliding;
    void Awake()
    {
        CollisionDistance = 0.17f;
    }
    void Start()
    {
        worldPlanePos = FindAnyObjectByType<WorldPlane>().GameObject().transform;
        bounds = GetComponent<Collider>().bounds;
        mesh = GetComponent<MeshFilter>().sharedMesh;
        crossSectionRenderer = FindAnyObjectByType<ObjectCrossSectionRenderer>();
    }

    void OnTriggerEnter(Collider collider)
    {
        collider.gameObject.GetComponent<WorldPlane>();
        Debug.Log(gameObject);
        crossSectionRenderer.intersectingGOs.Add(gameObject);
        Debug.Log("enter");
        try
        {
            
        } 
        catch(Exception e){ Debug.Log(e);}
    }

    void OnTriggerExit(Collider collider)
    {
        try
        {
            collider.gameObject.GetComponent<WorldPlane>();
            crossSectionRenderer.intersectingGOs.Remove(gameObject);
            Debug.Log("exit");
        } 
        catch(System.Exception){}
        
    }








    // void Start()
    // {
    //     gameManager = FindAnyObjectByType<GameManager>().gameObject;
    //     worldPlaneGameObject = gameManager.GetComponent<GameManager>().worldPlane;
    //     visualMesh = transform.GetChild(0).gameObject;

    //     objectHitBoxWidth = 5;
    //     BoxCollider collider = GetComponent<BoxCollider>();
    //     collider.size = new Vector3(
    //         collider.size.x,
    //         collider.size.y,
    //         objectHitBoxWidth
    //     );
    //     displayObjectOnPlane();
    // }

    // void LateUpdate()
    // {
    //     displayObjectOnPlane();
    // }

    // void Update()
    // {
    //     ObjectCrossSectionRenderer objCrossSecRenderer = FindAnyObjectByType<ObjectCrossSectionRenderer>();
    //     objCrossSecRenderer.intersectingGameObjects.Add(gameObject);
    // }

    // void displayObjectOnPlane()
    // {
    //     Vector3 worldPlaneNormal = worldPlaneGameObject.transform.forward;
    //     Plane worldPlaneObject = new Plane(
    //         worldPlaneNormal,
    //         worldPlaneGameObject.transform.position
    //     );

    //     float distanceToPlane = worldPlaneObject.GetDistanceToPoint(transform.position);
    //     distanceToPlane = Mathf.Abs(distanceToPlane);

    //     Vector3 visualMeshScale = visualMesh.transform.localScale;

    //     if(distanceToPlane != 0)
    //     {
    //         visualMeshScale =  Vector3.one / (distanceToPlane + 1);
    //         visualMeshScale *= sizeChangeMultiplier;
    //         visualMeshScale += Vector3.one * sizeChangeOffset;
    //     }
    //     else
    //     {
    //         visualMeshScale =  Vector3.one;
    //         visualMeshScale *= sizeChangeMultiplier;
    //         visualMeshScale += Vector3.one * sizeChangeOffset;
    //     }

    //     visualMesh.transform.position = transform.position;
    //     visualMeshScale = new Vector3(
    //         visualMeshScale.x,
    //         visualMeshScale.y,
    //         1
    //     );
    //     if(visualMeshScale.x <= 0)
    //     {
    //         visualMeshScale = Vector3.zero;
    //     }
    //     visualMesh.transform.localScale = visualMeshScale;
    // }
}