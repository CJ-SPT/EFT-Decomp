// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001D28")]
public sealed class NetworkRunddansController : ClientRunddansController
{
    [Token(Token = "0x400AB28")]
    [FieldOffset(Offset = "0x48")]
    private readonly Action _eventStateUnsubscribe;

    [Token(Token = "0x400AB29")]
    [FieldOffset(Offset = "0x50")]
    private readonly Action _eventMessagesUnsubscribe;

    [Token(Token = "0x600C015")]
    [Address(RVA = "0x957360", Offset = "0x955D60", VA = "0x180957360")]
    public NetworkRunddansController(RunddansGlobalSettings settings, LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C015 token=0x600C015 RVA=0x957360");
    }

    [Token(Token = "0x600C016")]
    [Address(RVA = "0x957570", Offset = "0x955F70", VA = "0x180957570")]
    private static bool IsTargetPlayer(int playerId, out Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C016 token=0x600C016 RVA=0x957570");
    }

    [Token(Token = "0x600C017")]
    [Address(RVA = "0x957710", Offset = "0x956110", VA = "0x180957710")]
    private void Message(RunddansMessagesEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C017 token=0x600C017 RVA=0x957710");
    }

    [Token(Token = "0x600C018")]
    [Address(RVA = "0x957810", Offset = "0x956210", VA = "0x180957810")]
    private void State(RunddansStateEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C018 token=0x600C018 RVA=0x957810");
    }

    [Token(Token = "0x600C019")]
    [Address(RVA = "0x957A30", Offset = "0x956430", VA = "0x180957A30", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C019 token=0x600C019 RVA=0x957A30");
    }
}
