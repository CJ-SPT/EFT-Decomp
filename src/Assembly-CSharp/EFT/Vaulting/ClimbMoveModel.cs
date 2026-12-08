// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x200284E")]
public class ClimbMoveModel : BaseVaultingMoveModel
{
    [Token(Token = "0x400E12D")]
    [FieldOffset(Offset = "0x20")]
    private readonly IClimbSettings _settings;

    [Token(Token = "0x1700254B")]
    protected override float maxHoleHeight
    {
        [Token(Token = "0x600FC08")]
        [Address(RVA = "0xE92080", Offset = "0xE90A80", VA = "0x180E92080", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC08 token=0x600FC08 RVA=0xE92080"); }
    }

    [Token(Token = "0x1700254C")]
    public IClimbSettings Settings
    {
        [Token(Token = "0x600FC09")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600FC09 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x600FC0A")]
    [Address(RVA = "0xE92090", Offset = "0xE90A90", VA = "0x180E92090")]
    public ClimbMoveModel(IVaultingModel model, Transform gridRoot, IClimbSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC0A token=0x600FC0A RVA=0xE92090");
    }

    [Token(Token = "0x600FC0B")]
    [Address(RVA = "0xE92100", Offset = "0xE90B00", VA = "0x180E92100", Slot = "7")]
    public override bool CanMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC0B token=0x600FC0B RVA=0xE92100");
    }

    [Token(Token = "0x600FC0C")]
    [Address(RVA = "0xE92270", Offset = "0xE90C70", VA = "0x180E92270", Slot = "8")]
    public override bool CanMoveAutomaticly()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC0C token=0x600FC0C RVA=0xE92270");
    }

    [Token(Token = "0x600FC0D")]
    [Address(RVA = "0xE92390", Offset = "0xE90D90", VA = "0x180E92390")]
    private bool CheckAutoClimbCondition(float height, float length, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC0D token=0x600FC0D RVA=0xE92390");
    }

    [Token(Token = "0x600FC0E")]
    [Address(RVA = "0xE925D0", Offset = "0xE90FD0", VA = "0x180E925D0")]
    private bool CheckClimbCondition(float height, float length, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC0E token=0x600FC0E RVA=0xE925D0");
    }
}
