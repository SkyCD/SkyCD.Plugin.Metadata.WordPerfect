namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectDamagedCompoundMiniStreamChainException()
    : WordPerfectDecodeException("the compound document mini stream chain is damaged");
