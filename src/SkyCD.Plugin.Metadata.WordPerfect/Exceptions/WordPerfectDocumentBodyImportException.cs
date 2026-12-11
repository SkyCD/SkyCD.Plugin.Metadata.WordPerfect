using System;

namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

public sealed class WordPerfectDocumentBodyImportException(Exception innerException)
    : WordPerfectDecodeException("the document body could not be imported", innerException);
