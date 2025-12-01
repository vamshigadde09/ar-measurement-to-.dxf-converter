using UnityEngine;
using TMPro;

/// <summary>
/// Visual marker component for placed AR points
/// Displays point number and provides visual feedback
/// </summary>
public class PointMarker : MonoBehaviour
{
    [Header("Visual Elements")]
    [Tooltip("Text component displaying point number")]
    public TextMeshPro pointNumberText;
    
    [Tooltip("Visual indicator (sphere, cube, etc.)")]
    public GameObject visualIndicator;
    
    [Header("Appearance")]
    [Tooltip("Color of the point marker")]
    public Color markerColor = Color.green;
    
    [Tooltip("Scale of the marker")]
    public float markerScale = 0.1f;

    private int pointNumber = 0;

    void Start()
    {
        // Setup visual appearance
        if (visualIndicator != null)
        {
            // Set color if renderer exists
            Renderer renderer = visualIndicator.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = markerColor;
            }
        }
        
        // Scale the marker
        transform.localScale = Vector3.one * markerScale;
    }

    /// <summary>
    /// Sets the point number and updates the label
    /// </summary>
    public void SetPointNumber(int number)
    {
        pointNumber = number;
        
        if (pointNumberText != null)
        {
            pointNumberText.text = number.ToString();
        }
    }

    /// <summary>
    /// Gets the current point number
    /// </summary>
    public int GetPointNumber()
    {
        return pointNumber;
    }

    /// <summary>
    /// Highlights the marker (e.g., when selected)
    /// </summary>
    public void Highlight(bool highlight)
    {
        if (visualIndicator != null)
        {
            Renderer renderer = visualIndicator.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = highlight ? Color.yellow : markerColor;
            }
        }
    }
}

