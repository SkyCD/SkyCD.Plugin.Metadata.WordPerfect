namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectDamagedCompoundStreamChainException()
    : WordPerfectDecodeException("the compound document stream chain is damaged");
