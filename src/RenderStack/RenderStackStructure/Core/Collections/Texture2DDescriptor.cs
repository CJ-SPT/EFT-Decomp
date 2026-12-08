// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F4")]
internal readonly struct Texture2DDescriptor : IEquatable<Texture2DDescriptor>
{
    [Token(Token = "0x40019B6")]
    [FieldOffset(Offset = "0x0")]
    public readonly int Width;

    [Token(Token = "0x40019B7")]
    [FieldOffset(Offset = "0x4")]
    public readonly int Height;

    [Token(Token = "0x40019B8")]
    [FieldOffset(Offset = "0x8")]
    public readonly GraphicsFormat Format;

    [Token(Token = "0x40019B9")]
    [FieldOffset(Offset = "0xC")]
    public readonly int MipCount;

    [Token(Token = "0x40019BA")]
    [FieldOffset(Offset = "0x10")]
    public readonly bool IsDataSRGB;

    [Token(Token = "0x40019BB")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly Texture2DDescriptor None__BackingField;

    [Token(Token = "0x17000970")]
    public static Texture2DDescriptor None
    {
        [Token(Token = "0x6001AC5")]
        [Address(RVA = "0x4A92580", Offset = "0x4A90F80", VA = "0x184A92580")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC5 token=0x6001AC5 RVA=0x4A92580"); }
    }

    [Token(Token = "0x17000971")]
    public bool IsValid
    {
        [Token(Token = "0x6001AC6")]
        [Address(RVA = "0x4A925F0", Offset = "0x4A90FF0", VA = "0x184A925F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC6 token=0x6001AC6 RVA=0x4A925F0"); }
    }

    [Token(Token = "0x6001AC4")]
    [Address(RVA = "0x4A92560", Offset = "0x4A90F60", VA = "0x184A92560")]
    private Texture2DDescriptor(int width, int height, GraphicsFormat format, int mipCount, bool isDataSRGB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC4 token=0x6001AC4 RVA=0x4A92560");
    }

    [Token(Token = "0x6001AC7")]
    [Address(RVA = "0x4A92610", Offset = "0x4A91010", VA = "0x184A92610")]
    public static Texture2DDescriptor From(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC7 token=0x6001AC7 RVA=0x4A92610");
    }

    [Token(Token = "0x6001AC8")]
    [Address(RVA = "0x4A926E0", Offset = "0x4A910E0", VA = "0x184A926E0", Slot = "4")]
    public bool Equals(Texture2DDescriptor other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC8 token=0x6001AC8 RVA=0x4A926E0");
    }

    [Token(Token = "0x6001AC9")]
    [Address(RVA = "0x4A92720", Offset = "0x4A91120", VA = "0x184A92720", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC9 token=0x6001AC9 RVA=0x4A92720");
    }

    [Token(Token = "0x6001ACA")]
    [Address(RVA = "0x4A92800", Offset = "0x4A91200", VA = "0x184A92800", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACA token=0x6001ACA RVA=0x4A92800");
    }

    [Token(Token = "0x6001ACB")]
    [Address(RVA = "0x4A92830", Offset = "0x4A91230", VA = "0x184A92830")]
    static Texture2DDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACB token=0x6001ACB RVA=0x4A92830");
    }
}
