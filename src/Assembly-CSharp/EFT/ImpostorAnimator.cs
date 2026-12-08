// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using AnimationSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001C02")]
public class ImpostorAnimator : UnityAnimatorWrapper, IDisposable
{
    [Token(Token = "0x400A3A8")]
    [FieldOffset(Offset = "0x60")]
    private MovementContext _movementContext;

    [Token(Token = "0x400A3A9")]
    private const int _mainAnimatorLayer = 0;

    [Token(Token = "0x400A3AA")]
    [FieldOffset(Offset = "0x68")]
    private BaseMovementState _currentState;

    [Token(Token = "0x400A3AB")]
    [FieldOffset(Offset = "0x70")]
    private float _currentStateTime;

    [Token(Token = "0x400A3AC")]
    [FieldOffset(Offset = "0x74")]
    private float _normalizedTime;

    [Token(Token = "0x600BA1B")]
    [Address(RVA = "0x8D6670", Offset = "0x8D5070", VA = "0x1808D6670")]
    private ImpostorAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA1B token=0x600BA1B RVA=0x8D6670");
    }

    [Token(Token = "0x600BA1C")]
    [Address(RVA = "0x8D6680", Offset = "0x8D5080", VA = "0x1808D6680")]
    public static ImpostorAnimator Create(Animator animator, MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA1C token=0x600BA1C RVA=0x8D6680");
    }

    [Token(Token = "0x600BA1D")]
    [Address(RVA = "0x8D6710", Offset = "0x8D5110", VA = "0x1808D6710")]
    private void SetMovementContext(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA1D token=0x600BA1D RVA=0x8D6710");
    }

    [Token(Token = "0x600BA1E")]
    [Address(RVA = "0x8D6920", Offset = "0x8D5320", VA = "0x1808D6920", Slot = "73")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA1E token=0x600BA1E RVA=0x8D6920");
    }

    [Token(Token = "0x600BA1F")]
    [Address(RVA = "0x8D69C0", Offset = "0x8D53C0", VA = "0x1808D69C0")]
    private void OnClientAnimatorStateIndexChanged(int oldStateHashIndex, int newStateHashIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA1F token=0x600BA1F RVA=0x8D69C0");
    }

    [Token(Token = "0x600BA20")]
    [Address(RVA = "0x8D6BC0", Offset = "0x8D55C0", VA = "0x1808D6BC0")]
    private void SetAnimatorState(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA20 token=0x600BA20 RVA=0x8D6BC0");
    }

    [Token(Token = "0x600BA21")]
    [Address(RVA = "0x8D6C10", Offset = "0x8D5610", VA = "0x1808D6C10", Slot = "72")]
    public override void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA21 token=0x600BA21 RVA=0x8D6C10");
    }

    [Token(Token = "0x600BA22")]
    [Address(RVA = "0x8D6E30", Offset = "0x8D5830", VA = "0x1808D6E30", Slot = "71")]
    public override AnimatorStateInfoWrapper GetCurrentAnimatorStateInfo(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA22 token=0x600BA22 RVA=0x8D6E30");
    }
}
