# Quick Unity AR Setup Guide

## 🚀 Fast Setup (5 minutes)

### 1. Create Unity Project
- Unity Hub > New Project > **3D (URP)**
- Name: `ARFloorPlanScanner`

### 2. Install Packages (Window > Package Manager)
Add by name:
- `com.unity.xr.arcore`
- `com.unity.xr.arfoundation`
- `com.unity.xr.management`

### 3. Setup Scene
1. Delete **Main Camera**
2. Add **XR > AR Session Origin** (creates AR Camera)
3. Add **XR > AR Session**
4. On **AR Session Origin**, add:
   - **AR Plane Manager** (detects floors)
   - **AR Raycast Manager** (for tap-to-place)

### 4. Create Point Prefab
1. Create **Sphere** (3D Object)
2. Scale: `0.1, 0.1, 0.1`
3. Add **PointMarker** script
4. Drag to Assets folder to create prefab

### 5. Add Scripts
1. Create Empty GameObject: `ARPointCollector`
2. Add **ARPointCollector** component
3. Assign:
   - Raycast Manager → AR Session Origin
   - Point Prefab → Your point prefab

### 6. Create UI Canvas
1. **UI > Canvas**
2. Add TextMeshPro texts:
   - Point Count
   - Status
3. Add Buttons:
   - Clear Points
   - Export JSON
4. Create Empty: `ARPointCollectorManager`
5. Add **ARPointCollectorManager** component
6. Assign all UI references

### 7. Build for Android
- **File > Build Settings > Android**
- **Player Settings:**
  - Minimum API: 24 (Android 7.0)
  - Target Architecture: ARM64
  - XR Plug-in Management: Enable ARCore

### 8. Test
- Build and run on ARCore-supported device
- Point at floor, tap to place points
- Export JSON

## ✅ Checklist

- [ ] Unity 2021.3 LTS or later
- [ ] AR Foundation packages installed
- [ ] AR Session Origin in scene
- [ ] AR Plane Manager added
- [ ] AR Raycast Manager added
- [ ] Point prefab created
- [ ] ARPointCollector script added
- [ ] UI Canvas with buttons
- [ ] ARPointCollectorManager script added
- [ ] Android build settings configured
- [ ] ARCore enabled in XR settings

## 📱 Testing on Device

1. Connect Android device via USB
2. Enable USB Debugging
3. **File > Build and Run**
4. Grant camera permission when prompted
5. Point camera at floor
6. Wait for plane detection (colored plane appears)
7. Tap on floor to place points
8. Tap "Export JSON" when done
9. Check Downloads folder for `ar_points.json`

## 🔗 Integration with React Native

The exported JSON file is compatible with your DXF Converter:

```json
[
  { "x": 1.245, "y": 0.002, "z": -0.532 },
  { "x": 3.812, "y": 0.004, "z": -0.519 }
]
```

Your React Native app can:
1. Read the JSON from Downloads folder
2. Pass it to HomeScreen
3. Convert to DXF using existing converter

## 🎯 That's It!

Your Unity AR scanner is ready. The JSON export matches your DXF Converter format perfectly.

