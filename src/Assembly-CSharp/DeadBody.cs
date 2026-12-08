// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000143")]
public class DeadBody : IPositionPoint
{
    [Token(Token = "0x400077E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x400077F")]
    [FieldOffset(Offset = "0x1C")]
    public float CreatedTime;

    [Token(Token = "0x4000780")]
    [FieldOffset(Offset = "0x20")]
    public Player Player;

    [Token(Token = "0x4000781")]
    [FieldOffset(Offset = "0x28")]
    private bool IsFound;

    [Token(Token = "0x4000782")]
    [FieldOffset(Offset = "0x29")]
    [CompilerGenerated]
    private bool IsOnNavMesh__BackingField;

    [Token(Token = "0x4000783")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<BotsGroup> groups;

    [Token(Token = "0x4000784")]
    [FieldOffset(Offset = "0x38")]
    private readonly bool isAI;

    [Token(Token = "0x4000785")]
    [FieldOffset(Offset = "0x3C")]
    private int _observer;

    [Token(Token = "0x4000786")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly EPlayerSide Side__BackingField;

    [Token(Token = "0x4000787")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private readonly Vector3 BodyPosition__BackingField;

    [Token(Token = "0x17000231")]
    public Vector3 Position
    {
        [Token(Token = "0x6000827")]
        [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000827 token=0x6000827 RVA=0xBDCA10"); }
        [Token(Token = "0x6000828")]
        [Address(RVA = "0x8220F0", Offset = "0x820AF0", VA = "0x1808220F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000828 token=0x6000828 RVA=0x8220F0"); }
    }

    [Token(Token = "0x17000232")]
    public bool IsOnNavMesh
    {
        [Token(Token = "0x6000829")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000829 nativeRVA=0xD45950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsOnNavMesh__BackingField;
        }
        [Token(Token = "0x600082A")]
        [Address(RVA = "0xD45960", Offset = "0xD44360", VA = "0x180D45960")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600082A nativeRVA=0xD45960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsOnNavMesh__BackingField = value;
        }
    }

    [Token(Token = "0x17000233")]
    public EPlayerSide Side
    {
        [Token(Token = "0x600082B")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600082B nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Side__BackingField;
        }
    }

    [Token(Token = "0x17000234")]
    public Vector3 BodyPosition
    {
        [Token(Token = "0x600082C")]
        [Address(RVA = "0x1B5E210", Offset = "0x1B5CC10", VA = "0x181B5E210")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600082C token=0x600082C RVA=0x1B5E210"); }
    }

    [Token(Token = "0x600082D")]
    [Address(RVA = "0x1B5E230", Offset = "0x1B5CC30", VA = "0x181B5E230")]
    public DeadBody(BotsGroup coreGroup, List<BotsGroup> groups, bool isAI, EPlayerSide side, Vector3 pos, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600082D token=0x600082D RVA=0x1B5E230");
    }

    [Token(Token = "0x600082E")]
    [Address(RVA = "0x1B5E650", Offset = "0x1B5D050", VA = "0x181B5E650")]
    public bool IsEnemiesBody(EPlayerSide sideFounder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600082E token=0x600082E RVA=0x1B5E650");
    }

    [Token(Token = "0x600082F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void InspectionComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600082F token=0x600082F RVA=0x6C2000");
    }

    [Token(Token = "0x6000830")]
    [Address(RVA = "0x1B5E660", Offset = "0x1B5D060", VA = "0x181B5E660")]
    public void SetUnderWork(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000830 token=0x6000830 RVA=0x1B5E660");
    }

    [Token(Token = "0x6000831")]
    [Address(RVA = "0x1B5E780", Offset = "0x1B5D180", VA = "0x181B5E780")]
    public bool IsFreeFor(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000831 token=0x6000831 RVA=0x1B5E780");
    }
}
