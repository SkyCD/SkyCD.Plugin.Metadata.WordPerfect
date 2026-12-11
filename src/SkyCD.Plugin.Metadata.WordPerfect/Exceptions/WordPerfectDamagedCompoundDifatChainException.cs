namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectDamagedCompoundDifatChainException()
    : WordPerfectDecodeException("the compound document DIFAT chain is damaged");
