// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200029F")]
public class NavGraphAStarDebugger
{
    [Token(Token = "0x4000D64")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<int, NavGraphAStarDebuggerStepData> _steps;

    [Token(Token = "0x4000D65")]
    [FieldOffset(Offset = "0x18")]
    private NavGraphAStarDebuggerStepData _curStep;

    [Token(Token = "0x4000D66")]
    [FieldOffset(Offset = "0x20")]
    private readonly int searchId;

    [Token(Token = "0x6000F4E")]
    [Address(RVA = "0x22CC250", Offset = "0x22CAC50", VA = "0x1822CC250")]
    public NavGraphAStarDebugger(int searchId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4E token=0x6000F4E RVA=0x22CC250");
    }

    [Token(Token = "0x6000F4F")]
    [Address(RVA = "0x22CC320", Offset = "0x22CAD20", VA = "0x1822CC320")]
    public string Print()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4F token=0x6000F4F RVA=0x22CC320");
    }

    [Token(Token = "0x6000F50")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Finish()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F50 token=0x6000F50 RVA=0x6C2000");
    }

    [Token(Token = "0x6000F51")]
    [Address(RVA = "0x22CC610", Offset = "0x22CB010", VA = "0x1822CC610")]
    public void AddStep(int step, NavGraphEditorPoint currentNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F51 token=0x6000F51 RVA=0x22CC610");
    }

    [Token(Token = "0x6000F52")]
    [Address(RVA = "0x22CC720", Offset = "0x22CB120", VA = "0x1822CC720")]
    public void TestNeighbour(int neighbour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F52 token=0x6000F52 RVA=0x22CC720");
    }

    [Token(Token = "0x6000F53")]
    [Address(RVA = "0x22CC7C0", Offset = "0x22CB1C0", VA = "0x1822CC7C0")]
    public void TestNeighbourVisited(NavGraphEditorPoint neighbour, bool isVisited)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F53 token=0x6000F53 RVA=0x22CC7C0");
    }

    [Token(Token = "0x6000F54")]
    [Address(RVA = "0x22CC890", Offset = "0x22CB290", VA = "0x1822CC890")]
    public void TestNeighbourHeuristic(NavGraphEditorPoint neighbour, float heuristic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F54 token=0x6000F54 RVA=0x22CC890");
    }
}
