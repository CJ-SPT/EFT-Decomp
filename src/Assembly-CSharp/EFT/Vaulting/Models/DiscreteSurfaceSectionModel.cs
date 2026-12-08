// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Enums;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x200289D")]
public struct DiscreteSurfaceSectionModel
{
    [Token(Token = "0x400E283")]
    [FieldOffset(Offset = "0x0")]
    private float _length;

    [Token(Token = "0x400E284")]
    [FieldOffset(Offset = "0x4")]
    private float _height;

    [Token(Token = "0x400E285")]
    [FieldOffset(Offset = "0x8")]
    private float _distance;

    [Token(Token = "0x400E286")]
    [FieldOffset(Offset = "0xC")]
    private int _pointsCount;

    [Token(Token = "0x400E287")]
    [FieldOffset(Offset = "0x10")]
    private float _sumHeights;

    [Token(Token = "0x400E288")]
    [FieldOffset(Offset = "0x14")]
    private SurfaceType _surfaceType;

    [Token(Token = "0x17002639")]
    public float Length
    {
        [Token(Token = "0x600FF31")]
        [Address(RVA = "0xEAEAF0", Offset = "0xEAD4F0", VA = "0x180EAEAF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF31 token=0x600FF31 RVA=0xEAEAF0"); }
    }

    [Token(Token = "0x1700263A")]
    public float Height
    {
        [Token(Token = "0x600FF32")]
        [Address(RVA = "0xEAEB10", Offset = "0xEAD510", VA = "0x180EAEB10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF32 token=0x600FF32 RVA=0xEAEB10"); }
    }

    [Token(Token = "0x1700263B")]
    public float Distance
    {
        [Token(Token = "0x600FF33")]
        [Address(RVA = "0xD6F200", Offset = "0xD6DC00", VA = "0x180D6F200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF33 token=0x600FF33 RVA=0xD6F200"); }
    }

    [Token(Token = "0x1700263C")]
    public SurfaceType Type
    {
        [Token(Token = "0x600FF34")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF34 token=0x600FF34 RVA=0x871A20"); }
    }

    [Token(Token = "0x600FF35")]
    [Address(RVA = "0xEB8F20", Offset = "0xEB7920", VA = "0x180EB8F20")]
    public DiscreteSurfaceSectionModel(SurfaceType surfaceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF35 token=0x600FF35 RVA=0xEB8F20");
    }

    [Token(Token = "0x600FF36")]
    [Address(RVA = "0xEB8F40", Offset = "0xEB7940", VA = "0x180EB8F40")]
    public void AddPoints(Vector3 p1, Vector3 p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF36 token=0x600FF36 RVA=0xEB8F40");
    }

    [Token(Token = "0x600FF37")]
    [Address(RVA = "0xEB8F90", Offset = "0xEB7990", VA = "0x180EB8F90")]
    private float CalculateLength(ref Vector3 p1, ref Vector3 p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF37 token=0x600FF37 RVA=0xEB8F90");
    }

    [Token(Token = "0x600FF38")]
    [Address(RVA = "0xEB8FB0", Offset = "0xEB79B0", VA = "0x180EB8FB0")]
    private float CalculateHeight(ref Vector3 p1, ref Vector3 p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF38 token=0x600FF38 RVA=0xEB8FB0");
    }

    [Token(Token = "0x600FF39")]
    [Address(RVA = "0xEB90C0", Offset = "0xEB7AC0", VA = "0x180EB90C0")]
    private float CalculateDistance(ref Vector3 p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF39 token=0x600FF39 RVA=0xEB90C0");
    }
}
