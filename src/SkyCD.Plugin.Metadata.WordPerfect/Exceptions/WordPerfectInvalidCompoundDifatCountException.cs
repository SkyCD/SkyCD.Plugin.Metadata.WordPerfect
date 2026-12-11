namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectInvalidCompoundDifatCountException()
    : WordPerfectDecodeException("the compound document declares more DIFAT sectors than it contains");
