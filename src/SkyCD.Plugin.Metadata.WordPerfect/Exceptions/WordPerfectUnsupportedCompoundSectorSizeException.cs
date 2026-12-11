namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectUnsupportedCompoundSectorSizeException()
    : WordPerfectDecodeException("the compound document declares an unsupported sector size");
