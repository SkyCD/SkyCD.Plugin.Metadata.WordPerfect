namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectMissingCompoundStreamException(string streamName)
    : WordPerfectDecodeException($"the compound document does not contain the {streamName} stream");
