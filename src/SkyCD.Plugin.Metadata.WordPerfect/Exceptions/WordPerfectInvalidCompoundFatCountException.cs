namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectInvalidCompoundFatCountException()
    : WordPerfectDecodeException("the compound document declares more FAT sectors than it contains");
