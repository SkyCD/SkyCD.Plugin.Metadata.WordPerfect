namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectEmptySourceException()
    : WordPerfectDecodeException("the source is empty");
