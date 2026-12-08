// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Text;
using Il2CppDummyDll;

[Token(Token = "0x200029E")]
public class NavGraphAStarDebuggerStepData
{
    [Token(Token = "0x4000D5C")]
    [FieldOffset(Offset = "0x10")]
    private readonly int step;

    [Token(Token = "0x4000D5D")]
    [FieldOffset(Offset = "0x14")]
    private readonly int countNeigh;

    [Token(Token = "0x4000D5E")]
    [FieldOffset(Offset = "0x18")]
    private readonly bool _isInited;

    [Token(Token = "0x4000D5F")]
    [FieldOffset(Offset = "0x20")]
    private readonly NavGraphEditorPoint currentNode;

    [Token(Token = "0x4000D60")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<int> _simple;

    [Token(Token = "0x4000D61")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<NavGraphEditorPoint, bool> _visited;

    [Token(Token = "0x4000D62")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<NavGraphEditorPoint, float> _heuristic;

    [Token(Token = "0x4000D63")]
    [FieldOffset(Offset = "0x40")]
    private readonly StringBuilder _idsList;

    [Token(Token = "0x6000F49")]
    [Address(RVA = "0x22CB0D0", Offset = "0x22C9AD0", VA = "0x1822CB0D0")]
    public NavGraphAStarDebuggerStepData(int step, NavGraphEditorPoint currentNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F49 token=0x6000F49 RVA=0x22CB0D0");
    }

    [Token(Token = "0x6000F4A")]
    [Address(RVA = "0x22CB510", Offset = "0x22C9F10", VA = "0x1822CB510")]
    public void TestNeighbour(int neighbour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4A token=0x6000F4A RVA=0x22CB510");
    }

    [Token(Token = "0x6000F4B")]
    [Address(RVA = "0x22CB5B0", Offset = "0x22C9FB0", VA = "0x1822CB5B0")]
    public void TestNeighbourVisited(NavGraphEditorPoint neighbour, bool isVisited)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4B token=0x6000F4B RVA=0x22CB5B0");
    }

    [Token(Token = "0x6000F4C")]
    [Address(RVA = "0x22CB680", Offset = "0x22CA080", VA = "0x1822CB680")]
    public void TestNeighbourHeuristic(NavGraphEditorPoint neighbour, float heuristic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4C token=0x6000F4C RVA=0x22CB680");
    }

    [Token(Token = "0x6000F4D")]
    [Address(RVA = "0x22CB780", Offset = "0x22CA180", VA = "0x1822CB780")]
    public string Print()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4D token=0x6000F4D RVA=0x22CB780");
    }
}
