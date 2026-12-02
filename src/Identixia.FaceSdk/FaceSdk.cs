namespace Identixia.FaceSdk;

/// <summary>
/// Face SDK 1.3.0 façade — same entry points as Flutter / React Native / Capacitor / Cordova.
/// </summary>
public static partial class IdentixiaFaceSdk
{
    public const float DefaultMatchThreshold = 0.80f;
    public const float DefaultLivenessThreshold = 0.50f;

    public static Task<IDictionary<string, object?>> InitializeAsync(
        string licenseKey = "",
        int threadCount = 0,
        CancellationToken ct = default) =>
        PlatformCallAsync("initialize", new Dictionary<string, object?>
        {
            ["licenseKey"] = licenseKey,
            ["threadCount"] = threadCount,
        }, ct);

    public static async Task CloseAsync(CancellationToken ct = default) =>
        await PlatformCallAsync("close", null, ct).ConfigureAwait(false);

    public static Task<IDictionary<string, object?>> GetStatusAsync(CancellationToken ct = default) =>
        PlatformCallAsync("getStatus", null, ct);

    public static Task<IDictionary<string, object?>> GetLicenseAsync(CancellationToken ct = default) =>
        PlatformCallAsync("getLicense", null, ct);

    public static Task<IDictionary<string, object?>> GetCapabilitiesAsync(CancellationToken ct = default) =>
        PlatformCallAsync("getCapabilities", null, ct);

    public static Task<IDictionary<string, object?>> GetVersionInfoAsync(CancellationToken ct = default) =>
        PlatformCallAsync("getVersionInfo", null, ct);

    public static Task<string> GetMachineCodeAsync(CancellationToken ct = default) =>
        PlatformCallStringAsync("getMachineCode", null, ct);

    public static async Task<object?> DetectAsync(
        string imageBase64,
        string? optionsJson = null,
        CancellationToken ct = default) =>
        await PlatformCallAsync(
            "detect",
            new Dictionary<string, object?> { ["imageBase64"] = imageBase64, ["options"] = optionsJson },
            ct).ConfigureAwait(false);

    public static async Task<object?> DetectLargestAsync(
        string imageBase64,
        string? optionsJson = null,
        CancellationToken ct = default) =>
        await PlatformCallAsync(
            "detectLargest",
            new Dictionary<string, object?> { ["imageBase64"] = imageBase64, ["options"] = optionsJson },
            ct).ConfigureAwait(false);

    public static Task<string> ExtractTemplateAsync(
        string imageBase64,
        int faceIndex = 0,
        CancellationToken ct = default) =>
        PlatformCallStringAsync(
            "extractTemplate",
            new Dictionary<string, object?> { ["imageBase64"] = imageBase64, ["faceIndex"] = faceIndex },
            ct);

    public static Task<double> CompareAsync(
        string probeTemplate,
        string referenceTemplate,
        CancellationToken ct = default) =>
        PlatformCallDoubleAsync(
            "compare",
            new Dictionary<string, object?>
            {
                ["probeTemplate"] = probeTemplate,
                ["referenceTemplate"] = referenceTemplate,
            },
            ct);

    public static Task<IDictionary<string, object?>> VerifyAsync(
        string probeImageBase64,
        string referenceTemplate,
        float matchThreshold = DefaultMatchThreshold,
        CancellationToken ct = default) =>
        PlatformCallAsync(
            "verify",
            new Dictionary<string, object?>
            {
                ["probeImageBase64"] = probeImageBase64,
                ["referenceTemplate"] = referenceTemplate,
                ["matchThreshold"] = matchThreshold,
            },
            ct);

    public static Task<IDictionary<string, object?>> CheckLivenessAsync(
        string imageBase64,
        CancellationToken ct = default) =>
        PlatformCallAsync("checkLiveness", new Dictionary<string, object?> { ["imageBase64"] = imageBase64 }, ct);

    public static Task<IDictionary<string, object?>> IdvCheckAsync(
        string probeImageBase64,
        string referenceTemplate,
        float matchThreshold = DefaultMatchThreshold,
        bool requireLiveness = true,
        CancellationToken ct = default) =>
        PlatformCallAsync(
            "idvCheck",
            new Dictionary<string, object?>
            {
                ["probeImageBase64"] = probeImageBase64,
                ["referenceTemplate"] = referenceTemplate,
                ["matchThreshold"] = matchThreshold,
                ["requireLiveness"] = requireLiveness,
            },
            ct);

    public static Task<IDictionary<string, object?>> IdentifyAsync(
        string probeImageBase64,
        string galleryJson,
        float matchThreshold = DefaultMatchThreshold,
        int maxCandidates = 5,
        CancellationToken ct = default) =>
        PlatformCallAsync(
            "identify",
            new Dictionary<string, object?>
            {
                ["probeImageBase64"] = probeImageBase64,
                ["gallery"] = galleryJson,
                ["matchThreshold"] = matchThreshold,
                ["maxCandidates"] = maxCandidates,
            },
            ct);

    public static Task<string> ActiveLivenessStartAsync(
        string? policy = null,
        CancellationToken ct = default) =>
        PlatformCallStringAsync(
            "activeLivenessStart",
            policy == null ? null : new Dictionary<string, object?> { ["policy"] = policy },
            ct);

