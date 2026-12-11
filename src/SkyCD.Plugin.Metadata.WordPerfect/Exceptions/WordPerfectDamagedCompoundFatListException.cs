namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectDamagedCompoundFatListException()
    : WordPerfectDecodeException("the compound document FAT sector list is damaged");
