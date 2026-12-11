namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectInvalidHeaderException()
    : WordPerfectDecodeException("the source does not start with a WordPerfect header");
