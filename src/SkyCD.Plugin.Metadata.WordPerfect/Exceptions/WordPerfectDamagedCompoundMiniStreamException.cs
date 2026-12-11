namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectDamagedCompoundMiniStreamException()
    : WordPerfectDecodeException("the compound document mini stream is damaged");
