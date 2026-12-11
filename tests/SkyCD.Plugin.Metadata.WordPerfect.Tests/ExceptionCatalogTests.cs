using System.Linq;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.Metadata.WordPerfect.Tests;

public sealed class ExceptionCatalogTests
{
    [Theory]
    [InlineData("en")]
    [InlineData("lt")]
    public void RegistersTypedMetadataErrors(string culture)
    {
        Assert.Single(typeof(WordPerfectMetadataPlugin).GetConstructors());
        var registry = new RecordingTranslationRegistry();
        _ = new WordPerfectMetadataPlugin(registry);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        var yaml = Assert.IsType<string>(catalog.GetCatalog(culture));
        var exceptionTypes = typeof(WordPerfectMetadataPlugin).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.Namespace == "SkyCD.Plugin.Metadata.WordPerfect.Exceptions").ToArray();
        Assert.NotEmpty(exceptionTypes);
        Assert.All(exceptionTypes, type =>
        {
            var key = ExceptionTranslationKey.FromType(type);
            Assert.StartsWith("exceptions.sky_cd.plugin.metadata.word_perfect.exceptions.", key);
            Assert.Contains($"            {key[(key.LastIndexOf('.') + 1)..]}: \"", yaml);
        });
    }
}
