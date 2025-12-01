# Unity AR Floor Plan Scanner

Unity + AR Foundation implementation for scanning floor plans using ARCore (Android) and ARKit (iOS).

## 📋 Overview

This Unity project provides AR-based floor plan scanning functionality that:
- Detects ground/floor planes using AR Foundation
- Allows users to tap to place points on detected planes
- Collects world-space coordinates (x, y, z) for each point
- Exports points as JSON compatible with the DXF Converter

## 🎯 Features

- ✅ AR plane detection (ground/floor)
- ✅ Tap-to-place point collection
- ✅ Visual feedback for placed points
- ✅ JSON export matching DXF Converter format
- ✅ Export to persistent data path (accessible by React Native app)
- ✅ Android Downloads folder export for easy file access

## 🛠️ Setup Instructions

### Prerequisites

1. **Unity Hub** - Install Unity 2021.3 LTS or later
2. **Android Build Support** - Install via Unity Hub
3. **AR Foundation Package** - Will be installed via Package Manager
4. **ARCore XR Plugin** (for Android) - Will be installed via Package Manager
5. **TextMeshPro** - For UI text (usually comes with Unity)

### Step 1: Create Unity Project

1. Open Unity Hub
2. Click "New Project"
3. Select **3D (URP)** template (Universal Render Pipeline recommended)
4. Name: `ARFloorPlanScanner`
5. Location: Choose your preferred location
6. Click "Create project"

### Step 2: Install AR Foundation Packages

1. In Unity, go to **Window > Package Manager**
2. Click the **+** button (top-left)
3. Select **Add package by name...**
4. Add these packages (one at a time):
   - `com.unity.xr.arcore` (ARCore XR Plugin)
   - `com.unity.xr.arkit` (ARKit XR Plugin - for iOS)
   - `com.unity.xr.management` (XR Plugin Management)
   - `com.unity.xr.arfoundation` (AR Foundation)

### Step 3: Import Scripts

1. Copy the `Assets/Scripts/` folder from this repository to your Unity project's `Assets/` folder
2. Unity will automatically compile the scripts

### Step 4: Setup AR Scene

