namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectTruncatedDocumentHeaderException()
    : WordPerfectDecodeException("the document header is truncated");
