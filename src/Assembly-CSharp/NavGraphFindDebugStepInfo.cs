// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Text;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200013B")]
public class NavGraphFindDebugStepInfo
{
    [Token(Token = "0x400074B")]
    [FieldOffset(Offset = "0x10")]
    public int _step;

    [Token(Token = "0x400074C")]
    [FieldOffset(Offset = "0x14")]
    public float Rad;

    [Token(Token = "0x400074D")]
    [FieldOffset(Offset = "0x18")]
    public List<NavGraphFindDebugPointInfo> DebugPointInfos;

    [Token(Token = "0x400074E")]
    [FieldOffset(Offset = "0x20")]
    public List<int> usedPathId;

    [Token(Token = "0x60007EB")]
    [Address(RVA = "0x1B5B3B0", Offset = "0x1B59DB0", VA = "0x181B5B3B0")]
    public NavGraphFindDebugStepInfo(int step, float rad)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007EB token=0x60007EB RVA=0x1B5B3B0");
    }

    [Token(Token = "0x60007EC")]
    [Address(RVA = "0x1B5B530", Offset = "0x1B59F30", VA = "0x181B5B530")]
    public void AddUsedPath(int info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007EC token=0x60007EC RVA=0x1B5B530");
    }

    [Token(Token = "0x60007ED")]
    [Address(RVA = "0x1B5B5D0", Offset = "0x1B59FD0", VA = "0x181B5B5D0")]
    public void Add(NavGraphFindDebugPointInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007ED token=0x60007ED RVA=0x1B5B5D0");
    }

    [Token(Token = "0x60007EE")]
    [Address(RVA = "0x1B5B670", Offset = "0x1B5A070", VA = "0x181B5B670")]
    public StringBuilder GetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007EE token=0x60007EE RVA=0x1B5B670");
    }

    [Token(Token = "0x60007EF")]
    [Address(RVA = "0x1B5BAB0", Offset = "0x1B5A4B0", VA = "0x181B5BAB0")]
    public void DrawGizmos(NavGraphContainer container, int coverSelectId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007EF token=0x60007EF RVA=0x1B5BAB0");
    }
}
