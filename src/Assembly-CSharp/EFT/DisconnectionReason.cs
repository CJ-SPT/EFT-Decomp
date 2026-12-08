// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001714")]
public struct DisconnectionReason
{
    [Token(Token = "0x40089C3")]
    [FieldOffset(Offset = "0x0")]
    public EDisconnectionCode DisconnectionCode;

    [Token(Token = "0x40089C4")]
    [FieldOffset(Offset = "0x8")]
    public string AdditionalInfo;

    [Token(Token = "0x40089C5")]
    [FieldOffset(Offset = "0x10")]
    public string OriginalTechnicalMessage;

    [Token(Token = "0x600966F")]
    [Address(RVA = "0x24FBC60", Offset = "0x24FA660", VA = "0x1824FBC60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600966F token=0x600966F RVA=0x24FBC60");
    }
}
