using UnityEngine;
using UnityEngine.UI;
using System.IO;
using TMPro;

/// <summary>
/// Manages UI and export functionality for AR Point Collector
/// Handles button interactions and JSON file export
/// </summary>
public class ARPointCollectorManager : MonoBehaviour
{
    [Header("AR Components")]
    [Tooltip("Reference to ARPointCollector component")]
    public ARPointCollector pointCollector;
    
    [Header("UI Elements")]
    [Tooltip("Text displaying point count")]
    public TextMeshProUGUI pointCountText;
    
    [Tooltip("Text displaying status messages")]
    public TextMeshProUGUI statusText;
    
    [Tooltip("Button to clear all points")]
    public Button clearButton;
    
    [Tooltip("Button to export points to JSON")]
    public Button exportButton;
    
    [Header("Export Settings")]
    [Tooltip("Filename for exported JSON file")]
    public string exportFileName = "ar_points.json";
    
    [Tooltip("Export to persistent data path (accessible by React Native app)")]
    public bool exportToPersistentPath = true;

    private int currentPointCount = 0;

    void Start()
    {
        // Find point collector if not assigned
        if (pointCollector == null)
        {
            pointCollector = FindObjectOfType<ARPointCollector>();
        }
        
        // Setup button listeners
        if (clearButton != null)
        {
            clearButton.onClick.AddListener(OnClearButtonPressed);
        }
        
        if (exportButton != null)
        {
            exportButton.onClick.AddListener(OnExportButtonPressed);
            // Disable export button until minimum points are collected
            exportButton.interactable = false;
        }
        
        // Initialize UI
        UpdateUI();
    }

    /// <summary>
    /// Called when a point is placed
    /// </summary>
    public void OnPointPlaced(int pointCount)
    {
        currentPointCount = pointCount;
        UpdateUI();
    }

    /// <summary>
    /// Called when points are cleared
    /// </summary>
    public void OnPointsCleared()
    {
        currentPointCount = 0;
        UpdateUI();
    }

    /// <summary>
    /// Updates UI elements with current state
    /// </summary>
    private void UpdateUI()
    {
        if (pointCountText != null)
        {
            pointCountText.text = $"Points: {currentPointCount}";
        }
        
        if (exportButton != null && pointCollector != null)
        {
            // Enable export button only if minimum points are collected
            exportButton.interactable = pointCollector.GetPointCount() >= 2;
        }
    }

    /// <summary>
    /// Handles clear button press
    /// </summary>
    public void OnClearButtonPressed()
    {
        if (pointCollector != null)
        {
            pointCollector.ClearPoints();
            ShowStatus("All points cleared", Color.yellow);
        }
    }

    /// <summary>
    /// Handles export button press - exports points to JSON file
    /// </summary>
    public void OnExportButtonPressed()
    {
        if (pointCollector == null)
        {
            ShowStatus("Error: ARPointCollector not found", Color.red);
            return;
        }

        string json = pointCollector.ExportPointsToJSON();
        
        if (string.IsNullOrEmpty(json))
        {
            ShowStatus("Error: Not enough points to export (minimum 2 required)", Color.red);
            return;
        }

        // Determine export path
        string filePath;
        if (exportToPersistentPath)
        {
            // Export to persistent data path (accessible by other apps)
            filePath = Path.Combine(Application.persistentDataPath, exportFileName);
        }
        else
        {
            // Export to streaming assets (for testing)
            filePath = Path.Combine(Application.streamingAssetsPath, exportFileName);
        }

        try
        {
            // Write JSON to file
            File.WriteAllText(filePath, json);
            
            ShowStatus($"✅ Exported {pointCollector.GetPointCount()} points to:\n{filePath}", Color.green);
            
            Debug.Log($"ARPointCollectorManager: Points exported to {filePath}");
            Debug.Log($"JSON Content:\n{json}");
            
            // On Android, also copy to Downloads folder for easy access
            #if UNITY_ANDROID && !UNITY_EDITOR
            CopyToDownloads(filePath, json);
            #endif
        }
        catch (System.Exception e)
        {
            ShowStatus($"❌ Export failed: {e.Message}", Color.red);
            Debug.LogError($"ARPointCollectorManager: Export failed - {e.Message}");
        }
    }

    /// <summary>
    /// Copies file to Android Downloads folder (for easy access)
    /// </summary>
    private void CopyToDownloads(string sourcePath, string jsonContent)
    {
        try
        {
            string downloadsPath = Path.Combine(
                "/storage/emulated/0/Download",
                exportFileName
            );
            
            File.WriteAllText(downloadsPath, jsonContent);
            Debug.Log($"ARPointCollectorManager: Also copied to Downloads: {downloadsPath}");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"ARPointCollectorManager: Could not copy to Downloads: {e.Message}");
        }
    }

    /// <summary>
    /// Shows a status message on the UI
    /// </summary>
    private void ShowStatus(string message, Color color)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.color = color;
        }
        
        Debug.Log($"ARPointCollectorManager: {message}");
    }

    void OnDestroy()
    {
        // Clean up button listeners
        if (clearButton != null)
        {
            clearButton.onClick.RemoveAllListeners();
        }
        
        if (exportButton != null)
        {
            exportButton.onClick.RemoveAllListeners();
        }
    }
}

