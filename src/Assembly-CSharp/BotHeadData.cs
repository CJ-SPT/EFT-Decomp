// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x200033F")]
public class BotHeadData : BotData
{
    [Token(Token = "0x2000340")]
    private enum EHeadState
    {
        [Token(Token = "0x40010EC")]
        Disabled,

        [Token(Token = "0x40010ED")]
        Patrol,

        [Token(Token = "0x40010EE")]
        EnemyVisibility,
    }

    [Token(Token = "0x2000341")]
    private enum EBotHeadDirection
    {
        [Token(Token = "0x40010F0")]
        Turn,

        [Token(Token = "0x40010F1")]
        LookStraight,
    }

    [Token(Token = "0x40010E5")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EHeadState State__BackingField;

    [Token(Token = "0x40010E6")]
    [FieldOffset(Offset = "0x1C")]
    private float _rotationSpeed;

    [Token(Token = "0x40010E7")]
    [FieldOffset(Offset = "0x20")]
    private float _targetHorizontalRotation;

    [Token(Token = "0x40010E8")]
    [FieldOffset(Offset = "0x24")]
    private EBotHeadDirection _dirType;

    [Token(Token = "0x40010E9")]
    [FieldOffset(Offset = "0x28")]
    private float _nextHeadChange;

    [Token(Token = "0x40010EA")]
    [FieldOffset(Offset = "0x2C")]
    private float _updatePointTimer;

    [Token(Token = "0x170004D5")]
    private EHeadState State
    {
        [Token(Token = "0x600151E")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600151E nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.State__BackingField;
        }
        [Token(Token = "0x600151F")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600151F nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.State__BackingField = value;
        }
    }

    [Token(Token = "0x170004D6")]
    private BotGlobalPatrolSettings PatrolSettings
    {
        [Token(Token = "0x6001520")]
        [Address(RVA = "0xA5DD90", Offset = "0xA5C790", VA = "0x180A5DD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001520 token=0x6001520 RVA=0xA5DD90"); }
    }

    [Token(Token = "0x170004D7")]
    private float CurrentHorizontalRotation
    {
        [Token(Token = "0x6001521")]
        [Address(RVA = "0xA5DDC0", Offset = "0xA5C7C0", VA = "0x180A5DDC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001521 token=0x6001521 RVA=0xA5DDC0"); }
    }

    [Token(Token = "0x6001522")]
    [Address(RVA = "0xA5DDF0", Offset = "0xA5C7F0", VA = "0x180A5DDF0")]
    public BotHeadData([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001522 token=0x6001522 RVA=0xA5DDF0");
    }

    [Token(Token = "0x6001523")]
    [Address(RVA = "0xA5DE60", Offset = "0xA5C860", VA = "0x180A5DE60")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001523 token=0x6001523 RVA=0xA5DE60");
    }

    [Token(Token = "0x6001524")]
    [Address(RVA = "0xA5E160", Offset = "0xA5CB60", VA = "0x180A5E160")]
    private void SetTargetLookPosition(Vector3 target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001524 token=0x6001524 RVA=0xA5E160");
    }

    [Token(Token = "0x6001525")]
    [Address(RVA = "0xA5E360", Offset = "0xA5CD60", VA = "0x180A5E360")]
    private void UpdateStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001525 token=0x6001525 RVA=0xA5E360");
    }

    [Token(Token = "0x6001526")]
    [Address(RVA = "0xA5E4E0", Offset = "0xA5CEE0", VA = "0x180A5E4E0")]
    private void TryChangeState(EHeadState newState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001526 token=0x6001526 RVA=0xA5E4E0");
    }

    [Token(Token = "0x6001527")]
    [Address(RVA = "0xA5E780", Offset = "0xA5D180", VA = "0x180A5E780")]
    private void UpdateHeadRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001527 token=0x6001527 RVA=0xA5E780");
    }

    [Token(Token = "0x6001528")]
    [Address(RVA = "0xA5E910", Offset = "0xA5D310", VA = "0x180A5E910")]
    private void UpdateDisabledState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001528 token=0x6001528 RVA=0xA5E910");
    }

    [Token(Token = "0x6001529")]
    [Address(RVA = "0xA5EA60", Offset = "0xA5D460", VA = "0x180A5EA60")]
    private void EnterEnemyVisibilityState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001529 token=0x6001529 RVA=0xA5EA60");
    }

    [Token(Token = "0x600152A")]
    [Address(RVA = "0xA5EAA0", Offset = "0xA5D4A0", VA = "0x180A5EAA0")]
    private void UpdateEnemyVisibilityState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600152A token=0x600152A RVA=0xA5EAA0");
    }

    [Token(Token = "0x600152B")]
    [Address(RVA = "0xA5EC50", Offset = "0xA5D650", VA = "0x180A5EC50")]
    private void EnterPatrolState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600152B token=0x600152B RVA=0xA5EC50");
    }

    [Token(Token = "0x600152C")]
    [Address(RVA = "0xA5ED70", Offset = "0xA5D770", VA = "0x180A5ED70")]
    private void UpdatePatrolState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600152C token=0x600152C RVA=0xA5ED70");
    }
}
