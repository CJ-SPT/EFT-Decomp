// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004FE")]
public sealed class EnemyPart
{
    [Token(Token = "0x4001B66")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly IPlayer EnemyPlayer__BackingField;

    [Token(Token = "0x4001B67")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly BodyPartType BodyPartType__BackingField;

    [Token(Token = "0x4001B68")]
    [FieldOffset(Offset = "0x20")]
    private readonly BifacialTransform _bifacialTransform;

    [Token(Token = "0x4001B69")]
    [FieldOffset(Offset = "0x28")]
    public readonly BodyPartCollider PartCollider;

    [Token(Token = "0x4001B6A")]
    [FieldOffset(Offset = "0x30")]
    private int _posCachedForFrame;

    [Token(Token = "0x4001B6B")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 _positionCached;

    [Token(Token = "0x170005D3")]
    public IPlayer EnemyPlayer
    {
        [Token(Token = "0x60024DC")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024DC nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemyPlayer__BackingField;
        }
    }

    [Token(Token = "0x170005D4")]
    public Vector3 Position
    {
        [Token(Token = "0x60024DD")]
        [Address(RVA = "0x1AB2130", Offset = "0x1AB0B30", VA = "0x181AB2130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024DD token=0x60024DD RVA=0x1AB2130"); }
    }

    [Token(Token = "0x170005D5")]
    public BodyPartType BodyPartType
    {
        [Token(Token = "0x60024DE")]
        [Address(RVA = "0x1AB2210", Offset = "0x1AB0C10", VA = "0x181AB2210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024DE nativeRVA=0x1AB2210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BodyPartType__BackingField;
        }
    }

    [Token(Token = "0x60024DB")]
    [Address(RVA = "0x1AB1DB0", Offset = "0x1AB07B0", VA = "0x181AB1DB0")]
    public static Dictionary<BodyPartType, EnemyPart> Create(IPlayer person, PlayerBones bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024DB token=0x60024DB RVA=0x1AB1DB0");
    }

    [Token(Token = "0x60024DF")]
    [Address(RVA = "0x1AB2220", Offset = "0x1AB0C20", VA = "0x181AB2220")]
    private EnemyPart(BodyPartType bodyPartType, IPlayer enemy, BifacialTransform bifacialTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024DF token=0x60024DF RVA=0x1AB2220");
    }

    [Token(Token = "0x60024E0")]
    [Address(RVA = "0x1AB22E0", Offset = "0x1AB0CE0", VA = "0x181AB22E0")]
    private EnemyPart(BodyPartType bodyPartType, IPlayer enemy, BifacialTransform bifacialTransform, BodyPartCollider partCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024E0 token=0x60024E0 RVA=0x1AB22E0");
    }

    [Token(Token = "0x60024E1")]
    [Address(RVA = "0x1AB2350", Offset = "0x1AB0D50", VA = "0x181AB2350")]
    public Vector3 GetPartPositionWithOffset(Vector3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024E1 token=0x60024E1 RVA=0x1AB2350");
    }
}
