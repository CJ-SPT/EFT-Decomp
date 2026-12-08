// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.NetworkPackets.Serialization;

[Token(Token = "0x200000E")]
public static class ShotTrajectoryPartSerializationExtensions
{
    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x0")]
    public static readonly LimitedFloatSerializationSettings BulletMassGramSettings;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x10")]
    public static readonly LimitedFloatSerializationSettings BulletDiameterMillimetersSettings;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x20")]
    public static readonly LimitedFloatSerializationSettings BallisticCoefficientSettings;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x30")]
    public static readonly LimitedFloatSerializationSettings DurationSettings;

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x4872520", Offset = "0x4870F20", VA = "0x184872520")]
    public static void Serialize(this IBitStream stream, ref ShotTrajectoryPart shotTrajectoryPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x4872520");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x48727B0", Offset = "0x48711B0", VA = "0x1848727B0")]
    static ShotTrajectoryPartSerializationExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x48727B0");
    }
}
