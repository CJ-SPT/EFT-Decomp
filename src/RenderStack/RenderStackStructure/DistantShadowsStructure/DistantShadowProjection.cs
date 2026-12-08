// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002AA")]
internal readonly struct DistantShadowProjection
{
    [Token(Token = "0x40011D5")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Matrix4x4 TextureScaleBias;

    [Token(Token = "0x40011D6")]
    [FieldOffset(Offset = "0x0")]
    public readonly Vector3 Origin;

    [Token(Token = "0x40011D7")]
    [FieldOffset(Offset = "0xC")]
    public readonly Vector3 LightDirection;

    [Token(Token = "0x40011D8")]
    [FieldOffset(Offset = "0x18")]
    public readonly Vector3 Right;

    [Token(Token = "0x40011D9")]
    [FieldOffset(Offset = "0x24")]
    public readonly Vector3 Up;

    [Token(Token = "0x40011DA")]
    [FieldOffset(Offset = "0x30")]
    public readonly float HalfExtent;

    [Token(Token = "0x40011DB")]
    [FieldOffset(Offset = "0x34")]
    public readonly Matrix4x4 View;

    [Token(Token = "0x40011DC")]
    [FieldOffset(Offset = "0x74")]
    public readonly Matrix4x4 Matrix;

    [Token(Token = "0x40011DD")]
    [FieldOffset(Offset = "0xB4")]
    public readonly Matrix4x4 WorldToShadow;

    [Token(Token = "0x60011F4")]
    [Address(RVA = "0x4B6DD90", Offset = "0x4B6C790", VA = "0x184B6DD90")]
    public DistantShadowProjection(Vector3 origin, Vector3 lightDirection, float halfExtent, float lightOffset, float depth, int resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F4 token=0x60011F4 RVA=0x4B6DD90");
    }

    [Token(Token = "0x60011F5")]
    [Address(RVA = "0x4B6E880", Offset = "0x4B6D280", VA = "0x184B6E880")]
    public bool Contains(in DistantShadowCaster caster)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F5 token=0x60011F5 RVA=0x4B6E880");
    }

    [Token(Token = "0x60011F6")]
    [Address(RVA = "0x4B6E950", Offset = "0x4B6D350", VA = "0x184B6E950")]
    private static Vector3 Snap(Vector3 point, Vector3 axis, float step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F6 token=0x60011F6 RVA=0x4B6E950");
    }

    [Token(Token = "0x60011F7")]
    [Address(RVA = "0x4B6EA40", Offset = "0x4B6D440", VA = "0x184B6EA40")]
    static DistantShadowProjection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F7 token=0x60011F7 RVA=0x4B6EA40");
    }
}
