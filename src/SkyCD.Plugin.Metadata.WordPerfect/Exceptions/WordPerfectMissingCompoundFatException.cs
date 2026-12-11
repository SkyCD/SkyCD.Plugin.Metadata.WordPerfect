namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectMissingCompoundFatException()
    : WordPerfectDecodeException("the compound document has no FAT");