1. **Delete the default Main Camera** (we'll use AR Camera)

2. **Add AR Session Origin:**
   - Right-click in Hierarchy
   - **XR > AR Session Origin**
   - This creates:
     - AR Camera (replaces Main Camera)
     - AR Session Origin (handles AR tracking)

3. **Add AR Session:**
   - Right-click in Hierarchy
   - **XR > AR Session**
   - This manages the AR lifecycle

4. **Add AR Plane Manager:**
   - Select **AR Session Origin** in Hierarchy
   - In Inspector, click **Add Component**
   - Search for **AR Plane Manager**
   - Add it
   - This detects horizontal/vertical planes

5. **Add AR Raycast Manager:**
   - Select **AR Session Origin**
   - Add Component > **AR Raycast Manager**
   - This enables hit-testing for point placement

### Step 5: Create Point Prefab

1. **Create Point Marker GameObject:**
   - Right-click in Hierarchy
   - **3D Object > Sphere**
   - Rename to `PointMarker`

2. **Setup Point Marker:**
   - Scale: `(0.1, 0.1, 0.1)` (10cm sphere)
   - Position: `(0, 0, 0)`
   - Add Component > **PointMarker** script

3. **Add Point Number Label:**
   - Right-click `PointMarker` in Hierarchy
   - **3D Object > 3D Text - TextMeshPro** (or **UI > Text - TextMeshPro**)
   - If prompted, import TextMeshPro essentials
   - Position the text above the sphere
   - In PointMarker component, assign the TextMeshPro to `Point Number Text`

4. **Create Prefab:**
   - Drag `PointMarker` from Hierarchy to `Assets/` folder
   - This creates a prefab
   - Delete the instance from Hierarchy (keep the prefab)

### Step 6: Setup ARPointCollector

1. **Create Empty GameObject:**
   - Right-click in Hierarchy
   - **Create Empty**
   - Rename to `ARPointCollector`

2. **Add ARPointCollector Script:**
   - Select `ARPointCollector` GameObject
   - Add Component > **ARPointCollector**
   - Assign:
     - **Raycast Manager**: Drag `AR Session Origin` from Hierarchy
     - **Point Prefab**: Drag `PointMarker` prefab from Assets

### Step 7: Setup UI Canvas

1. **Create Canvas:**
   - Right-click in Hierarchy
   - **UI > Canvas**
   - Set Canvas Scaler to **Scale With Screen Size**
   - Reference Resolution: `1920 x 1080`

2. **Add UI Elements:**
   - **Point Count Text:**
     - Right-click Canvas > **UI > Text - TextMeshPro**
     - Rename to `PointCountText`
     - Position: Top-center
     - Text: `Points: 0`
     - Font Size: 24
   
   - **Status Text:**
     - Right-click Canvas > **UI > Text - TextMeshPro**
     - Rename to `StatusText`
     - Position: Below point count
     - Text: `Ready to scan`
     - Font Size: 18
   
   - **Clear Button:**
     - Right-click Canvas > **UI > Button - TextMeshPro**
     - Rename to `ClearButton`
     - Position: Bottom-left
     - Text: `Clear Points`
   
   - **Export Button:**
     - Right-click Canvas > **UI > Button - TextMeshPro**
     - Rename to `ExportButton`
     - Position: Bottom-right
     - Text: `Export JSON`
     - Initially disabled (will enable when 2+ points collected)

3. **Add ARPointCollectorManager:**
   - Create Empty GameObject (rename to `ARPointCollectorManager`)
   - Add Component > **ARPointCollectorManager**
   - Assign:
     - **Point Collector**: Drag `ARPointCollector` GameObject
     - **Point Count Text**: Drag `PointCountText` from Canvas
     - **Status Text**: Drag `StatusText` from Canvas
     - **Clear Button**: Drag `ClearButton` from Canvas
     - **Export Button**: Drag `ExportButton` from Canvas

### Step 8: Android Build Settings

1. **File > Build Settings**
2. Select **Android** platform
3. Click **Switch Platform** (if needed)

4. **Player Settings:**
   - Click **Player Settings**
   - **Other Settings:**
     - **Minimum API Level**: Android 7.0 (API 24) or higher
     - **Target API Level**: Automatic (highest installed)
     - **Scripting Backend**: IL2CPP
     - **Target Architectures**: ARM64 (required for ARCore)

5. **XR Plug-in Management:**
   - **XR Plug-in Management > Android**
   - Check **ARCore**
   - **ARCore Settings:**
     - **Requirement**: Optional (allows app to run on non-ARCore devices)

### Step 9: Build and Test

1. **Connect Android Device:**
   - Enable Developer Options
   - Enable USB Debugging
   - Connect via USB

2. **Build and Run:**
   - **File > Build and Run**
   - Or: **File > Build Settings > Build and Run**

3. **Test AR Scanning:**
   - Point camera at floor/ground
   - Wait for plane detection (you'll see plane visualization)
   - Tap on detected planes to place points
   - Tap "Export JSON" when done
   - JSON file will be saved to:
     - `Application.persistentDataPath` (internal storage)
     - `/storage/emulated/0/Download/` (Downloads folder)

## 📱 Integration with React Native App

The exported JSON file can be read by your React Native app:

1. **File Location:**
   - Unity exports to: `Application.persistentDataPath/ar_points.json`
   - Android path: `/data/data/com.yourapp.package/files/ar_points.json`
   - Also copied to: `/storage/emulated/0/Download/ar_points.json`

2. **React Native File Access:**
   - Use `expo-file-system` to read from Downloads folder
   - Or use document picker to let user select the file

3. **JSON Format:**
   ```json
   [
     { "x": 1.245, "y": 0.002, "z": -0.532 },
     { "x": 3.812, "y": 0.004, "z": -0.519 },
     { "x": 3.810, "y": 0.003, "z": 1.436 }
   ]
   ```

4. **Import to HomeScreen:**
   - The JSON format matches exactly what your DXF Converter expects
   - Simply paste the JSON into HomeScreen's text input
   - Or implement file picker to load directly

## 🔧 Customization

### Change Point Prefab Appearance

Edit the `PointMarker` prefab:
- Change sphere to cube, cylinder, or custom model
- Adjust scale, color, materials
- Add animations or effects

### Adjust AR Settings

In **AR Session Origin > AR Plane Manager:**
- **Plane Detection Mode**: Horizontal, Vertical, or Both
- **Plane Prefab**: Visualize detected planes (optional)

### Export Settings

In **ARPointCollectorManager:**
- **Export File Name**: Change filename
- **Export To Persistent Path**: Toggle export location

## 🐛 Troubleshooting

### AR Not Working

1. **Check ARCore Support:**
   - Device must support ARCore
   - Check: [ARCore Supported Devices](https://developers.google.com/ar/discover/supported-devices)

2. **Check Permissions:**
   - Camera permission required
   - Add to AndroidManifest.xml (Unity handles this automatically)

3. **Check Plane Detection:**
   - Ensure good lighting
   - Point camera at textured surface (not blank walls)
   - Move device slowly to help tracking

### Points Not Placing

1. **Check AR Raycast Manager:**
   - Ensure AR Raycast Manager is on AR Session Origin
   - Check that planes are being detected (you'll see plane visualization)

2. **Check Touch Input:**
   - Ensure touches are registering (check Debug.Log)
   - Try tapping directly on detected planes

### Export Not Working

1. **Check File Permissions:**
   - Android 10+ requires scoped storage
   - Downloads folder should work without special permissions

2. **Check File Path:**
   - Check Debug.Log for actual file path
   - Use file manager app to verify file exists

## 📚 Next Steps

- Add wall detection
- Add corner snapping
- Add continuous scanning mode
- Add multi-room capture
- Add measurement display (distance between points)
- Add undo/redo functionality

## 📄 License

This Unity AR implementation is part of the DXF Converter project.

