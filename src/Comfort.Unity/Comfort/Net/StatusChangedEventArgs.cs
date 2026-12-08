// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x2000018")]
public class StatusChangedEventArgs : EventArgs
{
    [Token(Token = "0x4000024")]
    [FieldOffset(Offset = "0x10")]
    public readonly ErrorCode ErrorCode;

    [Token(Token = "0x4000025")]
    [FieldOffset(Offset = "0x14")]
    public readonly Status Status;

    [Token(Token = "0x4000026")]
    [FieldOffset(Offset = "0x18")]
    public readonly Status StatusOld;

    [Token(Token = "0x600005A")]
    [Address(RVA = "0x2774AB0", Offset = "0x27734B0", VA = "0x182774AB0")]
    public StatusChangedEventArgs(ErrorCode errorCode, Status status, Status statusOld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=0x2774AB0");
    }
}
