#if ANDROID
using System.Text.Json;
using Android.Runtime;

namespace Identixia.FaceSdk;

public static partial class IdentixiaFaceSdk
{
    const string BridgeClass = "com.identixia.facesdk.maui.FaceSdkMauiBridge";

    private static partial async Task<IDictionary<string, object?>> PlatformCallAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct)
    {
        var json = await CallNativeAsync(method, args, ct).ConfigureAwait(false);
        if (json is null || json == "null")
            return new Dictionary<string, object?>();
        using var doc = JsonDocument.Parse(json);
        return JsonElementToDictionary(doc.RootElement);
    }

    private static partial async Task<string> PlatformCallStringAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct)
    {
        var json = await CallNativeAsync(method, args, ct).ConfigureAwait(false);
        if (json is null || json == "null") return "";
        if (json.Length >= 2 && json[0] == '"')
            return JsonSerializer.Deserialize<string>(json) ?? "";
        return json.Trim('"');
    }

    private static partial async Task<double> PlatformCallDoubleAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct)
    {
        var json = await CallNativeAsync(method, args, ct).ConfigureAwait(false);
        return double.TryParse(json, out var d) ? d : -1.0;
    }

    static Task<string> CallNativeAsync(
        string method,
        IDictionary<string, object?>? args,
        CancellationToken ct) =>
        Task.Run(() =>
        {
            ct.ThrowIfCancellationRequested();
            var context = Android.App.Application.Context
                ?? throw new InvalidOperationException("Android Application.Context is null");
            using var bridge = new Android.Runtime.AndroidJavaClass(BridgeClass);
            var argsJson = args == null || args.Count == 0
                ? "{}"
                : JsonSerializer.Serialize(args);
            return bridge.CallStatic<string>("call", context, method, argsJson)
                ?? "null";
        }, ct);

    static IDictionary<string, object?> JsonElementToDictionary(JsonElement el)
    {
        var dict = new Dictionary<string, object?>();
        if (el.ValueKind != JsonValueKind.Object) return dict;
        foreach (var prop in el.EnumerateObject())
            dict[prop.Name] = JsonElementToObject(prop.Value);
        return dict;
    }

    static object? JsonElementToObject(JsonElement el) => el.ValueKind switch
    {
        JsonValueKind.Object => JsonElementToDictionary(el),
        JsonValueKind.Array => el.EnumerateArray().Select(JsonElementToObject).ToList(),
        JsonValueKind.String => el.GetString(),
        JsonValueKind.Number => el.TryGetInt64(out var i) ? i : el.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Null => null,
        _ => el.ToString(),
    };
}
#endif
