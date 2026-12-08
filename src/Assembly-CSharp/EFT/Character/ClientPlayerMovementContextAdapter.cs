// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.WeaponMounting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Character;

[Token(Token = "0x2002470")]
public class ClientPlayerMovementContextAdapter : AbstractMovementContextAdapter
{
    [Token(Token = "0x400CE69")]
    [FieldOffset(Offset = "0x10")]
    private readonly MovementContext _context;

    [Token(Token = "0x400CE6A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private new Action<EPlayerState, EPlayerState> m_StateChanged;

    [Token(Token = "0x400CE6B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private new Action<float> m_EnterMountedState;

    [Token(Token = "0x400CE6C")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private new Action<float> m_ExitMountedState;

    [Token(Token = "0x17002141")]
    public override EMountSideDirection MountSideDirection
    {
        [Token(Token = "0x600E60A")]
        [Address(RVA = "0xCCE6A0", Offset = "0xCCD0A0", VA = "0x180CCE6A0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E60A token=0x600E60A RVA=0xCCE6A0"); }
    }

    [Token(Token = "0x17002142")]
    public override Vector3 MountingPoint
    {
        [Token(Token = "0x600E60B")]
        [Address(RVA = "0xCCE6F0", Offset = "0xCCD0F0", VA = "0x180CCE6F0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E60B token=0x600E60B RVA=0xCCE6F0"); }
    }

    [Token(Token = "0x14000299")]
    public override event Action<EPlayerState, EPlayerState> StateChanged
    {
        [Token(Token = "0x600E604")]
        [Address(RVA = "0xCCE040", Offset = "0xCCCA40", VA = "0x180CCE040", Slot = "13")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E604 token=0x600E604 RVA=0xCCE040"); }
        [Token(Token = "0x600E605")]
        [Address(RVA = "0xCCE150", Offset = "0xCCCB50", VA = "0x180CCE150", Slot = "14")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E605 token=0x600E605 RVA=0xCCE150"); }
    }

    [Token(Token = "0x1400029A")]
    public override event Action<float> EnterMountedState
    {
        [Token(Token = "0x600E606")]
        [Address(RVA = "0xCCE260", Offset = "0xCCCC60", VA = "0x180CCE260", Slot = "15")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E606 token=0x600E606 RVA=0xCCE260"); }
        [Token(Token = "0x600E607")]
        [Address(RVA = "0xCCE370", Offset = "0xCCCD70", VA = "0x180CCE370", Slot = "16")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E607 token=0x600E607 RVA=0xCCE370"); }
    }

    [Token(Token = "0x1400029B")]
    public override event Action<float> ExitMountedState
    {
        [Token(Token = "0x600E608")]
        [Address(RVA = "0xCCE480", Offset = "0xCCCE80", VA = "0x180CCE480", Slot = "17")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E608 token=0x600E608 RVA=0xCCE480"); }
        [Token(Token = "0x600E609")]
        [Address(RVA = "0xCCE590", Offset = "0xCCCF90", VA = "0x180CCE590", Slot = "18")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E609 token=0x600E609 RVA=0xCCE590"); }
    }

    [Token(Token = "0x600E603")]
    [Address(RVA = "0xCCDD20", Offset = "0xCCC720", VA = "0x180CCDD20")]
    public ClientPlayerMovementContextAdapter(MovementContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E603 token=0x600E603 RVA=0xCCDD20");
    }

    [Token(Token = "0x600E60C")]
    [Address(RVA = "0xCCE790", Offset = "0xCCD190", VA = "0x180CCE790", Slot = "21")]
    protected override void StateChangedHandler(EPlayerState previousState, EPlayerState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E60C token=0x600E60C RVA=0xCCE790");
    }

    [Token(Token = "0x600E60D")]
    [Address(RVA = "0x89ACC0", Offset = "0x8996C0", VA = "0x18089ACC0", Slot = "22")]
    protected override void EnterMountedStateHandler(float timeToMount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E60D token=0x600E60D RVA=0x89ACC0");
    }

    [Token(Token = "0x600E60E")]
    [Address(RVA = "0x7D6090", Offset = "0x7D4A90", VA = "0x1807D6090", Slot = "23")]
    protected override void ExitMountedStateHandler(float timeToUnmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E60E token=0x600E60E RVA=0x7D6090");
    }

    [Token(Token = "0x600E60F")]
    [Address(RVA = "0xCCE7B0", Offset = "0xCCD1B0", VA = "0x180CCE7B0", Slot = "24")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E60F token=0x600E60F RVA=0xCCE7B0");
    }
}
