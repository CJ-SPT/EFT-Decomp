// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CF5")]
public static class SyncHealthPacketSerialization
{
    [Token(Token = "0x2002CF6")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400F30E")]
        [FieldOffset(Offset = "0x0")]
        public static BitStreamExtension.SerializeDelegate<SyncHealthPacket> _003C0_003E__SerializePacket;

        [Token(Token = "0x400F30F")]
        [FieldOffset(Offset = "0x8")]
        public static BitStreamExtension.DeserializeDelegate<SyncHealthPacket> _003C1_003E__DeserializeSyncHealthPacket;
    }

    [Token(Token = "0x400F30A")]
    private const float HEAL_RATE_MIN = 0f;

    [Token(Token = "0x400F30B")]
    private const float HEAL_RATE_MAX = 3000f;

    [Token(Token = "0x400F30C")]
    private const float DAMAGE_RATE_MIN = -1000f;

    [Token(Token = "0x400F30D")]
    private const float DAMAGE_RATE_MAX = 0f;

    [Token(Token = "0x601162C")]
    [Address(RVA = "0x103CFE0", Offset = "0x103B9E0", VA = "0x18103CFE0")]
    public static void SerializePacket(this IBitWriterStream writer, ref SyncHealthPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601162C token=0x601162C RVA=0x103CFE0");
    }

    [Token(Token = "0x601162D")]
    [Address(RVA = "0x103D2F0", Offset = "0x103BCF0", VA = "0x18103D2F0")]
    public static SyncHealthPacket? DeserializeSyncHealthPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601162D token=0x601162D RVA=0x103D2F0");
    }

    [Token(Token = "0x601162E")]
    [Address(RVA = "0x103D7E0", Offset = "0x103C1E0", VA = "0x18103D7E0")]
    public static void SerializeCommon(IBitStream serializer, ref SyncHealthPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601162E token=0x601162E RVA=0x103D7E0");
    }
}
