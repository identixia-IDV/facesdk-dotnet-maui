# Identixia.FaceSdk 1.3.0-beta.2 (.NET MAUI)

.NET MAUI bindings for **Identixia Face LX 1.3.0-beta.2**. Same method surface as Flutter / React Native / Capacitor / Cordova (`IdentixiaFaceSdk.*`).

| | |
| --- | --- |
| NuGet id | `Identixia.FaceSdk` |
| Version | **1.3.0-beta.2** |
| TFMs | `net8.0-android`, `net8.0-ios` |
| Push to | `https://github.com/identixia-IDV/facesdk-dotnet-maui` |
| Natives | Android `facesdk-engine` via Maven BOM · iOS `facesdk-ios` SPM |

## Where to push

```bash
cd repositories/New_SDKs/facesdk-dotnet-maui
git init
git remote add origin git@github.com:identixia-IDV/facesdk-dotnet-maui.git
git add .
git commit -m "Face LX 1.3.0-beta.2 .NET MAUI bindings"
git push -u origin main
git tag v1.3.0-beta.2 && git push origin v1.3.0-beta.2
```

Pack / publish (GitHub Packages or nuget.org):

```bash
dotnet pack src/Identixia.FaceSdk/Identixia.FaceSdk.csproj -c Release
dotnet nuget push src/Identixia.FaceSdk/bin/Release/Identixia.FaceSdk.1.3.0-beta.2.nupkg \
  --source https://nuget.pkg.github.com/identixia-IDV/index.json
```

## Android bridge AAR

The C# Android partial calls `com.identixia.facesdk.maui.FaceSdkMauiBridge`, which lives in
`native/android-bridge/` and depends on `com.identixia:facesdk-bom:1.3.0`.

```bash
# ~/.gradle/gradle.properties
gpr.user=YOUR_GITHUB_USER
gpr.key=ghp_…   # read:packages

cd native/android-bridge
./gradlew assembleRelease
# copy outputs/.../identixia-facesdk-maui-bridge-release.aar
#   → ../../artifacts/identixia-facesdk-maui-bridge.aar
```

The csproj picks up that AAR automatically when present.

## iOS

In the MAUI iOS app / `Platforms/iOS`:

1. Add SPM package `https://github.com/identixia-IDV/facesdk-ios.git` **1.3.0**
2. Product: `IdentixiaFaceEngine`
3. Optionally port `IdentixiaFaceSdkEngine.swift` from `facesdk-react-native/ios/` as an ObjC-visible helper so the C# façade can call the same JSON bridge as other hybrids

Physical **arm64** device only.

## Integrate

```xml
<PackageReference Include="Identixia.FaceSdk" Version="1.3.0-beta.2" />
```

```csharp
await IdentixiaFaceSdk.InitializeAsync(licenseKey: key);
var status = await IdentixiaFaceSdk.GetStatusAsync();
var faces = await IdentixiaFaceSdk.DetectAsync(imageBase64);
var template = await IdentixiaFaceSdk.ExtractTemplateAsync(imageBase64);
var score = await IdentixiaFaceSdk.CompareAsync(probe, reference);
```

Default match threshold **0.80**, liveness **0.50** — same as native Face LX.

## Demo

[`../../New_APPs/face-recognition-liveness-sdk-dotnet-maui`](../../New_APPs/face-recognition-liveness-sdk-dotnet-maui)
