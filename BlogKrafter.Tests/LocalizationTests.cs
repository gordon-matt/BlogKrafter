using System.Globalization;
using System.Reflection;

namespace BlogKrafter.Tests;

public sealed class LocalizationTests
{
    [Fact]
    public void Invariant_pack_has_english_for_every_key()
    {
        var pack = new LanguagePackInvariant().LocalizedStrings;
        var keys = typeof(BlogKrafterStrings)
            .GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string) && field.Name != "Prefix")
            .Select(field => (string)field.GetRawConstantValue()!);

        foreach (string key in keys)
        {
            Assert.True(pack.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), key);
        }
    }

    [Fact]
    public void Culture_packs_translate_every_invariant_key()
    {
        var invariant = new LanguagePackInvariant().LocalizedStrings;
        string[] cultures =
        [
            "ar", "de-AT", "de-DE", "en", "es-ES", "es-MX", "fr-CA", "fr-FR", "he", "hi", "id", "it",
            "ja", "ko", "nl", "pl", "pt-BR", "pt-PT", "ru", "sv", "tr", "vi", "zh-Hans", "zh-Hant",
        ];

        var packs = typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type != typeof(LanguagePackInvariant) && type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToArray();

        Assert.Equal(
            cultures.OrderBy(culture => culture, StringComparer.Ordinal),
            packs.Select(pack => pack.CultureCode).OrderBy(culture => culture, StringComparer.Ordinal));

        foreach (var pack in packs)
        {
            Assert.Equal(invariant.Count, pack.LocalizedStrings.Count);
            foreach (var (key, english) in invariant)
            {
                Assert.True(pack.LocalizedStrings.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), $"{pack.CultureCode} {key}");
                Assert.Equal(english.Contains("{0}", StringComparison.Ordinal), value!.Contains("{0}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{1}", StringComparison.Ordinal), value.Contains("{1}", StringComparison.Ordinal));
            }
        }

        Assert.NotEqual(invariant[BlogKrafterStrings.Common.Save], Pack("fr-FR")[BlogKrafterStrings.Common.Save]);
        Assert.NotEqual(Pack("fr-FR")[BlogKrafterStrings.Common.Save], Pack("fr-CA")[BlogKrafterStrings.Common.Save]);
        Assert.NotEqual(Pack("de-DE")[BlogKrafterStrings.Common.Posts], Pack("de-AT")[BlogKrafterStrings.Common.Posts]);
        Assert.NotEqual(Pack("es-ES")[BlogKrafterStrings.Common.Delete], Pack("es-MX")[BlogKrafterStrings.Common.Delete]);
        Assert.NotEqual(Pack("pt-BR")[BlogKrafterStrings.Common.Save], Pack("pt-PT")[BlogKrafterStrings.Common.Save]);
        Assert.NotEqual(Pack("zh-Hans")[BlogKrafterStrings.Common.Save], Pack("zh-Hant")[BlogKrafterStrings.Common.Save]);
    }

    [Fact]
    public async Task A_request_culture_translates_a_service_message()
    {
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
        try
        {
            using var db = new Infrastructure.TestDatabase();
            var result = await db.CreateCategoryService().SaveAsync(new SaveCategoryRequest { Name = "" });

            Assert.Equal(ResultStatus.Invalid, result.Status);
            Assert.Equal(
                Pack("fr-FR")[BlogKrafterStrings.Errors.NeedCategoryName],
                Assert.Single(result.ValidationErrors).ErrorMessage);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private static IDictionary<string, string> Pack(string culture) =>
        typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .Single(pack => pack.CultureCode == culture)
            .LocalizedStrings;
}