namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectUnsupportedDocumentException()
    : WordPerfectDecodeException("the source is not a WordPerfect document");
