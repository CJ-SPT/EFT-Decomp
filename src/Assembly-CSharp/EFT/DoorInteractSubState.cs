// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BCB")]
public class DoorInteractSubState
{
    [Token(Token = "0x400A1CA")]
    [FieldOffset(Offset = "0x10")]
    protected DoorInteractState _baseState;

    [Token(Token = "0x400A1CB")]
    [FieldOffset(Offset = "0x18")]
    public Func<DoorInteractSubState> Transition;

    [Token(Token = "0x17001B4A")]
    public DoorInteractSubState GetNextState
    {
        [Token(Token = "0x600B67D")]
        [Address(RVA = "0x89F8A0", Offset = "0x89E2A0", VA = "0x18089F8A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B67D token=0x600B67D RVA=0x89F8A0"); }
    }

    [Token(Token = "0x600B67E")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public DoorInteractSubState(DoorInteractState baseState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B67E token=0x600B67E RVA=0x700780");
    }

    [Token(Token = "0x600B67F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void OnEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B67F token=0x600B67F RVA=0x6C2000");
    }

    [Token(Token = "0x600B680")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void OnExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B680 token=0x600B680 RVA=0x6C2000");
    }

    [Token(Token = "0x600B681")]
    [Address(RVA = "0x89F8C0", Offset = "0x89E2C0", VA = "0x18089F8C0", Slot = "6")]
    public virtual void Update(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B681 token=0x600B681 RVA=0x89F8C0");
    }
}
