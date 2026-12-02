namespace BlogKrafter.Localization;

/// <summary>Reads BlogKrafter strings for the current UI culture from the shipped packs.</summary>
internal static class BlogKrafterText
{
    private static readonly IStringLocalizer Packs = new LanguagePackLocalizer([]);

    /// <summary>The pack text for <paramref name="key"/>, formatted when arguments are supplied.</summary>
    public static string Get(string key, params object[] arguments) =>
        arguments.Length == 0 ? Packs[key] : Packs[key, arguments];
}