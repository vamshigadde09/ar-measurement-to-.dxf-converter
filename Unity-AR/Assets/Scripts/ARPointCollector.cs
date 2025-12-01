using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// AR Point Collector - Collects 3D world-space coordinates from AR plane hit-tests
/// Compatible with DXF Converter JSON format
/// </summary>
public class ARPointCollector : MonoBehaviour
{
    [Header("AR Components")]
    [Tooltip("AR Raycast Manager for hit-testing")]
    public ARRaycastManager raycastManager;
    
    [Header("Visual Feedback")]
    [Tooltip("Prefab to instantiate at each placed point")]
    public GameObject pointPrefab;
    
    [Header("Point Collection")]
    [Tooltip("Minimum number of points required before export")]
    public int minPointsRequired = 2;
    
    // Collected points in world-space coordinates
    private List<Vector3> collectedPoints = new List<Vector3>();
    
    // Reusable list for AR raycast hits (static to avoid allocations)
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();
    
    // Reference to ARPointCollectorManager for UI updates
    private ARPointCollectorManager manager;

    void Start()
    {
        // Find the manager component
        manager = FindObjectOfType<ARPointCollectorManager>();
        
        // Validate required components
        if (raycastManager == null)
        {
            Debug.LogError("ARPointCollector: ARRaycastManager is not assigned!");
        }
        
        if (pointPrefab == null)
        {
            Debug.LogWarning("ARPointCollector: Point prefab is not assigned. Points will be collected but not visualized.");
        }
    }

    void Update()
    {
        // Handle touch input for placing points
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            // Only place point on touch down (not drag)
            if (touch.phase == TouchPhase.Began)
            {
                TryPlacePoint(touch.position);
            }
        }
        
        // Also support mouse clicks for testing in Unity Editor
        #if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            TryPlacePoint(Input.mousePosition);
        }
        #endif
    }

    /// <summary>
    /// Attempts to place a point at the screen position using AR raycast
    /// </summary>
    /// <param name="screenPos">Screen position (touch or mouse)</param>
    public void TryPlacePoint(Vector2 screenPos)
    {
        if (raycastManager == null)
        {
            Debug.LogWarning("ARPointCollector: Cannot place point - ARRaycastManager is null");
            return;
        }

        // Perform raycast against detected planes
        if (raycastManager.Raycast(screenPos, hits, TrackableType.Planes))
        {
            // Get the hit pose (position and rotation)
            Pose hitPose = hits[0].pose;
            
            // Save the world-space position
            collectedPoints.Add(hitPose.position);
            
            // Visual feedback: instantiate point prefab
            if (pointPrefab != null)
            {
                GameObject pointMarker = Instantiate(pointPrefab, hitPose.position, Quaternion.identity);
                
                // Optionally add point number label
                PointMarker marker = pointMarker.GetComponent<PointMarker>();
                if (marker != null)
                {
                    marker.SetPointNumber(collectedPoints.Count);
                }
            }
            
            // Notify manager of new point
            if (manager != null)
            {
                manager.OnPointPlaced(collectedPoints.Count);
            }
            
            Debug.Log($"Point {collectedPoints.Count} placed at: {hitPose.position}");
        }
        else
        {
            Debug.LogWarning("ARPointCollector: Raycast did not hit any AR plane. Point not placed.");
        }
    }

    /// <summary>
    /// Exports collected points to JSON format compatible with DXF Converter
    /// </summary>
    /// <returns>JSON string in format: [{ "x": 1.245, "y": 0.002, "z": -0.532 }, ...]</returns>
    public string ExportPointsToJSON()
    {
        if (collectedPoints.Count < minPointsRequired)
        {
            Debug.LogWarning($"ARPointCollector: Not enough points collected ({collectedPoints.Count}). Minimum required: {minPointsRequired}");
            return null;
        }

        // Convert Vector3 list to JSON array format
        // Unity's JsonUtility doesn't support arrays directly, so we use a wrapper
        PointList data = new PointList();
        data.points = new List<PointData>();
        
        foreach (Vector3 point in collectedPoints)
        {
            data.points.Add(new PointData
            {
                x = point.x,
                y = point.y,
                z = point.z
            });
        }
        
        // Serialize to JSON
        string json = JsonUtility.ToJson(data, true);
        
        // Extract just the points array (remove wrapper)
        // JsonUtility wraps arrays, so we need to extract the inner array
        // Format: {"points":[{...}]} -> [{...}]
        if (json.Contains("\"points\""))
        {
            // Parse and extract just the array
            int startIndex = json.IndexOf('[');
            int endIndex = json.LastIndexOf(']') + 1;
            if (startIndex >= 0 && endIndex > startIndex)
            {
                json = json.Substring(startIndex, endIndex - startIndex);
            }
        }
        
        return json;
    }

    /// <summary>
    /// Clears all collected points
    /// </summary>
    public void ClearPoints()
    {
        collectedPoints.Clear();
        
        // Destroy all point markers
        PointMarker[] markers = FindObjectsOfType<PointMarker>();
        foreach (PointMarker marker in markers)
        {
            Destroy(marker.gameObject);
        }
        
        if (manager != null)
        {
            manager.OnPointsCleared();
        }
        
        Debug.Log("ARPointCollector: All points cleared");
    }

    /// <summary>
    /// Gets the current number of collected points
    /// </summary>
    public int GetPointCount()
    {
        return collectedPoints.Count;
    }

    /// <summary>
    /// Gets a copy of all collected points
    /// </summary>
    public List<Vector3> GetPoints()
    {
        return new List<Vector3>(collectedPoints);
    }
}

/// <summary>
/// Serializable wrapper for point list (required by JsonUtility)
/// </summary>
[System.Serializable]
public class PointList
{
    public List<PointData> points;
}

/// <summary>
/// Serializable point data structure
/// </summary>
[System.Serializable]
public class PointData
{
    public float x;
    public float y;
    public float z;
}

