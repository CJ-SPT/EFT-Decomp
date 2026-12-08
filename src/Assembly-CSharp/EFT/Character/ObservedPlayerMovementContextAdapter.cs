// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;
using EFT.WeaponMounting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Character;

[Token(Token = "0x2002471")]
public class ObservedPlayerMovementContextAdapter : AbstractMovementContextAdapter
{
    [Token(Token = "0x400CE6D")]
    [FieldOffset(Offset = "0x10")]
    private readonly ObservedPlayerStateContext _context;

    [Token(Token = "0x400CE6E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private new Action<EPlayerState, EPlayerState> m_StateChanged;

    [Token(Token = "0x400CE6F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private new Action<float> m_EnterMountedState;

    [Token(Token = "0x400CE70")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private new Action<float> m_ExitMountedState;

    [Token(Token = "0x17002143")]
    public override EMountSideDirection MountSideDirection
    {
        [Token(Token = "0x600E617")]
        [Address(RVA = "0xCCF3E0", Offset = "0xCCDDE0", VA = "0x180CCF3E0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E617 token=0x600E617 RVA=0xCCF3E0"); }
    }

    [Token(Token = "0x17002144")]
    public override Vector3 MountingPoint
    {
        [Token(Token = "0x600E618")]
        [Address(RVA = "0xCCF400", Offset = "0xCCDE00", VA = "0x180CCF400", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E618 token=0x600E618 RVA=0xCCF400"); }
    }

    [Token(Token = "0x1400029C")]
    public override event Action<EPlayerState, EPlayerState> StateChanged
    {
        [Token(Token = "0x600E611")]
        [Address(RVA = "0xCCED80", Offset = "0xCCD780", VA = "0x180CCED80", Slot = "13")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E611 token=0x600E611 RVA=0xCCED80"); }
        [Token(Token = "0x600E612")]
        [Address(RVA = "0xCCEE90", Offset = "0xCCD890", VA = "0x180CCEE90", Slot = "14")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E612 token=0x600E612 RVA=0xCCEE90"); }
    }

    [Token(Token = "0x1400029D")]
    public override event Action<float> EnterMountedState
    {
        [Token(Token = "0x600E613")]
        [Address(RVA = "0xCCEFA0", Offset = "0xCCD9A0", VA = "0x180CCEFA0", Slot = "15")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E613 token=0x600E613 RVA=0xCCEFA0"); }
        [Token(Token = "0x600E614")]
        [Address(RVA = "0xCCF0B0", Offset = "0xCCDAB0", VA = "0x180CCF0B0", Slot = "16")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E614 token=0x600E614 RVA=0xCCF0B0"); }
    }

    [Token(Token = "0x1400029E")]
    public override event Action<float> ExitMountedState
    {
        [Token(Token = "0x600E615")]
        [Address(RVA = "0xCCF1C0", Offset = "0xCCDBC0", VA = "0x180CCF1C0", Slot = "17")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E615 token=0x600E615 RVA=0xCCF1C0"); }
        [Token(Token = "0x600E616")]
        [Address(RVA = "0xCCF2D0", Offset = "0xCCDCD0", VA = "0x180CCF2D0", Slot = "18")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E616 token=0x600E616 RVA=0xCCF2D0"); }
    }

    [Token(Token = "0x600E610")]
    [Address(RVA = "0xCCEA90", Offset = "0xCCD490", VA = "0x180CCEA90")]
    public ObservedPlayerMovementContextAdapter(ObservedPlayerStateContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E610 token=0x600E610 RVA=0xCCEA90");
    }

    [Token(Token = "0x600E619")]
    [Address(RVA = "0xCCE790", Offset = "0xCCD190", VA = "0x180CCE790", Slot = "21")]
    protected override void StateChangedHandler(EPlayerState previousState, EPlayerState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E619 token=0x600E619 RVA=0xCCE790");
    }

    [Token(Token = "0x600E61A")]
    [Address(RVA = "0x89ACC0", Offset = "0x8996C0", VA = "0x18089ACC0", Slot = "22")]
    protected override void EnterMountedStateHandler(float timeToMount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E61A token=0x600E61A RVA=0x89ACC0");
    }

    [Token(Token = "0x600E61B")]
    [Address(RVA = "0x7D6090", Offset = "0x7D4A90", VA = "0x1807D6090", Slot = "23")]
    protected override void ExitMountedStateHandler(float timeToUnmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E61B token=0x600E61B RVA=0x7D6090");
    }

    [Token(Token = "0x600E61C")]
    [Address(RVA = "0xCCF430", Offset = "0xCCDE30", VA = "0x180CCF430", Slot = "24")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E61C token=0x600E61C RVA=0xCCF430");
    }
}
