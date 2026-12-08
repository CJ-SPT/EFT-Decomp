// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BF1")]
public class SpeedLimiterWithCooldown : SpeedLimiter
{
    [Token(Token = "0x400A35C")]
    [FieldOffset(Offset = "0x28")]
    private readonly float _cooldownTime;

    [Token(Token = "0x400A35D")]
    [FieldOffset(Offset = "0x2C")]
    private float _timer;

    [Token(Token = "0x400A35E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float ScheduledSpeed__BackingField;

    [Token(Token = "0x17001BE9")]
    public float ScheduledSpeed
    {
        [Token(Token = "0x600B977")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B977 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScheduledSpeed__BackingField;
        }
        [Token(Token = "0x600B978")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B978 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ScheduledSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x600B979")]
    [Address(RVA = "0x8AF530", Offset = "0x8ADF30", VA = "0x1808AF530")]
    public SpeedLimiterWithCooldown(Config config, int maxStrengthLevel, float cooldownTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B979 token=0x600B979 RVA=0x8AF530");
    }

    [Token(Token = "0x600B97A")]
    [Address(RVA = "0x8AF600", Offset = "0x8AE000", VA = "0x1808AF600", Slot = "4")]
    public override void Update(EPlayerState state, int strengthLevel, float walkSpeedLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B97A token=0x600B97A RVA=0x8AF600");
    }

    [Token(Token = "0x600B97B")]
    [Address(RVA = "0x8AF6A0", Offset = "0x8AE0A0", VA = "0x1808AF6A0")]
    private void SetSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B97B token=0x600B97B RVA=0x8AF6A0");
    }

    [Token(Token = "0x600B97C")]
    [Address(RVA = "0x8AF700", Offset = "0x8AE100", VA = "0x1808AF700", Slot = "5")]
    public override void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B97C token=0x600B97C RVA=0x8AF700");
    }
}
