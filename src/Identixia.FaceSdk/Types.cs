namespace Identixia.FaceSdk;

public sealed record FaceSdkConfigDto(string LicenseKey = "", int ThreadCount = 0);
public sealed record SdkStatusDto(string Status, string LastError, string Describe);
public sealed record LicenseDto(bool Licensed, string Summary);
public sealed record CapabilitiesDto(bool Detection, bool Recognition, bool PassiveLiveness, bool Tracking, bool ActiveLiveness);
public sealed record VersionDto(string SdkVersion, string ModelId, int TemplateFormatVersion, int TemplateSizeBytes);
