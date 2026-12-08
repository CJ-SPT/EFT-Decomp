// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023A6")]
internal readonly struct NotificationProcessResult
{
    [Token(Token = "0x400CC43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly NotificationMessageProcessor.EProcessError Error__BackingField;

    [Token(Token = "0x400CC44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private readonly string EventId__BackingField;

    [Token(Token = "0x17002041")]
    public NotificationMessageProcessor.EProcessError Error
    {
        [Token(Token = "0x600E2BE")]
        [Address(RVA = "0xC34760", Offset = "0xC33160", VA = "0x180C34760")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2BE token=0x600E2BE RVA=0xC34760"); }
    }

    [Token(Token = "0x17002042")]
    public string EventId
    {
        [Token(Token = "0x600E2BF")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2BF token=0x600E2BF RVA=0x911A20"); }
    }

    [Token(Token = "0x600E2C0")]
    [Address(RVA = "0xBD8BE0", Offset = "0xBD75E0", VA = "0x180BD8BE0")]
    public NotificationProcessResult(NotificationMessageProcessor.EProcessError error, [Optional] string eventId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2C0 token=0x600E2C0 RVA=0xBD8BE0");
    }
}
