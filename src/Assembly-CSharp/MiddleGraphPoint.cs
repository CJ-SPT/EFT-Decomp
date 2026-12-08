// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200029A")]
public sealed class MiddleGraphPoint : IMiddleGraphPoint, IMiddleGraphPointIncome, IAICorePointLink
{
    [Token(Token = "0x4000D47")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<MiddleGraphWay> _outgoing;

    [NonSerialized]
    [Token(Token = "0x4000D48")]
    [FieldOffset(Offset = "0x18")]
    private AICorePoint _corePointResolved;

    [Token(Token = "0x4000D49")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly int Id__BackingField;

    [Token(Token = "0x4000D4A")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private readonly int CorePointId__BackingField;

    [Token(Token = "0x4000D4B")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly Vector3 Position__BackingField;

    [NonSerialized]
    [Token(Token = "0x4000D4C")]
    [FieldOffset(Offset = "0x34")]
    public float pathLength;

    [NonSerialized]
    [Token(Token = "0x4000D4D")]
    [FieldOffset(Offset = "0x38")]
    public MiddleGraphPoint nodeFrom;

    [NonSerialized]
    [Token(Token = "0x4000D4E")]
    [FieldOffset(Offset = "0x40")]
    public int SearchWayId;

    [NonSerialized]
    [Token(Token = "0x4000D4F")]
    [FieldOffset(Offset = "0x44")]
    public int MiddleGraphAstarGen;

    [Token(Token = "0x170003E9")]
    public int Id
    {
        [Token(Token = "0x6000F2A")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F2A nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
    }

    [Token(Token = "0x170003EA")]
    public int CorePointId
    {
        [Token(Token = "0x6000F2B")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F2B nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CorePointId__BackingField;
        }
    }

    [Token(Token = "0x170003EB")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x6000F2C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06000F2C nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._corePointResolved;
        }
    }

    [Token(Token = "0x170003EC")]
    public Vector3 Position
    {
        [Token(Token = "0x6000F2D")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2D token=0x6000F2D RVA=0xDC7230"); }
    }

    [Token(Token = "0x170003ED")]
    public IReadOnlyList<MiddleGraphWay> OutgoingWays
    {
        [Token(Token = "0x6000F2E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2E token=0x6000F2E RVA=0x747140"); }
    }

    [Token(Token = "0x6000F2F")]
    [Address(RVA = "0x22C9050", Offset = "0x22C7A50", VA = "0x1822C9050")]
    public MiddleGraphPoint(int id, Vector3 position, int corePointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2F token=0x6000F2F RVA=0x22C9050");
    }

    [Token(Token = "0x6000F30")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    internal void SetCorePointResolved(AICorePoint corePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F30 token=0x6000F30 RVA=0x759C30");
    }

    [Token(Token = "0x6000F31")]
    [Address(RVA = "0x22C9150", Offset = "0x22C7B50", VA = "0x1822C9150")]
    internal void AddOutgoing(MiddleGraphWay way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F31 token=0x6000F31 RVA=0x22C9150");
    }

    [Token(Token = "0x6000F32")]
    [Address(RVA = "0x22C91B0", Offset = "0x22C7BB0", VA = "0x1822C91B0")]
    internal bool TryRemoveOutgoingWayTo(int targetPointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F32 token=0x6000F32 RVA=0x22C91B0");
    }
}
