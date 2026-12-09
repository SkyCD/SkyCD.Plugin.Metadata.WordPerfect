using System.IO;
using System.Collections.Generic;
using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.WordPerfect.Exceptions;
using SkyCD.Plugin.Metadata.WordPerfect.Models;

namespace SkyCD.Plugin.Metadata.WordPerfect.Parsing;

/// <summary>The WordPerfect stream bytes and how the source stored them.</summary>
internal sealed record WordPerfectSource(byte[] Data, string Storage);

/// <summary>
/// Reads a bounded source into memory and takes the WordPerfect stream out of a compound file when present.
/// </summary>
/// <remarks>
/// Reading in one pass keeps the host's budget accounting simple: the charge equals the source size, once.
/// The plugin only ever holds bytes and never a path, so a document that references another file has no way
/// to make it open that file.
/// </remarks>
internal static class WordPerfectSourceReader
{
    private const int ChunkBytes = 256 * 1024;
    private const string WordPerfectStreamName = "PerfectOffice_MAIN";

    public static async Task<WordPerfectSource> ReadAllAsync(
        MetadataGatheringInput input,
        IDictionary<string, object> properties,
        long maxSourceBytes,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = input.Stream;
        var length = source.CanSeek ? source.Length :
            properties.TryGetValue("Length", out var value) && value is long knownLength ? knownLength : (long?)null;
        var limit = Math.Min(maxSourceBytes, int.MaxValue);
        if (length > limit)
            throw new WordPerfectSourceTooLargeException(length.Value, maxSourceBytes);

        byte[] bytes;
        if (length is >= 0)
        {
            bytes = new byte[length.Value];
            try
            {
                await source.ReadExactlyAsync(bytes, cancellationToken).ConfigureAwait(false);
            }
            catch (EndOfStreamException exception)
            {
                throw new WordPerfectDecodeException("the source ended before its reported length", exception);
            }
        }
        else
        {
            using var buffer = new MemoryStream();
            var chunk = new byte[(int)Math.Min(ChunkBytes, limit + 1)];
            while (true)
            {
                var count = (int)Math.Min(chunk.Length, limit - buffer.Length + 1);
                var read = await source.ReadAsync(chunk.AsMemory(0, count), cancellationToken).ConfigureAwait(false);
                if (read == 0)
                    break;
                if (read > limit - buffer.Length)
                    throw new WordPerfectSourceTooLargeException(buffer.Length + read, maxSourceBytes);

                buffer.Write(chunk, 0, read);
            }

            bytes = buffer.ToArray();
        }

        if (bytes.Length == 0)
            throw new WordPerfectDecodeException("the source is empty");

        if (CompoundFileReader.HasSignature(bytes))
        {
            return new WordPerfectSource(
                CompoundFileReader.ReadStream(bytes, WordPerfectStreamName, maxSourceBytes),
                "compound");
        }

        if (!WordPerfectDocument.HasMagic(bytes))
        {
            throw new WordPerfectDecodeException("the source is not a WordPerfect document");
        }

        return new WordPerfectSource(bytes, "flat");
    }
}
