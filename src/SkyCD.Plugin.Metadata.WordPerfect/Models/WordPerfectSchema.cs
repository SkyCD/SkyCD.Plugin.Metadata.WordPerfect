using SkyCD.SDK.Capabilities.Properties;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.WordPerfect.Models;

/// <summary>
/// Stable schema identities, field keys and source types published by the WordPerfect plugin. Field keys and
/// units are part of the cached-data contract: changing the meaning or unit of a field requires a new schema
/// version, because the host keys stored results by schema id and version.
/// </summary>
public static class WordPerfectSchema
{
    public const string MetadataSchemaId = "skycd.wordperfect.metadata";
    public const int MetadataSchemaVersion = 1;

    public const string PreviewSchemaId = "skycd.wordperfect.preview";
    public const int PreviewSchemaVersion = 2;

    public const string Container = "Container";
    public const string Storage = "Storage";
    public const string FormatVersion = "FormatVersion";
    public const string IsEncrypted = "IsEncrypted";

    public const string Title = "Title";
    public const string Subject = "Subject";
    public const string Author = "Author";
    public const string Keywords = "Keywords";
    public const string Category = "Category";
    public const string Abstract = "Abstract";
    public const string Comments = "Comments";
    public const string Office = "Office";
    public const string Department = "Department";
    public const string Division = "Division";
    public const string Owner = "Owner";
    public const string Project = "Project";
    public const string Publisher = "Publisher";
    public const string Language = "Language";
    public const string Source = "Source";
    public const string Status = "Status";
    public const string Security = "Security";
    public const string Purpose = "Purpose";
    public const string RevisionNumber = "RevisionNumber";
    public const string VersionNumber = "VersionNumber";
    public const string DocumentNumber = "DocumentNumber";

    public const string CreatedAt = "CreatedAt";
    public const string CompletedAt = "CompletedAt";
    public const string RecordedAt = "RecordedAt";
    public const string ModifiedAt = "ModifiedAt";
    public const string VersionDate = "VersionDate";

    public static readonly IReadOnlyList<string> Extensions = [".wpd", ".wpt"];

    public static readonly IReadOnlyList<string> ContentTypes = ["application/vnd.wordperfect"];

    public static MediaMetadataSchema Metadata { get; } = new(MetadataSchemaId, MetadataSchemaVersion,
    [
        new MediaMetadataField(Container),
        new MediaMetadataField(Storage),
        new MediaMetadataField(FormatVersion),
        new MediaMetadataField(IsEncrypted),
        new MediaMetadataField(Title),
        new MediaMetadataField(Subject),
        new MediaMetadataField(Author),
        new MediaMetadataField(Keywords),
        new MediaMetadataField(Category),
        new MediaMetadataField(Abstract),
        new MediaMetadataField(Comments),
        new MediaMetadataField(Office),
        new MediaMetadataField(Department),
        new MediaMetadataField(Division),
        new MediaMetadataField(Owner),
        new MediaMetadataField(Project),
        new MediaMetadataField(Publisher),
        new MediaMetadataField(Language),
        new MediaMetadataField(Source),
        new MediaMetadataField(Status),
        new MediaMetadataField(Security),
        new MediaMetadataField(Purpose),
        new MediaMetadataField(RevisionNumber),
        new MediaMetadataField(VersionNumber),
        new MediaMetadataField(DocumentNumber),
        new MediaMetadataField(CreatedAt),
        new MediaMetadataField(CompletedAt),
        new MediaMetadataField(RecordedAt),
        new MediaMetadataField(ModifiedAt),
        new MediaMetadataField(VersionDate)
    ]);

    /// <summary>Extended document summary tags that carry display text, in publication order.</summary>
    internal static readonly (ushort Tag, string Key)[] TextFields =
    [
        (17, Title),
        (46, Subject),
        (5, Author),
        (26, Keywords),
        (10, Category),
        (1, Abstract),
        (13, Comments),
        (30, Office),
        (16, Department),
        (21, Division),
        (31, Owner),
        (32, Project),
        (33, Publisher),
        (27, Language),
        (44, Source),
        (45, Status),
        (43, Security),
        (34, Purpose),
        (41, RevisionNumber),
        (51, VersionNumber),
        (22, DocumentNumber)
    ];

    /// <summary>Extended document summary tags that carry a ten-byte date, in publication order.</summary>
    internal static readonly (ushort Tag, string Key)[] DateFields =
    [
        (14, CreatedAt),
        (15, CompletedAt),
        (37, RecordedAt),
        (39, ModifiedAt),
        (49, VersionDate)
    ];

    /// <summary>Preview results carry the rendered page rather than values, so the schema is identity only.</summary>
    public static MediaMetadataSchema Preview { get; } = new(PreviewSchemaId, PreviewSchemaVersion, [new MediaMetadataField(KnownPropertyKeys.Thumbnail)]);
}
