// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20004FB")]
public class BotTurnAwayLight : BotData
{
    [Token(Token = "0x20004FC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4001B5F")]
        [FieldOffset(Offset = "0x10")]
        public BotTurnAwayLight _003C_003E4__this;

        [Token(Token = "0x4001B60")]
        [FieldOffset(Offset = "0x18")]
        public Func<Vector3?> posToTurnAway;

        [Token(Token = "0x60024D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D9 token=0x60024D9 RVA=0x6C2000");
        }

        [Token(Token = "0x60024DA")]
        [Address(RVA = "0x1AB1BE0", Offset = "0x1AB05E0", VA = "0x181AB1BE0")]
        internal void _003CActivate_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024DA token=0x60024DA RVA=0x1AB1BE0");
        }
    }

    [Token(Token = "0x4001B5A")]
    private const float MAX_TURN_AWAY_TIME = 4f;

    [Token(Token = "0x4001B5B")]
    [FieldOffset(Offset = "0x18")]
    private bool _isActive;

    [Token(Token = "0x4001B5C")]
    [FieldOffset(Offset = "0x1C")]
    private float _startTime;

    [Token(Token = "0x4001B5D")]
    [FieldOffset(Offset = "0x20")]
    private Func<Vector3?> _posToTurnAway;

    [Token(Token = "0x4001B5E")]
    [FieldOffset(Offset = "0x28")]
    private TimerManager.ITimer _timer;

    [Token(Token = "0x170005D2")]
    public bool IsActive
    {
        [Token(Token = "0x60024D5")]
        [Address(RVA = "0x1AB1700", Offset = "0x1AB0100", VA = "0x181AB1700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D5 token=0x60024D5 RVA=0x1AB1700"); }
    }

    [Token(Token = "0x60024D6")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotTurnAwayLight([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D6 token=0x60024D6 RVA=0x700780");
    }

    [Token(Token = "0x60024D7")]
    [Address(RVA = "0x1AB1770", Offset = "0x1AB0170", VA = "0x181AB1770")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D7 token=0x60024D7 RVA=0x1AB1770");
    }

    [Token(Token = "0x60024D8")]
    [Address(RVA = "0x1AB18F0", Offset = "0x1AB02F0", VA = "0x181AB18F0")]
    public void Activate(Func<Vector3?> posToTurnAway, float delay = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D8 token=0x60024D8 RVA=0x1AB18F0");
    }
}
