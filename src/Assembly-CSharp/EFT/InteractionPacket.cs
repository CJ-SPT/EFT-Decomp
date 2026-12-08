// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B32")]
public struct InteractionPacket
{
    [Token(Token = "0x4009E92")]
    [FieldOffset(Offset = "0x0")]
    public bool HasCriticalData;

    [Token(Token = "0x4009E93")]
    [FieldOffset(Offset = "0x1")]
    public bool ResetGesture;

    [Token(Token = "0x4009E94")]
    [FieldOffset(Offset = "0x2")]
    public EInteraction Interaction;

    [Token(Token = "0x600B241")]
    [Address(RVA = "0x82C280", Offset = "0x82AC80", VA = "0x18082C280")]
    public bool Equals(InteractionPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B241 token=0x600B241 RVA=0x82C280");
    }

    [Token(Token = "0x600B242")]
    [Address(RVA = "0x82C340", Offset = "0x82AD40", VA = "0x18082C340", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B242 token=0x600B242 RVA=0x82C340");
    }

    [Token(Token = "0x600B243")]
    [Address(RVA = "0x82C380", Offset = "0x82AD80", VA = "0x18082C380")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B243 token=0x600B243 RVA=0x82C380");
    }

    [Token(Token = "0x600B244")]
    [Address(RVA = "0x82C410", Offset = "0x82AE10", VA = "0x18082C410")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B244 token=0x600B244 RVA=0x82C410");
    }
}
