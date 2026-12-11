namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectTruncatedNamedCompoundChainException(string name)
    : WordPerfectDecodeException($"the compound document {name} chain is truncated");
