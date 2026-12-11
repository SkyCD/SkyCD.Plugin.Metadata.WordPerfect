using System;

namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectTruncatedSourceException(Exception innerException)
    : WordPerfectDecodeException("the source ended before its reported length", innerException);
