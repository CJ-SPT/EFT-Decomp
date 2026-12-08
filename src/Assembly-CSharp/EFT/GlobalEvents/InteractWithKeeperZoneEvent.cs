// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032AA")]
public class InteractWithKeeperZoneEvent : BaseEvent
{
    [Token(Token = "0x20032AB")]
    public enum EInteractState
    {
        [Token(Token = "0x40105AF")]
        None,

        [Token(Token = "0x40105B0")]
        IsEntering,

        [Token(Token = "0x40105B1")]
        Entered,

        [Token(Token = "0x40105B2")]
        IsExiting,

        [Token(Token = "0x40105B3")]
        Exited,
    }

    [Token(Token = "0x40105AC")]
    [FieldOffset(Offset = "0x18")]
    private EInteractState _interactState;

    [Token(Token = "0x40105AD")]
    [FieldOffset(Offset = "0x20")]
    private Player _interactingPlayer;

    [Token(Token = "0x17003152")]
    public EInteractState InteractState
    {
        [Token(Token = "0x6013344")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06013344 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactState;
        }
    }

    [Token(Token = "0x17003153")]
    public Player InteractingPlayer
    {
        [Token(Token = "0x6013345")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06013345 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactingPlayer;
        }
    }

    [Token(Token = "0x6013346")]
    [Address(RVA = "0x1221BB0", Offset = "0x12205B0", VA = "0x181221BB0")]
    public void Invoke(Player interactingPlayer, EInteractState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013346 token=0x6013346 RVA=0x1221BB0");
    }

    [Token(Token = "0x6013347")]
    [Address(RVA = "0x1221C10", Offset = "0x1220610", VA = "0x181221C10", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013347 token=0x6013347 RVA=0x1221C10");
    }

    [Token(Token = "0x6013348")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InteractWithKeeperZoneEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013348 token=0x6013348 RVA=0x6C2000");
    }
}
