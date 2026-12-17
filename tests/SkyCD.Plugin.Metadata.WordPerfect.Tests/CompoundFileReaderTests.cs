using System;
using System.Buffers.Binary;
using SkyCD.Plugin.Metadata.WordPerfect.Exceptions;
using SkyCD.Plugin.Metadata.WordPerfect.Parsing;
using Xunit;

namespace SkyCD.Plugin.Metadata.WordPerfect.Tests;

public class CompoundFileReaderTests
{
    private const string MainStream = "PerfectOffice_MAIN";

    [Fact]
    public void HeaderBeforeTheDocumentEnds_IsRejectedAsTruncated()
    {
        Assert.Throws<WordPerfectTruncatedCompoundHeaderException>(
            () => CompoundFileReader.ReadStream(new byte[100], MainStream, 4096));
    }

    [Fact]
    public void UnsupportedSectorShift_IsRejectedBeforeOpening()
    {
        var data = WordPerfectFixtures.LargeCompoundDocument();
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(30), 10);

        Assert.Throws<WordPerfectUnsupportedCompoundSectorSizeException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void Version4SectorSizeLargerThanTheFile_IsRejectedAsTruncated()
    {
        var data = WordPerfectFixtures.LargeCompoundDocument();
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(30), 12);

        Assert.Throws<WordPerfectTruncatedCompoundDocumentException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void FatSectorCountBeyondTheFile_IsRejected()
    {
        var data = WordPerfectFixtures.LargeCompoundDocument();
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(44), 10_000);

        Assert.Throws<WordPerfectInvalidCompoundFatCountException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void DifatSectorCountBeyondTheFile_IsRejected()
    {
        var data = WordPerfectFixtures.LargeCompoundDocument();
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(72), 10_000);

        Assert.Throws<WordPerfectInvalidCompoundDifatCountException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void MissingDirectorySector_IsRejectedBeforeOpening()
    {
        var data = WordPerfectFixtures.LargeCompoundDocument();
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(48), 0xFFFFFFFE);

        Assert.Throws<WordPerfectMissingCompoundDirectoryException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void DirectorySectorBeyondTheFile_IsReportedAsDamaged()
    {
        var data = WordPerfectFixtures.LargeCompoundDocument();
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(48), 0xFFFFFFFF);

        Assert.Throws<WordPerfectDamagedNamedCompoundChainException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void MiniFatSectorBeyondTheFile_IsReportedAsDamaged()
    {
        var data = WordPerfectFixtures.WrapInCompoundDocumentUsingMiniStream(new byte[200]);
        var sectorCount = (data.Length - 512) / 512;
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(60), (uint)sectorCount);

        Assert.Throws<WordPerfectDamagedNamedCompoundChainException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void MissingNamedStream_IsRejected()
    {
        var data = WordPerfectFixtures.WrapInCompoundDocument(new byte[4096], streamName: "Other");

        Assert.Throws<WordPerfectMissingCompoundStreamException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void RegularStreamSpanningSeveralSectors_IsReadWhole()
    {
        var data = WordPerfectFixtures.LargeCompoundDocument();

        var stream = CompoundFileReader.ReadStream(data, MainStream, 4096);

        Assert.Equal(4096, stream.Length);
    }

    [Fact]
    public void StreamLargerThanTheBound_IsRejectedAsTooLarge()
    {
        var data = WordPerfectFixtures.LargeCompoundDocument();

        Assert.Throws<WordPerfectSourceTooLargeException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 1024));
    }

    [Fact]
    public void DeclaredStreamSizeBeyondTheBound_IsRejectedWithoutAllocation()
    {
        var data = WordPerfectFixtures.SetDeclaredStreamSize(
            WordPerfectFixtures.LargeCompoundDocument(), 0x4000_0000);

        var exception = Assert.Throws<WordPerfectSourceTooLargeException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4 * 1024 * 1024));

        Assert.Contains("1073741824", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RegularFatChainCycle_IsReportedAsDamaged()
    {
        var data = WordPerfectFixtures.CycleRegularStreamChain(WordPerfectFixtures.LargeCompoundDocument());

        Assert.Throws<WordPerfectDamagedCompoundStreamChainException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void RegularFatChainEndingEarly_IsReportedAsDamaged()
    {
        var data = WordPerfectFixtures.TruncateRegularStreamChain(WordPerfectFixtures.LargeCompoundDocument());

        Assert.Throws<WordPerfectDamagedCompoundStreamChainException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void TruncatedDocument_IsReportedAsDamaged()
    {
        var data = WordPerfectFixtures.Truncate(WordPerfectFixtures.LargeCompoundDocument(), 512);

        Assert.ThrowsAny<WordPerfectDecodeException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void MiniFatChainCycle_IsReportedAsDamaged()
    {
        var data = WordPerfectFixtures.CycleMiniStreamChain(
            WordPerfectFixtures.WrapInCompoundDocumentUsingMiniStream(new byte[200]));

        Assert.Throws<WordPerfectDamagedCompoundMiniStreamChainException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }

    [Fact]
    public void MiniFatChainEndingEarly_IsReportedAsDamaged()
    {
        var data = WordPerfectFixtures.TruncateMiniStreamChain(
            WordPerfectFixtures.WrapInCompoundDocumentUsingMiniStream(new byte[200]));

        Assert.Throws<WordPerfectDamagedCompoundMiniStreamChainException>(
            () => CompoundFileReader.ReadStream(data, MainStream, 4096));
    }
}
