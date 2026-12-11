using System;

namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectDocumentParseException(Exception innerException)
    : WordPerfectDecodeException("the document structure could not be parsed", innerException);
