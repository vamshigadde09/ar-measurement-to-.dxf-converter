# Unity AR ↔ React Native Integration Guide

## 🔄 Workflow Overview

```
Unity AR App → Scan Floor → Export JSON → React Native App → DXF Converter
```

## 📱 Two-App Architecture

### Option 1: Separate Apps (Recommended for MVP)

1. **Unity AR App** (Standalone)
   - Scans floor plan using AR
   - Exports JSON to Downloads folder
   - User closes Unity app

2. **React Native App** (DXF Converter)
   - User opens React Native app
   - Imports JSON from Downloads folder
   - Converts to DXF

### Option 2: Unity as Native Module (Advanced)

- Unity embedded in React Native app
- Requires react-native-unity-view
- More complex setup
- Better UX (seamless integration)

## 📂 File Sharing

### Unity Export Location

Unity exports JSON to:
```
Android: /storage/emulated/0/Download/ar_points.json
iOS: [App Documents]/ar_points.json
```

### React Native Import

Use `expo-file-system` or `expo-document-picker`:

```javascript
import * as FileSystem from 'expo-file-system';
import * as DocumentPicker from 'expo-document-picker';

// Option 1: Read from Downloads
const downloadPath = FileSystem.documentDirectory + '../Download/ar_points.json';
const jsonContent = await FileSystem.readAsStringAsync(downloadPath);

// Option 2: Let user pick file
const result = await DocumentPicker.getDocumentAsync({
  type: 'application/json',
});
const jsonContent = await FileSystem.readAsStringAsync(result.uri);
```

## 🔧 Implementation Steps

### Step 1: Build Unity AR App

1. Follow `UNITY_SETUP.md` to create Unity project
2. Build APK: **File > Build Settings > Build**
3. Install on device: `adb install ARFloorPlanScanner.apk`

### Step 2: Test Unity Export

1. Open Unity AR app
2. Scan floor, place points
3. Export JSON
4. Verify file in Downloads folder

### Step 3: Add File Import to React Native

Update `HomeScreen.js` to add file picker:

```javascript
import * as DocumentPicker from 'expo-document-picker';
import * as FileSystem from 'expo-file-system';

const handleImportARData = async () => {
  try {
    const result = await DocumentPicker.getDocumentAsync({
      type: 'application/json',
    });
    
    if (result.type === 'success') {
      const jsonContent = await FileSystem.readAsStringAsync(result.uri);
      setTextData(jsonContent);
      setStatusMessage('✅ AR scan data imported!');
    }
  } catch (error) {
    Alert.alert('Import Error', error.message);
  }
};
```

### Step 4: Update ScanScreen

Update `ScanScreen.js` to show instructions:

```javascript
// Add button to open Unity AR app (if installed)
const handleOpenUnityAR = () => {
  Linking.openURL('com.yourcompany.arscanner://');
  // Or use Intent on Android
};
```

## 📋 JSON Format Compatibility

Unity exports:
```json
[
  { "x": 1.245, "y": 0.002, "z": -0.532 },
  { "x": 3.812, "y": 0.004, "z": -0.519 }
]
```

DXF Converter expects:
```json
[
  { "x": 1.245, "y": 0.002, "z": -0.532 },
  { "x": 3.812, "y": 0.004, "z": -0.519 }
]
```

✅ **Perfect Match!** No conversion needed.

## 🚀 Quick Test Flow

1. **Unity App:**
   - Open Unity AR scanner
   - Scan room (place 4+ points)
   - Export JSON
   - File saved to Downloads

2. **React Native App:**
   - Open DXF Converter app
   - Tap "AR Scan Floor Plan"
   - Tap "Import from File"
   - Select `ar_points.json` from Downloads
   - Data auto-fills in text input
   - Tap "Convert to DXF"
   - Download DXF file

## 🔐 Permissions

### Unity App Needs:
- Camera permission (for AR)
- Storage permission (to write to Downloads)

### React Native App Needs:
- Storage permission (to read Downloads)
- Or use Document Picker (no permission needed)

## 📝 Next Steps

1. ✅ Unity AR scripts created
2. ✅ JSON export format matches DXF Converter
3. ⏳ Build Unity APK
4. ⏳ Add file import to React Native
5. ⏳ Test end-to-end workflow

## 🎯 Future: Native Module Integration

For seamless integration, consider:
- `react-native-unity-view` package
- Unity as library (not standalone app)
- Direct communication via events
- Shared file system access

This requires more setup but provides better UX.

