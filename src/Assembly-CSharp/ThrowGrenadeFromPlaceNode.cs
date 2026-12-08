// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001D2")]
public class ThrowGrenadeFromPlaceNode : BaseNode<CoreActionResultParams>
{
    [Token(Token = "0x4000916")]
    [FieldOffset(Offset = "0x18")]
    private float _nextUpdTimer;

    [Token(Token = "0x4000917")]
    [FieldOffset(Offset = "0x1C")]
    private Vector3 targetPoint;

    [Token(Token = "0x4000918")]
    [FieldOffset(Offset = "0x28")]
    private bool lastFrameCanShootTotrg;

    [Token(Token = "0x4000919")]
    [FieldOffset(Offset = "0x29")]
    private bool _throwStarted;

    [Token(Token = "0x170002A0")]
    private ThrowGrenadePlaceRequest Request
    {
        [Token(Token = "0x6000A95")]
        [Address(RVA = "0x1E666D0", Offset = "0x1E650D0", VA = "0x181E666D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A95 token=0x6000A95 RVA=0x1E666D0"); }
    }

    [Token(Token = "0x6000A96")]
    [Address(RVA = "0x1E66770", Offset = "0x1E65170", VA = "0x181E66770")]
    public ThrowGrenadeFromPlaceNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A96 token=0x6000A96 RVA=0x1E66770");
    }

    [Token(Token = "0x6000A97")]
    [Address(RVA = "0x1E66800", Offset = "0x1E65200", VA = "0x181E66800", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A97 token=0x6000A97 RVA=0x1E66800");
    }

    [Token(Token = "0x6000A98")]
    [Address(RVA = "0x1CDC8A0", Offset = "0x1CDB2A0", VA = "0x181CDC8A0")]
    private void SearchAround()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A98 token=0x6000A98 RVA=0x1CDC8A0");
    }

    [Token(Token = "0x6000A99")]
    [Address(RVA = "0x1E66A80", Offset = "0x1E65480", VA = "0x181E66A80")]
    protected DoorInteractionStatus DoorOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A99 token=0x6000A99 RVA=0x1E66A80");
    }

    [Token(Token = "0x6000A9A")]
    [Address(RVA = "0x1E66AB0", Offset = "0x1E654B0", VA = "0x181E66AB0")]
    private void InPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A9A token=0x6000A9A RVA=0x1E66AB0");
    }

    [Token(Token = "0x6000A9B")]
    [Address(RVA = "0x1E66B50", Offset = "0x1E65550", VA = "0x181E66B50")]
    private void RestartFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A9B token=0x6000A9B RVA=0x1E66B50");
    }
}
