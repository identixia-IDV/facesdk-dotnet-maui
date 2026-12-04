# Identixia.FaceSdk 1.3.0-beta.7 (.NET MAUI)

Thin .NET MAUI bindings for **Identixia Face SDK 1.3.0**. Same method surface as Flutter / React Native / Capacitor / Cordova (`IdentixiaFaceSdk.*`).

| | |
| --- | --- |
| NuGet id | `Identixia.FaceSdk` |
| Version | **1.3.0-beta.7** |
| TFMs | `net8.0-android`, `net8.0-ios` |
| Natives | Android `facesdk-engine` via Maven BOM · iOS `facesdk-ios` SPM |

This repo ships **C# + thin Android bridge AAR sources** only. Do not commit `facesdk-engine` AARs or iOS XCFrameworks here.

## Android (Maven + bridge AAR)

`native/android-bridge/` depends on:

```kotlin
implementation(platform("com.identixia:facesdk-bom:1.3.0"))
implementation("com.identixia:facesdk-engine")
```

Build the bridge (GitHub Packages credentials required):

```properties
# ~/.gradle/gradle.properties
gpr.user=YOUR_GITHUB_USER
gpr.key=ghp_…   # read:packages
```

```bash
cd native/android-bridge
./gradlew assembleRelease
cp build/outputs/aar/identixia-facesdk-maui-bridge-release.aar ../../artifacts/identixia-facesdk-maui-bridge.aar
```

The MAUI **host app** must also declare the same Maven repo and BOM so `facesdk-engine` is on the app classpath at runtime (see [facesdk-android](https://github.com/identixia-IDV/facesdk-android)).

## iOS (SPM)

In the MAUI iOS app / `Platforms/iOS`:

1. Add SPM `https://github.com/identixia-IDV/facesdk-ios.git` **exact 1.3.0**
2. Product: `IdentixiaFaceEngine`
3. Add an ObjC-visible `IdentixiaFaceSdkEngine` helper (same JSON bridge as Capacitor) so the C# partial can call native code — see gap note in `Platforms/iOS/FaceSdk.ios.cs`.

Physical **arm64** device only.

## Integrate

```xml
<PackageReference Include="Identixia.FaceSdk" Version="1.3.0-beta.7" />
```

```csharp
await IdentixiaFaceSdk.InitializeAsync(licenseKey: key);
var status = await IdentixiaFaceSdk.GetStatusAsync();
```

Default match threshold **0.80**, liveness **0.50** — same as native Face SDK.

## Push

```bash
git add .
git commit -m "Face SDK 1.3.0-beta.7 .NET MAUI thin bindings"
git push origin main
git tag v1.3.0-beta.7 && git push origin v1.3.0-beta.7
```

## Demo

[`../../New_APPs/face-recognition-liveness-sdk-dotnet-maui`](../../New_APPs/face-recognition-liveness-sdk-dotnet-maui)