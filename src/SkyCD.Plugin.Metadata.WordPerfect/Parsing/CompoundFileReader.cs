using System;
using System.IO;
using OpenMcdf;
using SkyCD.Plugin.Metadata.WordPerfect.Exceptions;
using OpenMcdfFileFormatException = OpenMcdf.FileFormatException;

namespace SkyCD.Plugin.Metadata.WordPerfect.Parsing;

/// <summary>
/// Reads one stream out of an OLE2 compound file held in memory.
/// </summary>
/// <remarks>
/// WordPerfect 7 and later wrap the document in a compound file and keep the WordPerfect stream under
/// <c>PerfectOffice_MAIN</c>. Stream access is delegated to OpenMcdf, an MPL-2.0 package the dependency policy
/// classifies as approved Reciprocal (<c>docs/legal/dependency-policy.md</c>). This adapter validates the header
/// against the bytes actually present, keeps every read inside the caller's byte bound, and maps compound-file
/// and truncation failures to the plugin's decode errors, so a damaged header cannot cause an unbounded walk or
/// allocation.
/// </remarks>
internal static class CompoundFileReader
{
    private const int HeaderBytes = 512;
    private const int MiniStreamCutoff = 4096;

    private const uint FreeSector = 0xFFFFFFFF;
    private const uint EndOfChain = 0xFFFFFFFE;
    private const uint FatSector = 0xFFFFFFFD;
    private const uint DifatSector = 0xFFFFFFFC;

    private static readonly byte[] Signature = [0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1];

    public static bool HasSignature(ReadOnlySpan<byte> data) =>
        data.Length >= Signature.Length && data[..Signature.Length].SequenceEqual(Signature);

    public static byte[] ReadStream(byte[] data, string streamName, long maxStreamBytes)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(streamName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxStreamBytes);

        if (data.Length < HeaderBytes)
        {
            throw new WordPerfectTruncatedCompoundHeaderException();
        }

        var sectorShift = ReadU16(data, 30);
        if (sectorShift is not (9 or 12))
        {
            throw new WordPerfectUnsupportedCompoundSectorSizeException();
        }

        var sectorSize = 1 << sectorShift;
        if (data.Length < 2 * sectorSize)
        {
            throw new WordPerfectTruncatedCompoundDocumentException();
        }

        // The header occupies the first sector even when version 4 uses 4096-byte sectors.
        var sectorCount = (data.Length - sectorSize) / sectorSize;
        if (ReadU32(data, 44) > (uint)sectorCount)
        {
            throw new WordPerfectInvalidCompoundFatCountException();
        }

        if (ReadU32(data, 72) > (uint)sectorCount)
        {
            throw new WordPerfectInvalidCompoundDifatCountException();
        }

        var directorySector = ReadU32(data, 48);
        if (directorySector == EndOfChain)
        {
            throw new WordPerfectMissingCompoundDirectoryException();
        }

        if (directorySector >= (uint)sectorCount)
        {
            throw new WordPerfectDamagedNamedCompoundChainException("directory");
        }

        // A header reference beyond the complete sectors present means the document is truncated or damaged;
        // OpenMcdf reads the mini FAT lazily, so a one-sector stream could otherwise hide the missing sector.
        var miniFatSector = ReadU32(data, 60);
        if (miniFatSector is not (EndOfChain or FreeSector or FatSector or DifatSector)
            && miniFatSector >= (uint)sectorCount)
        {
            throw new WordPerfectDamagedNamedCompoundChainException("mini FAT");
        }

        var isMini = false;
        try
        {
            using var storage = RootStorage.Open(new MemoryStream(data, writable: false), StorageModeFlags.None);
            if (!storage.TryGetEntryInfo(streamName, out var info) || info.Type is not EntryType.Stream)
            {
                throw new WordPerfectMissingCompoundStreamException(streamName);
            }

            var size = info.Length;
            if (size > int.MaxValue || size > maxStreamBytes)
            {
                throw new WordPerfectSourceTooLargeException(size, maxStreamBytes);
            }

            if (size == 0)
            {
                return [];
            }

            isMini = size < MiniStreamCutoff;
            if (!storage.TryOpenStream(streamName, out var source))
            {
                throw isMini
                    ? new WordPerfectDamagedCompoundMiniStreamChainException()
                    : new WordPerfectDamagedCompoundStreamChainException();
            }

            using (source)
            {
                var result = new byte[(int)size];
                source.ReadExactly(result, 0, (int)size);
                return result;
            }
        }
        catch (Exception exception) when (IsCompoundFailure(exception))
        {
            if (exception is EndOfStreamException)
            {
                throw new WordPerfectTruncatedNamedCompoundChainException(streamName);
            }

            throw isMini
                ? new WordPerfectDamagedCompoundMiniStreamChainException()
                : new WordPerfectDamagedCompoundStreamChainException();
        }
    }

    private static bool IsCompoundFailure(Exception exception) =>
        exception is OpenMcdfFileFormatException or IOException or ArgumentOutOfRangeException or OverflowException;

    private static ushort ReadU16(byte[] data, int offset) =>
        (ushort)(data[offset] | (data[offset + 1] << 8));

    private static uint ReadU32(byte[] data, int offset) =>
        (uint)(data[offset] | (data[offset + 1] << 8) | (data[offset + 2] << 16) | (data[offset + 3] << 24));
}
