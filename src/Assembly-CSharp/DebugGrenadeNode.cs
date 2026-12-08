// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001E0")]
public class DebugGrenadeNode : BaseNode<CoreActionResultParams>
{
    [Token(Token = "0x20001E1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4000945")]
        [FieldOffset(Offset = "0x10")]
        public GameObject tr;

        [Token(Token = "0x6000AD8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD8 token=0x6000AD8 RVA=0x6C2000");
        }

        [Token(Token = "0x6000AD9")]
        [Address(RVA = "0x1B6EFB0", Offset = "0x1B6D9B0", VA = "0x181B6EFB0")]
        internal Vector3 _003CFindTrg_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD9 token=0x6000AD9 RVA=0x1B6EFB0");
        }
    }

    [Token(Token = "0x400093B")]
    protected const float UPDATE_TIME = 1f;

    [Token(Token = "0x400093C")]
    [FieldOffset(Offset = "0x18")]
    protected Func<Vector3> shootPoint;

    [Token(Token = "0x400093D")]
    [FieldOffset(Offset = "0x20")]
    protected Vector3 positionToMove;

    [Token(Token = "0x400093E")]
    [FieldOffset(Offset = "0x2C")]
    private float _updatePointTimer;

    [Token(Token = "0x400093F")]
    [FieldOffset(Offset = "0x30")]
    private float _recalThrowDelta;

    [Token(Token = "0x4000940")]
    [FieldOffset(Offset = "0x34")]
    private bool isObjectsFind;

    [Token(Token = "0x4000941")]
    [FieldOffset(Offset = "0x35")]
    private bool _fastMode;

    [Token(Token = "0x4000942")]
    [FieldOffset(Offset = "0x36")]
    private bool _come;

    [Token(Token = "0x4000943")]
    [FieldOffset(Offset = "0x38")]
    private List<AIGreandeAng> allPossibleAngs;

    [Token(Token = "0x4000944")]
    [FieldOffset(Offset = "0x40")]
    private float _nextCheck;

    [Token(Token = "0x6000AD3")]
    [Address(RVA = "0x1E6C1D0", Offset = "0x1E6ABD0", VA = "0x181E6C1D0")]
    public DebugGrenadeNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD3 token=0x6000AD3 RVA=0x1E6C1D0");
    }

    [Token(Token = "0x6000AD4")]
    [Address(RVA = "0x1E6C530", Offset = "0x1E6AF30", VA = "0x181E6C530", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD4 token=0x6000AD4 RVA=0x1E6C530");
    }

    [Token(Token = "0x6000AD5")]
    [Address(RVA = "0x1E6CA50", Offset = "0x1E6B450", VA = "0x181E6CA50")]
    private void TryThrowNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD5 token=0x6000AD5 RVA=0x1E6CA50");
    }

    [Token(Token = "0x6000AD6")]
    [Address(RVA = "0x1E6CEE0", Offset = "0x1E6B8E0", VA = "0x181E6CEE0")]
    private void MoveToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD6 token=0x6000AD6 RVA=0x1E6CEE0");
    }

    [Token(Token = "0x6000AD7")]
    [Address(RVA = "0x1E6D140", Offset = "0x1E6BB40", VA = "0x181E6D140")]
    private void FindTrg()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD7 token=0x6000AD7 RVA=0x1E6D140");
    }
}
