# Pathfinder: Wrath of the Righteous — Vietnamese Localization UMM Mod (`v1.2.0` Source Code)

- **Author:** AI & VNT93 (100% Free Localization)
- **License:** MIT License

## Build Instructions (Windows / .NET Framework 4.7.2 Roslyn `csc.exe`)

1. Prerequisite DLL references from a standard installation of *Pathfinder: Wrath of the Righteous* (`Wrath_Data/Managed/`) and *Unity Mod Manager*:
   - `mscorlib.dll`, `System.dll`, `System.Core.dll`
   - `UnityEngine.CoreModule.dll`, `UnityEngine.ImageConversionModule.dll`, `UnityEngine.IMGUIModule.dll`, `UnityEngine.TextCoreModule.dll`, `UnityEngine.UI.dll`, `UnityEngine.UIModule.dll`, `Unity.TextMeshPro.dll`
   - `UnityModManager.dll`, `0Harmony.dll`

2. Compile `VietHoa_100.dll` (100% Vietnamese mode):
```powershell
csc.exe /nologo /noconfig /nostdlib /optimize+ /nowarn:1685 /target:library /out:VietHoa_100.dll *.cs `
  /r:mscorlib.dll /r:System.dll /r:System.Core.dll `
  /r:UnityEngine.CoreModule.dll /r:UnityEngine.ImageConversionModule.dll `
  /r:UnityEngine.IMGUIModule.dll /r:UnityEngine.TextCoreModule.dll `
  /r:UnityEngine.UI.dll /r:UnityEngine.UIModule.dll /r:Unity.TextMeshPro.dll `
  /r:UnityModManager.dll /r:0Harmony.dll
```

3. Compile `VietHoa_50.dll` (50% Vietnamese / English RPG terms mode):
```powershell
csc.exe /nologo /noconfig /nostdlib /optimize+ /nowarn:1685 /target:library /define:VIETHOA_50 /out:VietHoa_50.dll *.cs `
  /r:mscorlib.dll /r:System.dll /r:System.Core.dll `
  /r:UnityEngine.CoreModule.dll /r:UnityEngine.ImageConversionModule.dll `
  /r:UnityEngine.IMGUIModule.dll /r:UnityEngine.TextCoreModule.dll `
  /r:UnityEngine.UI.dll /r:UnityEngine.UIModule.dll /r:Unity.TextMeshPro.dll `
  /r:UnityModManager.dll /r:0Harmony.dll
```
