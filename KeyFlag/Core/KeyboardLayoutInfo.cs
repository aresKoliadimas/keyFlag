namespace KeyFlag.Core;

public sealed record KeyboardLayoutInfo(ushort LanguageId, string DisplayName, string? CountryCode)
{
    public static KeyboardLayoutInfo Unknown(ushort languageId) =>
        new(languageId, $"Unknown layout (0x{languageId:X4})", null);
}
