namespace ScreenTranslator;

/// <summary>
/// 极忆系列产品共享的系统 API Key。所有产品只读取 JIYI_API_KEY，不把 Key 写入各自配置。
/// </summary>
public static class JiyiApiKeyProvider
{
    public const string VariableName = "JIYI_API_KEY";

    public static string? GetApiKey()
    {
        var value = Read(EnvironmentVariableTarget.Process);
        if (!string.IsNullOrWhiteSpace(value)) return value.Trim();

        value = Read(EnvironmentVariableTarget.User);
        if (!string.IsNullOrWhiteSpace(value)) return value.Trim();

        value = Read(EnvironmentVariableTarget.Machine);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public static bool IsConfigured => GetApiKey() != null;

    private static string? Read(EnvironmentVariableTarget target)
    {
        try { return Environment.GetEnvironmentVariable(VariableName, target); }
        catch { return null; }
    }
}
