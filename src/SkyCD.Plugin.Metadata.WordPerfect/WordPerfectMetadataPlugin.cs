using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.WordPerfect.Exceptions;
using SkyCD.Plugin.Metadata.WordPerfect.Models;
using SkyCD.Plugin.Metadata.WordPerfect.Parsing;

namespace SkyCD.Plugin.Metadata.WordPerfect;

/// <summary>
/// Extracts the extended document summary from a Corel WordPerfect document without altering it.
/// </summary>
/// <remarks>
/// The plugin holds bytes through the host's bounded source, never a path, so nothing in a document can make
/// it open another file. Protected documents are reported as needing a credential and are never decrypted,
/// and fields the document does not carry are omitted rather than published as empty strings, so "unknown"
/// stays distinguishable from "none".
/// </remarks>
public sealed class WordPerfectMetadataPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Word Perfect Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private readonly WordPerfectPluginOptions options;

    public WordPerfectMetadataPlugin()
        : this(WordPerfectPluginOptions.Default)
    {
    }

    public WordPerfectMetadataPlugin(WordPerfectPluginOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public string OutputSchemaId => WordPerfectSchema.MetadataSchemaId;
    public int OutputSchemaVersion => WordPerfectSchema.MetadataSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => WordPerfectSchema.MetadataPropertyKeys;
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

        try
        {
            var data = await WordPerfectSourceReader
                .ReadAllAsync(input, properties, options.MaxSourceBytes, cancellationToken)
                .ConfigureAwait(false);
            input.Progress?.Report(new MediaProgress(0.5));

            var document = WordPerfectDocument.Parse(data.Data, data.Storage);
            cancellationToken.ThrowIfCancellationRequested();
            input.Progress?.Report(new MediaProgress(0.9));

            WriteProperties(properties, document);
            input.Progress?.Report(new MediaProgress(1));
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

    private static void WriteProperties(IDictionary<string, object> properties, WordPerfectDocument document)
    {
        properties[WordPerfectSchema.Container] = "wpd";
        properties[WordPerfectSchema.Storage] = document.Storage;
        properties[WordPerfectSchema.FormatVersion] = document.FormatVersion;
        properties[WordPerfectSchema.IsEncrypted] = false;

        foreach (var (tag, key) in WordPerfectSchema.TextFields)
        {
            if (document.Summary.TryGetValue(tag, out var value) && value.Text is { } text)
            {
                properties[key] = text;
            }
        }

        foreach (var (tag, key) in WordPerfectSchema.DateFields)
        {
            if (document.Summary.TryGetValue(tag, out var value) && value.Timestamp is { } timestamp)
            {
                properties[key] = timestamp;
            }
        }

    }
}
