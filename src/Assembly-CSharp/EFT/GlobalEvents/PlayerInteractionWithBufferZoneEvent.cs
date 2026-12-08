// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032B8")]
public class PlayerInteractionWithBufferZoneEvent : BaseEvent
{
    [Token(Token = "0x20032B9")]
    public enum EInteractState
    {
        [Token(Token = "0x40105CF")]
        None = 0,

        [Token(Token = "0x40105D0")]
        MyPlayerEntered = 1,

        [Token(Token = "0x40105D1")]
        MyPlayerExited = 2,

        [Token(Token = "0x40105D2")]
        PlayerEntered = MyPlayerEntered,

        [Token(Token = "0x40105D3")]
        PlayerExited = MyPlayerExited,
    }

    [Token(Token = "0x40105CC")]
    [FieldOffset(Offset = "0x18")]
    private EInteractState _interactState;

    [Token(Token = "0x40105CD")]
    [FieldOffset(Offset = "0x20")]
    private IPlayer _interactingPlayer;

    [Token(Token = "0x17003169")]
    public EInteractState InteractState
    {
        [Token(Token = "0x6013396")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06013396 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactState;
        }
    }

    [Token(Token = "0x1700316A")]
    public IPlayer InteractingPlayer
    {
        [Token(Token = "0x6013397")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06013397 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactingPlayer;
        }
    }

    [Token(Token = "0x6013398")]
    [Address(RVA = "0x12236C0", Offset = "0x12220C0", VA = "0x1812236C0")]
    public void Invoke(IPlayer interactingPlayer, bool entered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013398 token=0x6013398 RVA=0x12236C0");
    }

    [Token(Token = "0x6013399")]
    [Address(RVA = "0x1221C10", Offset = "0x1220610", VA = "0x181221C10", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013399 token=0x6013399 RVA=0x1221C10");
    }

    [Token(Token = "0x601339A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerInteractionWithBufferZoneEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601339A token=0x601339A RVA=0x6C2000");
    }
}
