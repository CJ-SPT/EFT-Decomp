// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000145")]
public class DebugCoverPointsLoggerCollector
{
    [Token(Token = "0x400078A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<int, ActiveSet> _lists;

    [Token(Token = "0x400078B")]
    [FieldOffset(Offset = "0x18")]
    private int _index;

    [Token(Token = "0x400078C")]
    [FieldOffset(Offset = "0x20")]
    private ActiveSet _activeSet;

    [Token(Token = "0x400078D")]
    [FieldOffset(Offset = "0x28")]
    private string _botInfo;

    [Token(Token = "0x400078E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly Vector3 StartPos__BackingField;

    [Token(Token = "0x17000235")]
    public Vector3 StartPos
    {
        [Token(Token = "0x6000833")]
        [Address(RVA = "0x1ABE4C0", Offset = "0x1ABCEC0", VA = "0x181ABE4C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000833 token=0x6000833 RVA=0x1ABE4C0"); }
    }

    [Token(Token = "0x6000834")]
    [Address(RVA = "0x1B5E8F0", Offset = "0x1B5D2F0", VA = "0x181B5E8F0")]
    public DebugCoverPointsLoggerCollector(ICoverSearchBot bot, Vector3 startPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000834 token=0x6000834 RVA=0x1B5E8F0");
    }

    [Token(Token = "0x6000835")]
    [Address(RVA = "0x1B5EBC0", Offset = "0x1B5D5C0", VA = "0x181B5EBC0")]
    public void StepRecursiveState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000835 token=0x6000835 RVA=0x1B5EBC0");
    }

    [Token(Token = "0x6000836")]
    [Address(RVA = "0x1B5EE00", Offset = "0x1B5D800", VA = "0x181B5EE00")]
    public void LeaveRecursive(string coverFound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000836 token=0x6000836 RVA=0x1B5EE00");
    }

    [Token(Token = "0x6000837")]
    [Address(RVA = "0x1B5EEE0", Offset = "0x1B5D8E0", VA = "0x181B5EEE0")]
    public void AddKeyInfo(string info, Func<Tuple<float, float>> getRad)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000837 token=0x6000837 RVA=0x1B5EEE0");
    }

    [Token(Token = "0x6000838")]
    [Address(RVA = "0x1B5F0E0", Offset = "0x1B5DAE0", VA = "0x181B5F0E0")]
    public void AddGroupsAtStep(HashSet<CustomNavigationPoint> nearGroups, int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000838 token=0x6000838 RVA=0x1B5F0E0");
    }

    [Token(Token = "0x6000839")]
    [Address(RVA = "0x1B5F2D0", Offset = "0x1B5DCD0", VA = "0x181B5F2D0")]
    public void TryPrint(
        CustomNavigationPoint point,
        PointsArrayType arrayType,
        Vector3? pointToBeClose,
        CoverSearchData data,
        bool logAsError
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000839 token=0x6000839 RVA=0x1B5F2D0");
    }

    [Token(Token = "0x600083A")]
    [Address(RVA = "0x1A92220", Offset = "0x1A90C20", VA = "0x181A92220")]
    public static bool IsEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600083A token=0x600083A RVA=0x1A92220");
    }
}
