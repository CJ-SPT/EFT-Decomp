// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200174A")]
public static class VolumetricSystemNetSerialization
{
    [Token(Token = "0x4008B37")]
    public const int MAX_VOLUME_SOURCES_PER_SYNC = 32;

    [Token(Token = "0x4008B38")]
    public const int MAX_VOLUME_VOXEL_COUNT_PER_SYNC = 256;

    [Token(Token = "0x600980D")]
    [Address(RVA = "0x2522E70", Offset = "0x2521870", VA = "0x182522E70")]
    public static void SerializeVolumetricSystemSpawnPackets(this IBitWriterStream writer, List<VolumetricSystemSourceSpawnPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600980D token=0x600980D RVA=0x2522E70");
    }

    [Token(Token = "0x600980E")]
    [Address(RVA = "0x25232D0", Offset = "0x2521CD0", VA = "0x1825232D0")]
    public static void DeserializeVolumetricSystemSpawnPackets(
        this IBitReaderStream reader,
        List<VolumetricSystemSourceSpawnPacket> packets
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600980E token=0x600980E RVA=0x25232D0");
    }

    [Token(Token = "0x600980F")]
    [Address(RVA = "0x2523640", Offset = "0x2522040", VA = "0x182523640")]
    public static void SerializeVolumetricSystemDeltaPackets(this IBitWriterStream writer, List<VolumetricSystemSourceDeltaPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600980F token=0x600980F RVA=0x2523640");
    }

    [Token(Token = "0x6009810")]
    [Address(RVA = "0x2523A20", Offset = "0x2522420", VA = "0x182523A20")]
    public static void DeserializeVolumetricSystemDeltaPackets(
        this IBitReaderStream reader,
        List<VolumetricSystemSourceDeltaPacket> packets
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009810 token=0x6009810 RVA=0x2523A20");
    }

    [Token(Token = "0x6009811")]
    [Address(RVA = "0x2523D10", Offset = "0x2522710", VA = "0x182523D10")]
    public static void SerializeVolumetricSystemRemovePackets(
        this IBitWriterStream writer,
        List<VolumetricSystemSourceRemovePacket> packets
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009811 token=0x6009811 RVA=0x2523D10");
    }

    [Token(Token = "0x6009812")]
    [Address(RVA = "0x2523F10", Offset = "0x2522910", VA = "0x182523F10")]
    public static void DeserializeVolumetricSystemRemovePackets(
        this IBitReaderStream reader,
        List<VolumetricSystemSourceRemovePacket> packets
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009812 token=0x6009812 RVA=0x2523F10");
    }
}
