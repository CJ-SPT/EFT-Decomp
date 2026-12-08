// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x200176F")]
public sealed class ClimbSettings : IClimbSettings, IBaseMoveSettings
{
    [Token(Token = "0x4008C2D")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("IsActive")]
    public readonly bool IsActive;

    [Token(Token = "0x4008C2E")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("MaxWithoutHandHeight")]
    public readonly float MaxWithoutHandHeight;

    [Token(Token = "0x4008C2F")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("MaxOneHandHeight")]
    public readonly float MaxOneHandHeight;

    [Token(Token = "0x4008C30")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("SpeedRange")]
    public readonly Vector2 SpeedRange;

    [Token(Token = "0x4008C31")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("MoveRestrictions")]
    public MoveRestrictions MoveRestrictions;

    [Token(Token = "0x4008C32")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("AutoMoveRestrictions")]
    public AutoMoveRestrictions AutoMoveRestrictions;

    [Token(Token = "0x17001719")]
    private bool EFT_002EVaulting_002EIBaseMoveSettings_002EIsActive
    {
        [Token(Token = "0x6009867")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "5")]
        get
        {
            // Reimplemented token=0x06009867 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive;
        }
    }

    [Token(Token = "0x1700171A")]
    private float EFT_002EVaulting_002EIBaseMoveSettings_002EMaxWithoutHandHeight
    {
        [Token(Token = "0x6009868")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "6")]
        get
        {
            // Reimplemented token=0x06009868 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxWithoutHandHeight;
        }
    }

    [Token(Token = "0x1700171B")]
    private float EFT_002EVaulting_002EIClimbSettings_002EMaxOneHandHeight
    {
        [Token(Token = "0x6009869")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "4")]
        get
        {
            // Reimplemented token=0x06009869 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxOneHandHeight;
        }
    }

    [Token(Token = "0x1700171C")]
    private IMoveRestrictions EFT_002EVaulting_002EIBaseMoveSettings_002EMoveRestrictions
    {
        [Token(Token = "0x600986A")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600986A token=0x600986A RVA=0x7246A0"); }
    }

    [Token(Token = "0x1700171D")]
    private IAutoMoveRestrictions EFT_002EVaulting_002EIBaseMoveSettings_002EAutoMoveRestrictions
    {
        [Token(Token = "0x600986B")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600986B token=0x600986B RVA=0x78C440"); }
    }

    [Token(Token = "0x600986C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ClimbSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600986C token=0x600986C RVA=0x6C2000");
    }
}
