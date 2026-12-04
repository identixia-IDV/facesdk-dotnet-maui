#if IOS
namespace Identixia.FaceSdk;

/// <summary>
/// iOS partial for Face SDK 1.3.0-beta.7 (thin binder).
/// Link SPM <c>IdentixiaFaceEngine</c> from facesdk-ios @ 1.3.0 into the MAUI iOS app,
/// then add the Swift helper used by the Capacitor/RN packages
/// (<c>IdentixiaFaceSdkEngine</c>) exposed to ObjC as <c>IdentixiaFaceSdkEngineMaui</c>.
/// Until that helper is present, methods return a descriptive status dictionary.
/// </summary>
public static partial class IdentixiaFaceSdk
{
    private static partial Task<IDictionary<string, object?>> PlatformCallAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct) =>
        Task.FromResult<IDictionary<string, object?>>(new Dictionary<string, object?>
        {
            ["status"] = "notLinked",
            ["method"] = method,
            ["describe"] =
                "Add https://github.com/identixia-IDV/facesdk-ios.git @ 1.3.0 (IdentixiaFaceEngine) " +
                "and the IdentixiaFaceSdkEngineMaui ObjC bridge (see package README).",
        });

    private static partial Task<string> PlatformCallStringAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct) =>
        Task.FromResult(string.Empty);

    private static partial Task<double> PlatformCallDoubleAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct) =>
        Task.FromResult(-1.0);
}
#endif
