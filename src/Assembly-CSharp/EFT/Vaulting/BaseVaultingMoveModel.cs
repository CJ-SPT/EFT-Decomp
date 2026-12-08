// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x200284A")]
public abstract class BaseVaultingMoveModel : IVaultingMove
{
    [Token(Token = "0x400E124")]
    protected const float PLAYER_HEIGHT = 1.8f;

    [Token(Token = "0x400E125")]
    [FieldOffset(Offset = "0x10")]
    protected readonly Transform gridRoot;

    [Token(Token = "0x400E126")]
    [FieldOffset(Offset = "0x18")]
    protected readonly IVaultingModel model;

    [Token(Token = "0x17002544")]
    protected virtual float maxHoleHeight
    {
        [Token(Token = "0x600FBF3")]
        [Address(RVA = "0xE91C20", Offset = "0xE90620", VA = "0x180E91C20", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBF3 token=0x600FBF3 RVA=0xE91C20"); }
    }

    [Token(Token = "0x600FBF4")]
    [Address(RVA = "0xE91C30", Offset = "0xE90630", VA = "0x180E91C30")]
    public BaseVaultingMoveModel(IVaultingModel model, Transform gridRoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBF4 token=0x600FBF4 RVA=0xE91C30");
    }

    [Token(Token = "0x600FBF5")]
    public abstract bool CanMove();

    [Token(Token = "0x600FBF6")]
    public abstract bool CanMoveAutomaticly();

    [Token(Token = "0x600FBF7")]
    [Address(RVA = "0xE91CE0", Offset = "0xE906E0", VA = "0x180E91CE0")]
    protected bool CheckBeforeObstacleWall()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBF7 token=0x600FBF7 RVA=0xE91CE0");
    }

    [Token(Token = "0x600FBF8")]
    [Address(RVA = "0xE91F60", Offset = "0xE90960", VA = "0x180E91F60")]
    protected bool CheckRoofCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBF8 token=0x600FBF8 RVA=0xE91F60");
    }
}
