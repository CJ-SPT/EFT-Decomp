// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x2002850")]
public class VaultMoveModel : BaseVaultingMoveModel
{
    [Token(Token = "0x400E12E")]
    [FieldOffset(Offset = "0x20")]
    private readonly IVaultSettings _settings;

    [Token(Token = "0x1700254D")]
    protected override float maxHoleHeight
    {
        [Token(Token = "0x600FC11")]
        [Address(RVA = "0xE92810", Offset = "0xE91210", VA = "0x180E92810", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC11 token=0x600FC11 RVA=0xE92810"); }
    }

    [Token(Token = "0x1700254E")]
    public IVaultSettings Settings
    {
        [Token(Token = "0x600FC12")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600FC12 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x600FC13")]
    [Address(RVA = "0xE92090", Offset = "0xE90A90", VA = "0x180E92090")]
    public VaultMoveModel(IVaultingModel model, Transform gridRoot, IVaultSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC13 token=0x600FC13 RVA=0xE92090");
    }

    [Token(Token = "0x600FC14")]
    [Address(RVA = "0xE92820", Offset = "0xE91220", VA = "0x180E92820", Slot = "7")]
    public override bool CanMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC14 token=0x600FC14 RVA=0xE92820");
    }

    [Token(Token = "0x600FC15")]
    [Address(RVA = "0xE92990", Offset = "0xE91390", VA = "0x180E92990", Slot = "8")]
    public override bool CanMoveAutomaticly()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC15 token=0x600FC15 RVA=0xE92990");
    }

    [Token(Token = "0x600FC16")]
    [Address(RVA = "0xE92AB0", Offset = "0xE914B0", VA = "0x180E92AB0")]
    private bool CheckVaultCondition(float height, float length, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC16 token=0x600FC16 RVA=0xE92AB0");
    }

    [Token(Token = "0x600FC17")]
    [Address(RVA = "0xE92D10", Offset = "0xE91710", VA = "0x180E92D10")]
    private bool CheckAutoVaultCondition(float height, float length, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC17 token=0x600FC17 RVA=0xE92D10");
    }

    [Token(Token = "0x600FC18")]
    [Address(RVA = "0xE92F70", Offset = "0xE91970", VA = "0x180E92F70")]
    private bool CheckBehindObstacleHeightCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC18 token=0x600FC18 RVA=0xE92F70");
    }

    [Token(Token = "0x600FC19")]
    [Address(RVA = "0xE93000", Offset = "0xE91A00", VA = "0x180E93000")]
    private bool CheckBehindObstacleWall()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC19 token=0x600FC19 RVA=0xE93000");
    }
}
