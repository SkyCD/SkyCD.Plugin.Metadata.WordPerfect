using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.WordPerfect.Exceptions;
using SkyCD.Plugin.Metadata.WordPerfect.Export;
using SkyCD.Plugin.Metadata.WordPerfect.Models;
using SkyCD.Plugin.Metadata.WordPerfect.Parsing;

namespace SkyCD.Plugin.Metadata.WordPerfect;

/// <summary>
/// Renders a page thumbnail from the leading text of a WordPerfect document without altering it.
/// </summary>
/// <remarks>
/// WordPerfect 5.x and 6.x bodies are recovered by the bounded legacy importer, so both generations produce
/// a preview; Macintosh and unknown bodies report an empty preview instead of guessing at their layout.
/// Salvage-quality recovery is also reported as "no preview", because that text is extracted from the
/// document area rather than walked as structured records. Protected and malformed documents surface the
/// same failures as extraction, which keeps "no preview" distinguishable from "cannot read". Rendering
/// itself is delegated to <see cref="IWordPerfectThumbnailRenderer"/>.
/// </remarks>
public sealed class WordPerfectPreviewPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "WordPerfect Preview";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private readonly WordPerfectPluginOptions options;
    private readonly IWordPerfectThumbnailRenderer renderer;

    public WordPerfectPreviewPlugin()
        : this(WordPerfectPluginOptions.Default, new SkiaWordPerfectThumbnailRenderer())
    {
    }

    public WordPerfectPreviewPlugin(WordPerfectPluginOptions options)
        : this(options, new SkiaWordPerfectThumbnailRenderer())
    {
    }

    /// <summary>Hosts and tests may supply their own renderer.</summary>
    public WordPerfectPreviewPlugin(WordPerfectPluginOptions options, IWordPerfectThumbnailRenderer renderer)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
    }

    public string OutputSchemaId => WordPerfectSchema.PreviewSchemaId;
    public int OutputSchemaVersion => WordPerfectSchema.PreviewSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => WordPerfectSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => WordPerfectSchema.Extensions;
    public IReadOnlyList<string> SupportedContentTypes => WordPerfectSchema.ContentTypes;
    public int GatheringPriority => 0;
    public bool IsOptIn => false;

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(target, input, properties))
            return MetadataGatheringResult.Skip(SourceId);

        if (!renderer.IsAvailable)
        {
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }

        try
        {
            var data = await WordPerfectSourceReader
                .ReadAllAsync(input, properties, options.MaxSourceBytes, cancellationToken)
                .ConfigureAwait(false);
            input.Progress?.Report(new MediaProgress(0.4));

            var document = WordPerfectDocument.Parse(data.Data, data.Storage);
            if (!document.SupportsStructuredText)
            {
                // Macintosh and unknown bodies use different grammars, so there is no safe text sample to draw.
                input.Progress?.Report(new MediaProgress(1));
                return MetadataGatheringResult.Skip(SourceId);
            }

            var text = WordPerfectBodyTextImporter
                .ReadStructuredText(data.Data, options.MaxRenderedCharacters, cancellationToken);
            if (text is null)
            {
                input.Progress?.Report(new MediaProgress(1));
                return MetadataGatheringResult.Skip(SourceId);
            }

            var png = await renderer
                .RenderAsync(text, options.MaxThumbnailDimension, options.MaxRenderedCharacters, cancellationToken)
                .ConfigureAwait(false);
            input.Progress?.Report(new MediaProgress(1));

            if (png is null || png.Length == 0)
            {
                return MetadataGatheringResult.Skip(SourceId);
            }

            properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact("image/png", png);
            return MetadataGatheringResult.Success(SourceId);
        }
        catch (Exception exception) when (exception is WordPerfectDecodeException
                                              or WordPerfectAuthenticationRequiredException
                                              or WordPerfectSourceTooLargeException
                                              or OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new WordPerfectDocumentParseException(exception);
        }
    }
}
