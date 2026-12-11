namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectTruncatedCompoundDocumentException()
    : WordPerfectDecodeException("the compound document is truncated");
