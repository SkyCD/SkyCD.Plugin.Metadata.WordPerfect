namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectDamagedNamedCompoundChainException(string name)
    : WordPerfectDecodeException($"the compound document {name} chain is damaged");
