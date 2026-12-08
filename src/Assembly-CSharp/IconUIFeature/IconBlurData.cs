// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace IconUIFeature;

[Serializable]
[Token(Token = "0x2000F3B")]
public struct IconBlurData : IEquatable<IconBlurData>
{
    [Token(Token = "0x4005EFC")]
    [FieldOffset(Offset = "0x0")]
    public Vector4 Direction;

    [Token(Token = "0x4005EFD")]
    [FieldOffset(Offset = "0x10")]
    [Range(0f, 40f)]
    public int Radius;

    [Token(Token = "0x4005EFE")]
    [FieldOffset(Offset = "0x14")]
    [Range(3f, 6f)]
    public int SampleCount;

    [Token(Token = "0x4005EFF")]
    [FieldOffset(Offset = "0x18")]
    public int Enabled;

    [Token(Token = "0x4005F00")]
    [FieldOffset(Offset = "0x1C")]
    private int _pad0;

    [Token(Token = "0x17000FCB")]
    public static IconBlurData Default
    {
        [Token(Token = "0x6006700")]
        [Address(RVA = "0x20D4510", Offset = "0x20D2F10", VA = "0x1820D4510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006700 token=0x6006700 RVA=0x20D4510"); }
    }

    [Token(Token = "0x6006701")]
    [Address(RVA = "0x20D4580", Offset = "0x20D2F80", VA = "0x1820D4580", Slot = "4")]
    public bool Equals(IconBlurData other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006701 token=0x6006701 RVA=0x20D4580");
    }

    [Token(Token = "0x6006702")]
    [Address(RVA = "0x20D4600", Offset = "0x20D3000", VA = "0x1820D4600", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006702 token=0x6006702 RVA=0x20D4600");
    }

    [Token(Token = "0x6006703")]
    [Address(RVA = "0x20D46E0", Offset = "0x20D30E0", VA = "0x1820D46E0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006703 token=0x6006703 RVA=0x20D46E0");
    }
}
