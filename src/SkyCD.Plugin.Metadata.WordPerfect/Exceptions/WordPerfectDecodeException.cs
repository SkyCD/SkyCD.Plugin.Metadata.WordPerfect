using System;

namespace SkyCD.Plugin.Metadata.WordPerfect.Exceptions;

/// <summary>
/// Exception thrown when a source claims to be a WordPerfect document but cannot be read.
/// </summary>
public abstract class WordPerfectDecodeException : Exception
{
    private const string PredefinedMessage = "The WordPerfect document could not be read.";

    protected WordPerfectDecodeException()
        : base(PredefinedMessage)
    {
    }

    protected WordPerfectDecodeException(string details)
        : base($"{PredefinedMessage} Details: {details}")
    {
    }

    protected WordPerfectDecodeException(string details, Exception innerException)
        : base($"{PredefinedMessage} Details: {details}", innerException)
    {
    }
}