    public static Task<IDictionary<string, object?>> ActiveLivenessSubmitFrameAsync(
        string sessionId,
        string imageBase64,
        CancellationToken ct = default) =>
        PlatformCallAsync(
            "activeLivenessSubmitFrame",
            new Dictionary<string, object?> { ["sessionId"] = sessionId, ["imageBase64"] = imageBase64 },
            ct);

    public static async Task ActiveLivenessCancelAsync(string sessionId, CancellationToken ct = default) =>
        await PlatformCallAsync(
            "activeLivenessCancel",
            new Dictionary<string, object?> { ["sessionId"] = sessionId },
            ct).ConfigureAwait(false);

    public static Task<IDictionary<string, object?>> ActiveLivenessGetStateAsync(
        string sessionId,
        CancellationToken ct = default) =>
        PlatformCallAsync(
            "activeLivenessGetState",
            new Dictionary<string, object?> { ["sessionId"] = sessionId },
            ct);

    public static Task<IDictionary<string, object?>> ActiveLivenessGetResultAsync(
        string sessionId,
        CancellationToken ct = default) =>
        PlatformCallAsync(
            "activeLivenessGetResult",
            new Dictionary<string, object?> { ["sessionId"] = sessionId },
            ct);

    public static Task<string> TrackerCreateAsync(CancellationToken ct = default) =>
        PlatformCallStringAsync("trackerCreate", null, ct);

    public static async Task<object?> TrackerFeedAsync(
        string trackerId,
        string imageBase64,
        CancellationToken ct = default) =>
        await PlatformCallAsync(
            "trackerFeed",
            new Dictionary<string, object?> { ["trackerId"] = trackerId, ["imageBase64"] = imageBase64 },
            ct).ConfigureAwait(false);

    public static async Task TrackerSetNameAsync(
        string trackerId,
        long trackId,
        string name,
        CancellationToken ct = default) =>
        await PlatformCallAsync(
            "trackerSetName",
            new Dictionary<string, object?>
            {
                ["trackerId"] = trackerId,
                ["trackId"] = trackId,
                ["name"] = name,
            },
            ct).ConfigureAwait(false);

    public static Task<string> TrackerNameAsync(
        string trackerId,
        long trackId,
        CancellationToken ct = default) =>
        PlatformCallStringAsync(
            "trackerName",
            new Dictionary<string, object?> { ["trackerId"] = trackerId, ["trackId"] = trackId },
            ct);

    public static async Task TrackerLockAsync(string trackerId, long trackId, CancellationToken ct = default) =>
        await PlatformCallAsync(
            "trackerLock",
            new Dictionary<string, object?> { ["trackerId"] = trackerId, ["trackId"] = trackId },
            ct).ConfigureAwait(false);

    public static async Task TrackerUnlockAsync(string trackerId, long trackId, CancellationToken ct = default) =>
        await PlatformCallAsync(
            "trackerUnlock",
            new Dictionary<string, object?> { ["trackerId"] = trackerId, ["trackId"] = trackId },
            ct).ConfigureAwait(false);

    public static async Task TrackerPurgeAsync(string trackerId, long trackId, CancellationToken ct = default) =>
        await PlatformCallAsync(
            "trackerPurge",
            new Dictionary<string, object?> { ["trackerId"] = trackerId, ["trackId"] = trackId },
            ct).ConfigureAwait(false);

    public static Task<string> TrackerTemplateForAsync(
        string trackerId,
        long trackId,
        CancellationToken ct = default) =>
        PlatformCallStringAsync(
            "trackerTemplateFor",
            new Dictionary<string, object?> { ["trackerId"] = trackerId, ["trackId"] = trackId },
            ct);

    public static async Task<object?> TrackerMatchAsync(
        string trackerId,
        string template,
        float threshold = DefaultMatchThreshold,
        int maxCount = 5,
        CancellationToken ct = default) =>
        await PlatformCallAsync(
            "trackerMatch",
            new Dictionary<string, object?>
            {
                ["trackerId"] = trackerId,
                ["template"] = template,
                ["threshold"] = threshold,
                ["maxCount"] = maxCount,
            },
            ct).ConfigureAwait(false);

    public static Task<bool> TrackerSaveAsync(
        string trackerId,
        string filePath,
        CancellationToken ct = default) =>
        PlatformCallAsync(
                "trackerSave",
                new Dictionary<string, object?> { ["trackerId"] = trackerId, ["filePath"] = filePath },
                ct)
            .ContinueWith(t =>
            {
                if (t.Result.TryGetValue("ok", out var v) && v is bool b) return b;
                return t.Result.Values.FirstOrDefault() is true;
            }, ct);

    public static Task<double> TrackerLoadAsync(
        string trackerId,
        string filePath,
        CancellationToken ct = default) =>
        PlatformCallDoubleAsync(
            "trackerLoad",
            new Dictionary<string, object?> { ["trackerId"] = trackerId, ["filePath"] = filePath },
            ct);

    public static async Task TrackerCloseAsync(string trackerId, CancellationToken ct = default) =>
        await PlatformCallAsync(
            "trackerClose",
            new Dictionary<string, object?> { ["trackerId"] = trackerId },
            ct).ConfigureAwait(false);

    private static partial Task<IDictionary<string, object?>> PlatformCallAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct);

    private static partial Task<string> PlatformCallStringAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct);

    private static partial Task<double> PlatformCallDoubleAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct);
}
