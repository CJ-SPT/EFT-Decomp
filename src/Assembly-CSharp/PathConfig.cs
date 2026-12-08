// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000856")]
public class PathConfig
{
    [Token(Token = "0x4003039")]
    [FieldOffset(Offset = "0x10")]
    public string id;

    [Token(Token = "0x400303A")]
    [FieldOffset(Offset = "0x18")]
    public string enterPoint;

    [Token(Token = "0x400303B")]
    [FieldOffset(Offset = "0x20")]
    public string exitPoint;

    [Token(Token = "0x400303C")]
    [FieldOffset(Offset = "0x28")]
    public List<string> pathPoints;

    [Token(Token = "0x400303D")]
    [FieldOffset(Offset = "0x30")]
    public bool once;

    [Token(Token = "0x400303E")]
    [FieldOffset(Offset = "0x31")]
    public bool flipFlop;

    [Token(Token = "0x400303F")]
    [FieldOffset(Offset = "0x34")]
    public int flipCount;

    [Token(Token = "0x4003040")]
    [FieldOffset(Offset = "0x38")]
    public bool circle;

    [Token(Token = "0x4003041")]
    [FieldOffset(Offset = "0x3C")]
    public int circleCount;

    [Token(Token = "0x4003042")]
    [FieldOffset(Offset = "0x40")]
    public bool active;

    [Token(Token = "0x6003B1C")]
    [Address(RVA = "0x1CB2200", Offset = "0x1CB0C00", VA = "0x181CB2200")]
    public List<string> GetAllPathPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B1C token=0x6003B1C RVA=0x1CB2200");
    }

    [Token(Token = "0x6003B1D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PathConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B1D token=0x6003B1D RVA=0x6C2000");
    }
}
