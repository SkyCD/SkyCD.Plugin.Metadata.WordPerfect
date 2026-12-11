namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectTruncatedCompoundHeaderException()
    : WordPerfectDecodeException("the compound document header is truncated");
