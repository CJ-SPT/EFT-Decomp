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
[Token(Token = "0x200176E")]
public sealed class VaultSettings : IVaultSettings, IBaseMoveSettings
{
    [Token(Token = "0x4008C28")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("IsActive")]
    public readonly bool IsActive;

    [Token(Token = "0x4008C29")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("MaxWithoutHandHeight")]
    public readonly float MaxWithoutHandHeight;

    [Token(Token = "0x4008C2A")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("SpeedRange")]
    public readonly Vector2 SpeedRange;

    [Token(Token = "0x4008C2B")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("MoveRestrictions")]
    public readonly MoveRestrictions MoveRestrictions;

    [Token(Token = "0x4008C2C")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("AutoMoveRestrictions")]
    public readonly AutoMoveRestrictions AutoMoveRestrictions;

    [Token(Token = "0x17001715")]
    private bool EFT_002EVaulting_002EIBaseMoveSettings_002EIsActive
    {
        [Token(Token = "0x6009862")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        get
        {
            // Reimplemented token=0x06009862 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive;
        }
    }

    [Token(Token = "0x17001716")]
    private float EFT_002EVaulting_002EIBaseMoveSettings_002EMaxWithoutHandHeight
    {
        [Token(Token = "0x6009863")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        get
        {
            // Reimplemented token=0x06009863 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxWithoutHandHeight;
        }
    }

    [Token(Token = "0x17001717")]
    private IMoveRestrictions EFT_002EVaulting_002EIBaseMoveSettings_002EMoveRestrictions
    {
        [Token(Token = "0x6009864")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009864 token=0x6009864 RVA=0x710A10"); }
    }

    [Token(Token = "0x17001718")]
    private IAutoMoveRestrictions EFT_002EVaulting_002EIBaseMoveSettings_002EAutoMoveRestrictions
    {
        [Token(Token = "0x6009865")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009865 token=0x6009865 RVA=0x7246A0"); }
    }

    [Token(Token = "0x6009866")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VaultSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009866 token=0x6009866 RVA=0x6C2000");
    }
}
