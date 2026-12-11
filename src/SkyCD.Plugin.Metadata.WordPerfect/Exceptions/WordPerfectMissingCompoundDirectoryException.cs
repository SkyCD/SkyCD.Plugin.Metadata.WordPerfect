namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectMissingCompoundDirectoryException()
    : WordPerfectDecodeException("the compound document has no directory entries");
